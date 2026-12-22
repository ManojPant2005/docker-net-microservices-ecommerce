namespace OrderService.Api.Domain;

public class Order
{
	public Guid Id { get; private set; } = Guid.NewGuid();
	public string CustomerEmail { get; private set; } = string.Empty;
	public OrderStatus Status { get; private set; } = OrderStatus.Pending;
	public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
	public List<OrderItem> Items { get; private set; } = [];
	public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);

	private Order() { }

	public Order(string customerEmail, IEnumerable<OrderItem> items)
	{
		CustomerEmail = customerEmail;
		Items = items.ToList();
	}

	public void Confirm() => Status = OrderStatus.Confirmed;

	public void Cancel()
	{
		if (Status == OrderStatus.Confirmed)
			throw new InvalidOperationException("A confirmed order cannot be cancelled.");
		Status = OrderStatus.Cancelled;
	}
}