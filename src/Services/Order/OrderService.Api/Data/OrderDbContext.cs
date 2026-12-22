using Microsoft.EntityFrameworkCore;
using OrderService.Api.Domain;

namespace OrderService.Api.Data;

public class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
	public DbSet<Order> Orders => Set<Order>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Order>(e =>
		{
			e.HasKey(o => o.Id);
			e.Property(o => o.CustomerEmail).IsRequired().HasMaxLength(200);
			e.Property(o => o.Status).HasConversion<string>();
			e.Ignore(o => o.Total);
			e.HasMany(o => o.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
		});

		modelBuilder.Entity<OrderItem>(e =>
		{
			e.HasKey(i => i.Id);
			e.Property(i => i.ProductName).IsRequired().HasMaxLength(200);
			e.Property(i => i.UnitPrice).HasPrecision(18, 2);
		});
	}
}