using FluentValidation;
using ProductService.Application.Abstractions;

namespace ProductService.Application.Products;

public record UpdateProductCommand(
	Guid Id,
	string Name,
	decimal Price,
	int Stock
) : ICommand<bool>;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
	public UpdateProductValidator()
	{
		RuleFor(x => x.Id).NotEmpty();
		RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Price).GreaterThan(0);
		RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
	}
}

public class UpdateProductHandler(IProductDbContext db)
	: ICommandHandler<UpdateProductCommand, bool>
{
	public async Task<bool> Handle(
		UpdateProductCommand cmd,
		CancellationToken ct)
	{
		var product = await db.Products.FindAsync(
			new object[] { cmd.Id }, ct);

		if (product is null)
			return false;

		product.Update(cmd.Name, cmd.Price);

		await db.SaveChangesAsync(ct);

		return true;
	}
}
