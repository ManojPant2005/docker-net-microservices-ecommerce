using OrderService.Api.Clients;
using OrderService.Api.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IProductClient, ProductClient>(client =>
{
	var baseUrl = builder.Configuration["Services:ProductService:BaseUrl"]
		?? throw new InvalidOperationException("Services:ProductService:BaseUrl is not configured.");

	client.BaseAddress = new Uri(baseUrl);
	client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddScoped<IOrderServices, OrderServices>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Order API v1"));
}

app.UseHttpsRedirection();

app.Run();

