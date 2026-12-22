using OrderService.Api.DTOs;

namespace OrderService.Api.Services;

public interface IOrderServices
{
	Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct);
	Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken ct);
	Task<List<OrderResponse>> GetByCustomerAsync(string email, CancellationToken ct);
}