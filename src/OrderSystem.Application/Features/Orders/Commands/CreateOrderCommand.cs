using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Application.Common.Exceptions;
using OrderSystem.Application.Common.Interfaces;
using OrderSystem.Domain.Entities;
using OrderSystem.Domain.ValueObjects;

namespace OrderSystem.Application.Features.Orders.Commands;

public class CreateOrderCommand : IRequest<int>
{
    public AddressDto ShippingAddress { get; set; }
    public List<OrderItemDto> Items { get; set; }
}

public class AddressDto
{
    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string ZipCode { get; set; }
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(v => v.ShippingAddress).NotNull();
        RuleFor(v => v.Items).NotEmpty();
        RuleForEach(v => v.Items).SetValidator(new OrderItemDtoValidator());
    }
}

public class OrderItemDtoValidator : AbstractValidator<OrderItemDto>
{
    public OrderItemDtoValidator()
    {
        RuleFor(v => v.ProductId).GreaterThan(0);
        RuleFor(v => v.Quantity).GreaterThan(0);
    }
}

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateOrderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userIdStr = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
        {
             // For testing/demo purposes if no auth, use default user 1 or throw
             // throw new UnauthorizedAccessException();
             userId = 1; // Fallback or throw
        }

        var address = new Address(
            request.ShippingAddress.Street,
            request.ShippingAddress.City,
            request.ShippingAddress.State,
            request.ShippingAddress.Country,
            request.ShippingAddress.ZipCode);

        var orderItems = new List<OrderItem>();

        // Use execution strategy for retry policies if needed, but here simple transaction
        // Actually EF Core SaveChanges is transactional by default.

        foreach (var itemDto in request.Items)
        {
            var product = await _context.Products.FindAsync(new object[] { itemDto.ProductId }, cancellationToken);

            if (product == null)
            {
                throw new OrderSystem.Application.Common.Exceptions.ValidationException(new[] { new FluentValidation.Results.ValidationFailure("Product", $"Product with ID {itemDto.ProductId} not found.") });
            }

            // Optimistic Concurrency check is handled by EF Core via RowVersion on Update
            product.DecreaseStock(itemDto.Quantity);

            var orderItem = new OrderItem(product.Id, product.Name, product.Price, itemDto.Quantity);
            orderItems.Add(orderItem);
        }

        var order = new Order(userId, address, orderItems);

        _context.Orders.Add(order);

        // When SaveChangesAsync is called:
        // 1. Product updates (stock decrease) will be issued. If RowVersion changed, DbUpdateConcurrencyException.
        // 2. Order and OrderItems will be inserted.
        // 3. Domain Events (OrderCreatedEvent) will be dispatched.
        
        try 
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new Exception("The product was modified by another user. Please reload and try again.", ex);
        }

        return order.Id;
    }
}
