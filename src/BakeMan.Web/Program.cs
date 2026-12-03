using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite($"Data Source={Path.Combine(builder.Environment.ContentRootPath, "bakeman.db")}"));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/Login"; });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Ingredients.Any())
    {
        db.Ingredients.AddRange(
            new Ingredient { Name = "Harina de trigo", Description = "Harina de uso general", Unit = "Kilogram", CurrentStock = 50, UnitPrice = 1.20m, Supplier = "Molinos del Caribe" },
            new Ingredient { Name = "Azúcar blanca", Description = "Azúcar refinada", Unit = "Kilogram", CurrentStock = 30, UnitPrice = 0.95m, Supplier = "Central Azucarero" },
            new Ingredient { Name = "Levadura seca", Description = "Levadura instantánea", Unit = "Gram", CurrentStock = 500, UnitPrice = 0.02m, Supplier = "Distribuidora Pan" },
            new Ingredient { Name = "Mantequilla", Description = "Sin sal", Unit = "Kilogram", CurrentStock = 12, UnitPrice = 6.50m, Supplier = "Lácteos Quisqueya" },
            new Ingredient { Name = "Sal fina", Description = "Sal de mesa", Unit = "Kilogram", CurrentStock = 20, UnitPrice = 0.50m, Supplier = "Salinas del Sur" });
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/Ingredients"));
app.MapControllerRoute("default", "{controller=Ingredients}/{action=Index}/{id?}");
app.Run();
