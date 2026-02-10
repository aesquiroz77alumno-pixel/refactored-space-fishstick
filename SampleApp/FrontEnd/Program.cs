using FrontEnd.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Configurar la URL del backend
var backendUrl = builder.Configuration["BACKEND_URL"] 
    ?? throw new InvalidOperationException("BACKEND_URL is not set");

builder.Services.AddHttpClient<WeatherForecastClient>(c =>
{
    var url = builder.Configuration["WEATHER_URL"] 
        ?? throw new InvalidOperationException("WEATHER_URL is not set");

    c.BaseAddress = new(url);
});

// Agregar clientes de la tienda
builder.Services.AddHttpClient<ProductClient>(c =>
{
    c.BaseAddress = new(backendUrl);
});

builder.Services.AddHttpClient<OrderClient>(c =>
{
    c.BaseAddress = new(backendUrl);
});

// Agregar servicio de carrito (singleton porque es en memoria)
builder.Services.AddScoped<CartService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
