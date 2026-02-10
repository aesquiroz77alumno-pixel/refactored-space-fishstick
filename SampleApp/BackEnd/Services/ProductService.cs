using BackEnd.Models;

namespace BackEnd.Services;

public class ProductService
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop Pro", Description = "Laptop de alto rendimiento", Price = 1299.99m, Stock = 10, Category = "Electrónica", ImageUrl = "https://via.placeholder.com/300?text=Laptop" },
        new Product { Id = 2, Name = "Mouse Inalámbrico", Description = "Mouse ergonómico y preciso", Price = 29.99m, Stock = 50, Category = "Accesorios", ImageUrl = "https://via.placeholder.com/300?text=Mouse" },
        new Product { Id = 3, Name = "Teclado Mecánico", Description = "Teclado mecánico para gaming", Price = 129.99m, Stock = 25, Category = "Accesorios", ImageUrl = "https://via.placeholder.com/300?text=Teclado" },
        new Product { Id = 4, Name = "Monitor 4K", Description = "Monitor 4K de 27 pulgadas", Price = 599.99m, Stock = 15, Category = "Electrónica", ImageUrl = "https://via.placeholder.com/300?text=Monitor" },
        new Product { Id = 5, Name = "Webcam HD", Description = "Cámara web Full HD", Price = 79.99m, Stock = 30, Category = "Accesorios", ImageUrl = "https://via.placeholder.com/300?text=Webcam" },
        new Product { Id = 6, Name = "Auriculares Bluetooth", Description = "Auriculares inalámbricos de alta calidad", Price = 149.99m, Stock = 20, Category = "Audio", ImageUrl = "https://via.placeholder.com/300?text=Auriculares" }
    };

    public List<Product> GetAllProducts() => products;

    public Product? GetProductById(int id) => products.FirstOrDefault(p => p.Id == id);

    public List<Product> GetProductsByCategory(string category) => 
        products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<string> GetCategories() => 
        products.Select(p => p.Category).Distinct().ToList();

    public bool UpdateStock(int productId, int quantity)
    {
        var product = products.FirstOrDefault(p => p.Id == productId);
        if (product == null || product.Stock < quantity) return false;
        
        product.Stock -= quantity;
        return true;
    }
}
