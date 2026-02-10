using BackEnd.Models;

namespace BackEnd.Services;

public class OrderService
{
    private static List<Order> orders = [];
    private static int nextOrderId = 1;

    public List<Order> GetAllOrders() => orders;

    public Order? GetOrderById(int id) => orders.FirstOrDefault(o => o.Id == id);

    public Order CreateOrder(Order order)
    {
        order.Id = nextOrderId++;
        order.OrderDate = DateTime.UtcNow;
        orders.Add(order);
        return order;
    }

    public List<Order> GetOrdersByCustomerEmail(string email) =>
        orders.Where(o => o.CustomerEmail.Equals(email, StringComparison.OrdinalIgnoreCase)).ToList();

    public bool UpdateOrderStatus(int orderId, string status)
    {
        var order = orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return false;
        
        order.Status = status;
        return true;
    }
}
