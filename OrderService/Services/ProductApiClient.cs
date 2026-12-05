
using System.Net.Http.Json;
using OrderService.Models;

namespace OrderService.Services;

public class ProductApiClient
{
    private readonly HttpClient _httpClient;

    public ProductApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Product>(
            $"products/{id}");
    }
}
