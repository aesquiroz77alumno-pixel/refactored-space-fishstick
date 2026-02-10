using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
using BackEnd.Services;
using BackEnd.Models;

var builder = WebApplication.CreateBuilder(args);

// Add CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontEnd", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    // current workaround for port forwarding in codespaces
    // https://github.com/dotnet/aspnetcore/issues/57332
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Servers = [];
        return Task.CompletedTask;
    });
});

// Add services
builder.Services.AddSingleton<ProductService>();
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontEnd");

// ===== PRODUCTOS ENDPOINTS =====
var productService = app.Services.GetRequiredService<ProductService>();
var orderService = app.Services.GetRequiredService<OrderService>();

app.MapGet("/api/products", () =>
{
    return productService.GetAllProducts();
})
.WithName("GetAllProducts")
.WithOpenApi();

app.MapGet("/api/products/{id}", (int id) =>
{
    var product = productService.GetProductById(id);
    return product is not null ? Results.Ok(product) : Results.NotFound("Producto no encontrado");
})
.WithName("GetProductById")
.WithOpenApi();

app.MapGet("/api/categories", () =>
{
    return productService.GetCategories();
})
.WithName("GetCategories")
.WithOpenApi();

app.MapGet("/api/products/category/{category}", (string category) =>
{
    return productService.GetProductsByCategory(category);
})
.WithName("GetProductsByCategory")
.WithOpenApi();

// ===== PEDIDOS ENDPOINTS =====
app.MapGet("/api/orders", () =>
{
    return orderService.GetAllOrders();
})
.WithName("GetAllOrders")
.WithOpenApi();

app.MapGet("/api/orders/{id}", (int id) =>
{
    var order = orderService.GetOrderById(id);
    return order is not null ? Results.Ok(order) : Results.NotFound("Pedido no encontrado");
})
.WithName("GetOrderById")
.WithOpenApi();

app.MapGet("/api/orders/customer/{email}", (string email) =>
{
    return orderService.GetOrdersByCustomerEmail(email);
})
.WithName("GetOrdersByCustomerEmail")
.WithOpenApi();

app.MapPost("/api/orders", (Order order) =>
{
    // Validar que hay items y actualizar stock
    decimal total = 0;
    foreach (var item in order.Items)
    {
        var product = productService.GetProductById(item.ProductId);
        if (product == null) return Results.BadRequest($"Producto {item.ProductId} no existe");
        
        if (!productService.UpdateStock(item.ProductId, item.Quantity))
            return Results.BadRequest($"Stock insuficiente para {product.Name}");
        
        total += item.Total;
    }
    
    order.Total = total;
    var newOrder = orderService.CreateOrder(order);
    return Results.Created($"/api/orders/{newOrder.Id}", newOrder);
})
.WithName("CreateOrder")
.WithOpenApi();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
