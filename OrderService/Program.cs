
using OrderService.Endpoints;
using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

// Register ProductApiClient and configure its HTTP client
builder.Services.AddHttpClient<ProductApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5103/");
});

var app = builder.Build();

// Register order endpoints
app.MapGet("/", () => "Order Service is running!");

app.MapOrderEndpoints();

app.Run();
