using OrderService.Api.DTOs;

namespace OrderService.Api.Clients
{
	public interface IProductClient
	{
		Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct);
	}
}



