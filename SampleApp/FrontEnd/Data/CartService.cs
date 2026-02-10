using BackEnd.Models;

namespace FrontEnd.Data;

public class CartService
{
    private List<CartItem> cartItems = [];

    public event Action? OnCartChanged;

    public List<CartItem> GetCartItems() => cartItems;

    public decimal GetCartTotal() => cartItems.Sum(x => x.Total);

    public int GetCartCount() => cartItems.Sum(x => x.Quantity);

    public void AddToCart(Product product, int quantity = 1)
    {
        var existingItem = cartItems.FirstOrDefault(x => x.ProductId == product.Id);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            cartItems.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
        }
        
        NotifyCartChanged();
    }

    public void RemoveFromCart(int productId)
    {
        var item = cartItems.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            cartItems.Remove(item);
            NotifyCartChanged();
        }
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var item = cartItems.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
                RemoveFromCart(productId);
            else
            {
                item.Quantity = quantity;
                NotifyCartChanged();
            }
        }
    }

    public void ClearCart()
    {
        cartItems.Clear();
        NotifyCartChanged();
    }

    private void NotifyCartChanged() => OnCartChanged?.Invoke();
}
