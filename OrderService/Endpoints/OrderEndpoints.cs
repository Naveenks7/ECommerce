
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", CreateOrder);

        return app;
    }

    private static async Task<IResult> CreateOrder(
        CreateOrderRequest request,
        ProductApiClient productApiClient)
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
        var product = await productApiClient.GetProductAsync(
            request.ProductId);

        if (product is null)
        {
            return Results.NotFound("Product not found");
        }

        // Calculate order amount
        var order = new OrderResponse
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            TotalAmount = product.Price * request.Quantity
        };

        return Results.Ok(order);
    }
}
