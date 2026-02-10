using BackEnd.Models;

namespace FrontEnd.Data;

public class ProductClient
{
    private readonly HttpClient _httpClient;

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Product>>("api/products") ?? [];
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Product>($"api/products/{id}");
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<string>>("api/categories") ?? [];
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(string category)
    {
        return await _httpClient.GetFromJsonAsync<List<Product>>($"api/products/category/{category}") ?? [];
    }
}
