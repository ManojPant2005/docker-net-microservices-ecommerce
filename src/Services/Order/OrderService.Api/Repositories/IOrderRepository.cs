using OrderService.Api.Domain;

namespace OrderService.Api.Repositories;

public interface IOrderRepository
{
	Task<Order?> GetByIdAsync(Guid id, CancellationToken ct);
	Task<List<Order>> GetByCustomerAsync(string email, CancellationToken ct);
	Task AddAsync(Order order, CancellationToken ct);
	Task SaveChangesAsync(CancellationToken ct);
}