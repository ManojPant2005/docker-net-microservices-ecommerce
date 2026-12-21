using FluentValidation;
using ProductService.Application.Abstractions;
namespace ProductService.Application.Products;

public record DeleteProductCommand(Guid Id) : ICommand<bool>;
public class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
{
	public DeleteProductValidator()
	{
		RuleFor(x => x.Id).NotEmpty();
	}
}
public class DeleteProductHandler(IProductDbContext db) : ICommandHandler<DeleteProductCommand, bool>
{
	public async Task<bool> Handle(DeleteProductCommand cmd, CancellationToken ct)
	{
		var product = await db.Products.FindAsync(new object[] { cmd.Id }, ct);
		if (product is null)
			return false;
		db.Products.Remove(product);
		await db.SaveChangesAsync(ct);
		return true;
	}
}