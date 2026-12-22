using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Domain;

namespace OrderService.Api.Repositories;

public class OrderRepository(OrderDbContext db) : IOrderRepository
{
	public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct) =>
		db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

	public Task<List<Order>> GetByCustomerAsync(string email, CancellationToken ct) =>
		db.Orders.Include(o => o.Items).AsNoTracking()
			.Where(o => o.CustomerEmail == email)
			.OrderByDescending(o => o.CreatedAtUtc)
			.ToListAsync(ct);

	public async Task AddAsync(Order order, CancellationToken ct) =>
		await db.Orders.AddAsync(order, ct);

	public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}