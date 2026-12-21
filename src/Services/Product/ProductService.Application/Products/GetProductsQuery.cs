using Microsoft.EntityFrameworkCore;
using ProductService.Application.Abstractions;

namespace ProductService.Application.Products;

public record GetProductsQuery : IQuery<List<ProductDto>>;

public class GetProductsHandler(IProductDbContext db) : IQueryHandler<GetProductsQuery, List<ProductDto>>
{
	public async Task<List<ProductDto>> Handle(GetProductsQuery query, CancellationToken ct) =>
		await db.Products.AsNoTracking()
			.OrderBy(p => p.Name)
			.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock))
			.ToListAsync(ct);
}
public record GetProductByIdQuery(Guid Id) : IQuery<ProductDto?>;

public class GetProductByIdHandler(IProductDbContext db)
	: IQueryHandler<GetProductByIdQuery, ProductDto?>
{
	public async Task<ProductDto?> Handle(GetProductByIdQuery query, CancellationToken ct) =>
		await db.Products
			.AsNoTracking()
			.Where(p => p.Id == query.Id)
			.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock))
			.FirstOrDefaultAsync(ct);
}
