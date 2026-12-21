using Microsoft.EntityFrameworkCore;
using ProductService.Api.Endpoints;
using ProductService.Api.Middleware;
using ProductService.Application;
using ProductService.Infrastructure;
using ProductService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();                                   // /openapi/v1.json
	app.UseSwaggerUI(o =>
	{
		o.SwaggerEndpoint("/openapi/v1.json", "Product API v1");
		o.RoutePrefix = "swagger";                      // UI at /swagger
	});
}

// TEMPORARY until Day 15 (migrations)
using (var scope = app.Services.CreateScope())
	scope.ServiceProvider.GetRequiredService<ProductDbContext>().Database.EnsureCreated();

app.MapGet("/health", () => Results.Ok("healthy"));
app.MapProductEndpoints();

app.Run();