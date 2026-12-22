using OrderService.Api.DTOs;

namespace OrderService.Api.Services
{
	public class OrderServices : IOrderServices
	{
		public Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct)
		{
			throw new NotImplementedException();
		}

		public Task<List<OrderResponse>> GetByCustomerAsync(string email, CancellationToken ct)
		{
			throw new NotImplementedException();
		}

		public Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken ct)
		{
			throw new NotImplementedException();
		}
	}
}
