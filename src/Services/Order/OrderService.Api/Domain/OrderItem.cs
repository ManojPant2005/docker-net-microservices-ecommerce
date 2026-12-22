namespace OrderService.Api.Domain;

public class OrderItem
{
	public Guid Id { get; private set; } = Guid.NewGuid();
	public Guid ProductId { get; private set; }
	public string ProductName { get; private set; } = string.Empty;
	public decimal UnitPrice { get; private set; }
	public int Quantity { get; private set; }

	private OrderItem() { }   // required by EF Core

	public OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
	{
		ProductId = productId;
		ProductName = productName;
		UnitPrice = unitPrice;
		Quantity = quantity;
	}
}