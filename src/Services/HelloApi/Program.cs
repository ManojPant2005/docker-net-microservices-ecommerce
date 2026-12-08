var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from EcomLite!");

app.MapGet("/whoami", () => new
{
    Host = Environment.MachineName,   // inside Docker this is the container ID
    Os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
    Time = DateTime.UtcNow
});

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();