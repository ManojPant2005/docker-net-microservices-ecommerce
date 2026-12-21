namespace ProductService.Domain.Entities
{
	public class Product
	{
		public Guid Id { get; private set; } = Guid.NewGuid();
		public string Name { get; private set; } = string.Empty;
		public decimal Price { get; private set; }
		public int Stock { get; private set; }
		public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

		private Product() { }

		public Product(string name, decimal price, int stock)
		{
			Name = name;
			Price = price;
			Stock = stock;
		}

		public void Update(string name, decimal price)
		{
			Name = name;
			Price = price;
		}

		public void ReduceStock(int quantity)
		{
			if (quantity <= 0) throw new ArgumentException("Quantity must be positive.");
			if (quantity > Stock) throw new InvalidOperationException("Insufficient stock.");
			Stock -= quantity;
		}
	}
}