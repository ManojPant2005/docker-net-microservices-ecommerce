using OrderService.Api.Domain;
using OrderService.Api.DTOs;
using OrderService.Api.Repositories;

namespace OrderService.Api.Services;

public class OrderAppService(IOrderRepository repository) : IOrderService
{
	public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct)
	{
		var orderItems = request.Items.Select
						(i => new OrderItem
						(i.ProductId, 
						i.ProductName, 
						i.UnitPrice, 
						i.Quantity)).
						ToList();

		var order = new Order(request.CustomerEmail, orderItems);
		await repository.AddAsync(order, ct);
		await repository.SaveChangesAsync(ct);
		return ToResponse(order);
	}

	public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken ct)
	{
		var order = await repository.GetByIdAsync(id, ct);
		return order is null ? null : ToResponse(order);
	}

	public async Task<List<OrderResponse>> GetByCustomerAsync(string email, CancellationToken ct)
	{
		var orders = await repository.GetByCustomerAsync(email, ct);
		return orders.Select(ToResponse).ToList();
	}

	private static OrderResponse ToResponse(Order order) => new(
		order.Id,
		order.CustomerEmail,
		order.Status.ToString(),
		order.Total,
		order.CreatedAtUtc,
		order.Items.Select(i => new OrderItemResponse(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList());
}