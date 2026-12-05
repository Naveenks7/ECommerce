
using Microsoft.AspNetCore.Mvc;
using OrderService.Services;

namespace OrderService.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/orders", GetOrderProduct);

        return app;
    }

    private static async Task<IResult> GetOrderProduct(
        [FromServices] ProductApiClient productApiClient)
    {
        var product = await productApiClient.GetProductAsync(3);

        if (product is null)
        {
            return Results.NotFound("Product not found");
        }

        return Results.Ok(product);
    }
}
