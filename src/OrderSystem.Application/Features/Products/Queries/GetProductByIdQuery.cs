using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Application.Common.Interfaces;
using OrderSystem.Application.Features.Products.DTOs;

namespace OrderSystem.Application.Features.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductDto>
{
    public int Id { get; set; }
}

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public GetProductByIdQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"product:{request.Id}";
        var cachedProduct = await _cacheService.GetAsync<ProductDto>(cacheKey);

        if (cachedProduct != null)
        {
            return cachedProduct;
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (product == null)
        {
            return null; // Or throw NotFoundException
        }

        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price.Amount,
            Currency = product.Price.Currency,
            StockQuantity = product.StockQuantity
        };

        await _cacheService.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(10));

        return dto;
    }
}
