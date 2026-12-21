using Microsoft.EntityFrameworkCore;
using ProductService.Domain.Entities;

namespace ProductService.Application.Abstractions
{
	public interface IProductDbContext
	{
		DbSet<Product> Products { get; }
		Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}
