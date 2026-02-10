using BackEnd.Models;

namespace FrontEnd.Data;

public class OrderClient
{
    private readonly HttpClient _httpClient;

    public OrderClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Order?> CreateOrderAsync(Order order)
    {
        var response = await _httpClient.PostAsJsonAsync("api/orders", order);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsAsync<Order>();
        }
        return null;
    }

    public async Task<List<Order>> GetOrdersByCustomerEmailAsync(string email)
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>($"api/orders/customer/{email}") ?? [];
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"api/orders/{id}");
    }
}
