using OrderService.Api.Clients;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IProductClient, ProductClient>(client =>
{
	var baseUrl = builder.Configuration["Services:ProductService:BaseUrl"]
		?? throw new InvalidOperationException("Services:ProductService:BaseUrl is not configured.");

	client.BaseAddress = new Uri(baseUrl);
	client.Timeout = TimeSpan.FromSeconds(5);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();





app.Run();

