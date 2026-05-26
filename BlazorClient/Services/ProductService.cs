using System.Net.Http.Json;
using Shared;

namespace BlazorClient.Services;

public class ProductService
{
    private readonly HttpClient _http;

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Product>>("api/products");
        return result ?? new List<Product>();
    }

    public Task<HttpResponseMessage> AddProductAsync(Product product)
    {
        return _http.PostAsJsonAsync("api/products", product);
    }

    public Task<HttpResponseMessage> UpdateProductAsync(Product product)
    {
        return _http.PutAsJsonAsync("api/products", product);
    }

    public Task<HttpResponseMessage> DeleteProductAsync(int id)
    {
        return _http.DeleteAsync($"api/products?id={id}");
    }
}
