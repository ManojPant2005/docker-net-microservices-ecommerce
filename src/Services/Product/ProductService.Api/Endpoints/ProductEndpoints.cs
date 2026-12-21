using FluentValidation;
using ProductService.Application.Abstractions;
using ProductService.Application.Products;
using static ProductService.Domain.Entities.Product;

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
				ICommandHandler<DeleteProductCommand, bool> handler,
				CancellationToken ct) =>
				await handler.Handle(new DeleteProductCommand(id), ct)
					? Results.NoContent()
					: Results.NotFound());


			group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequest body,
				IValidator<UpdateProductCommand> validator,
				ICommandHandler<UpdateProductCommand, bool> handler, CancellationToken ct) =>
				{
					var cmd = new UpdateProductCommand(id, body.Name, body.Price);
					await validator.ValidateAndThrowAsync(cmd, ct);
					return await handler.Handle(cmd, ct) ? Results.NoContent() : Results.NotFound();
				});

  // put this below the class, or in its own file

		}
	}
}
