
using ProductService.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Temporary product data stored in memory
var products = new List<Product>
{
    new Product { Id = 1, Name = "Laptop", Price = 60000 },
    new Product { Id = 2, Name = "Mobile", Price = 25000 },
    new Product { Id = 3, Name = "Keyboard", Price = 1500 }
};

// Get all products
app.MapGet("/products", () =>
{
    return products;
});

// Get one product by ID
app.MapGet("/products/{id:int}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return Results.NotFound("Product not found");
    }

    return Results.Ok(product);
});

app.Run();
