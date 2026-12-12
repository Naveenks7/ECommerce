
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Endpoints;
using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("OrderDatabase"));
});

// Register ProductApiClient and configure its HTTP client
builder.Services.AddHttpClient<ProductApiClient>(client =>
{
    var productServiceUrl =
        builder.Configuration["Services:ProductService"];

    client.BaseAddress = new Uri(productServiceUrl!);
});

var app = builder.Build();

// Register order endpoints
app.MapGet("/", () => "Order Service is running!");

app.MapOrderEndpoints();

app.Run();
