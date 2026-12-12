
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Entities;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder app)
    {
          app.MapGet("/orders", async (OrderDbContext dbContext) =>
    {
        var orders = await dbContext.Orders.ToListAsync();

        return Results.Ok(orders);
    });

    // Get order by ID
app.MapGet("/orders/{id:int}", async (
    int id,
    OrderDbContext dbContext) =>
{
    var order = await dbContext.Orders
        .FirstOrDefaultAsync(o => o.Id == id);

    if (order is null)
    {
        return Results.NotFound("Order not found");
    }

    return Results.Ok(order);
});


        app.MapPost("/orders", CreateOrder);

        return app;
    }

    private static async Task<IResult> CreateOrder(
        CreateOrderRequest request,
        ProductApiClient productApiClient,
        OrderDbContext dbContext)
    {
        // Validate product ID
        if (request.ProductId <= 0)
        {
            return Results.BadRequest("Invalid product ID");
        }

        // Validate quantity
        if (request.Quantity <= 0)
        {
            return Results.BadRequest(
                "Quantity must be greater than zero");
        }

        // Get product details from ProductService
        Product? product;
        try
{
    product = await productApiClient.GetProductAsync(
        request.ProductId);
}
catch (HttpRequestException)
{
    return Results.Problem(
        title: "Product Service is unavailable",
        statusCode: StatusCodes.Status503ServiceUnavailable);
}

        if (product is null)
        {
            return Results.NotFound("Product not found");
        }
        

        // Calculate order amount
        var order = new Order
{
    ProductId = product.Id,
    ProductName = product.Name,
    Quantity = request.Quantity,
    UnitPrice = product.Price,
    TotalAmount = product.Price * request.Quantity
};

dbContext.Orders.Add(order);

await dbContext.SaveChangesAsync();

return Results.Ok(order);
    }
}
