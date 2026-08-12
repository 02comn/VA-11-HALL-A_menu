using VA11HALLA_menu.Domain.Services;
using VA11HALLA_menu.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add MVC Services
builder.Services.AddControllersWithViews();

// Register DDD Dependencies
builder.Services.AddScoped<DrinkMixingService>();
builder.Services.AddScoped<DrinkCatalogRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Bartender}/{action=Index}/{id?}");

app.Run();