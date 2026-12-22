using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OrderService.Api.Clients;
using OrderService.Api.Data;
using OrderService.Api.Endpoints;
using OrderService.Api.Middleware;
using OrderService.Api.Repositories;
using OrderService.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(o =>
	o.UseSqlite(builder.Configuration.GetConnectionString("OrderDb")));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderAppService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddHttpClient<IProductClient, ProductClient>(client =>
{
	var baseUrl = builder.Configuration["Services:ProductService:BaseUrl"]
		?? throw new InvalidOperationException("Services:ProductService:BaseUrl is not configured.");

	client.BaseAddress = new Uri(baseUrl);
	client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Order API v1"));
}

// TEMPORARY until Day 15 (migrations)
using (var scope = app.Services.CreateScope())
	scope.ServiceProvider.GetRequiredService<OrderDbContext>().Database.EnsureCreated();

app.MapGet("/health", () => Results.Ok("healthy"));
app.MapOrderEndpoints();

app.Run();