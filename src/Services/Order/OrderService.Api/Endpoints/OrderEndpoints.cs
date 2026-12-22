using FluentValidation;

namespace OrderService.Api.DTOs;

// What the client sends
public record OrderItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record CreateOrderRequest(string CustomerEmail, List<OrderItemRequest> Items);

// What the API returns
public record OrderItemResponse(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record OrderResponse(Guid Id, string CustomerEmail, string Status, decimal Total,
							DateTime CreatedAtUtc, List<OrderItemResponse> Items);

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
	public CreateOrderRequestValidator()
	{
		RuleFor(x => x.CustomerEmail).NotEmpty().EmailAddress();
		RuleFor(x => x.Items).NotEmpty();
		RuleForEach(x => x.Items).ChildRules(i =>
		{
			i.RuleFor(x => x.Quantity).GreaterThan(0);
			i.RuleFor(x => x.UnitPrice).GreaterThan(0);
			i.RuleFor(x => x.ProductName).NotEmpty();
		});
	}
}