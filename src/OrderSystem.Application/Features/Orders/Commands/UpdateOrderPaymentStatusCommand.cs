using MediatR;
using OrderSystem.Application.Common.Interfaces;

namespace OrderSystem.Application.Features.Orders.Commands;

public class UpdateOrderPaymentStatusCommand : IRequest
{
    public int OrderId { get; set; }
    public bool IsSuccess { get; set; }
}

public class UpdateOrderPaymentStatusCommandHandler : IRequestHandler<UpdateOrderPaymentStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateOrderPaymentStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateOrderPaymentStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.FindAsync(new object[] { request.OrderId }, cancellationToken);

        if (order == null)
        {
            // Log error
            return;
        }

        if (request.IsSuccess)
        {
            order.MarkAsPaid();
        }
        else
        {
            order.MarkAsPaymentFailed();
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
