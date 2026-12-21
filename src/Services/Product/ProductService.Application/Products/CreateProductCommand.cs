using FluentValidation;
using ProductService.Application.Abstractions;
using ProductService.Domain.Entities;

namespace ProductService.Application.Products;

public record CreateProductCommand(string Name, decimal Price, int Stock) : ICommand<Guid>;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
	public CreateProductValidator()
	{
		RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Price).GreaterThan(0);
		RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
	}
}

public class CreateProductHandler(IProductDbContext db) : ICommandHandler<CreateProductCommand, Guid>
{
	public async Task<Guid> Handle(CreateProductCommand cmd, CancellationToken ct)
	{
		var product = new Product(cmd.Name, cmd.Price, cmd.Stock);
		db.Products.Add(product);
		await db.SaveChangesAsync(ct);
		return product.Id;
	}
}