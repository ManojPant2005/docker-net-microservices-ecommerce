using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductService.Application.Abstractions;
using ProductService.Infrastructure.Persistence;

namespace ProductService.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
	{
		services.AddDbContext<ProductDbContext>(o => o.UseNpgsql(config.GetConnectionString("ProductDb")));
		services.AddScoped<IProductDbContext>(sp => sp.GetRequiredService<ProductDbContext>());
		return services;
	}
}