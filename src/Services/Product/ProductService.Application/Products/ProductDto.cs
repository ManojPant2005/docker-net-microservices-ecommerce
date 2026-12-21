using ProductService.Domain.Entities;

namespace ProductService.Application.Products;

public record ProductDto(Guid Id, string Name, decimal Price, int Stock)
{
	public static ProductDto From(Product p) => new(p.Id, p.Name, p.Price, p.Stock);
}

public record UpdateProductRequest(string Name, decimal Price);