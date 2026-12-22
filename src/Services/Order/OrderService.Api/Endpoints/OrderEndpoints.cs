using FluentValidation;
using OrderService.Api.Clients;
using OrderService.Api.DTOs;
using OrderService.Api.Services;

namespace OrderService.Api.Endpoints;

public static class OrderEndpoints
{
	public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/orders").WithTags("Orders");

		group.MapPost("/", async (CreateOrderRequest request,
			IValidator<CreateOrderRequest> validator,
			IOrderService service, CancellationToken ct) =>
		{
			await validator.ValidateAndThrowAsync(request, ct);
			var order = await service.CreateAsync(request, ct);
			return Results.Created($"/api/orders/{order.Id}", order);
		});

		group.MapGet("/{id:guid}", async (Guid id, IOrderService service, CancellationToken ct) =>
			await service.GetByIdAsync(id, ct) is { } order ? Results.Ok(order) : Results.NotFound());

		group.MapGet("/", async (string customerEmail, IOrderService service, CancellationToken ct) =>
			Results.Ok(await service.GetByCustomerAsync(customerEmail, ct)));

		// TEMPORARY (Day 8): proves Order can reach Product. Removed on Day 9.
		group.MapGet("/product-check/{productId:guid}", async (Guid productId, IProductClient products, CancellationToken ct) =>
			await products.GetByIdAsync(productId, ct) is { } p ? Results.Ok(p) : Results.NotFound());
	}
}