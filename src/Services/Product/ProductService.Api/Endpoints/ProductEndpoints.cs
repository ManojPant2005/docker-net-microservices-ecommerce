using FluentValidation;
using ProductService.Application.Abstractions;
using ProductService.Application.Products;

namespace ProductService.Api.Endpoints
{
	public static class ProductEndpoints
	{
		public static void MapProductEndpoints(this IEndpointRouteBuilder app)
		{
			var group = app.MapGroup("/api/products").WithTags("Products");

			group.MapGet("/", async (IQueryHandler<GetProductsQuery, List<ProductDto>> handler, CancellationToken ct) =>
				Results.Ok(await handler.Handle(new GetProductsQuery(), ct)));

			group.MapGet("/{id:guid}", async (Guid id, IQueryHandler<GetProductByIdQuery, ProductDto?> handler, CancellationToken ct) =>
				await handler.Handle(new GetProductByIdQuery(id), ct) is { } dto ? Results.Ok(dto) : Results.NotFound());

			group.MapPost("/", async (CreateProductCommand cmd,
				IValidator<CreateProductCommand> validator,
				ICommandHandler<CreateProductCommand, Guid> handler, CancellationToken ct) =>
			{
				await validator.ValidateAndThrowAsync(cmd, ct);
				var id = await handler.Handle(cmd, ct);
				return Results.Created($"/api/products/{id}", new { id });
			});

			group.MapDelete("/{id:guid}", async (
				Guid id,
				IValidator<DeleteProductCommand> validator,
				ICommandHandler<DeleteProductCommand, bool> handler,
				CancellationToken ct) =>
			{
				var cmd = new DeleteProductCommand(id);

				await validator.ValidateAndThrowAsync(cmd, ct);

				var deleted = await handler.Handle(cmd, ct);

				return deleted
					? Results.NoContent()
					: Results.NotFound();
			});
		}
	}
}
