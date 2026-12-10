using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddControllersWithViews();
// Archivo nuevo para el Release 1 (el esquema cambio respecto a la Tarea 4).
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite($"Data Source={Path.Combine(builder.Environment.ContentRootPath, "bakeman_release1.db")}"));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/Login"; });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Suppliers.Any())
    {
        var molinos = new Supplier { Name = "Molinos del Caribe", Phone = "809-555-0101", Email = "ventas@molinos.com" };
        var azucar = new Supplier { Name = "Central Azucarero", Phone = "809-555-0102", Email = "info@azucarero.com" };
        var pan = new Supplier { Name = "Distribuidora Pan", Phone = "809-555-0103", Email = "pedidos@distpan.com" };
        var lacteos = new Supplier { Name = "Lácteos Quisqueya", Phone = "809-555-0104", Email = "contacto@lacteos.com" };
        var salinas = new Supplier { Name = "Salinas del Sur", Phone = "809-555-0105", Email = "ventas@salinas.com" };
        db.Suppliers.AddRange(molinos, azucar, pan, lacteos, salinas);
        db.Ingredients.AddRange(
            new Ingredient { Name = "Harina de trigo", Description = "Harina de uso general", Unit = "Kilogram", CurrentStock = 50, MinimumStock = 20, UnitPrice = 1.20m, Supplier = molinos },
            new Ingredient { Name = "Azúcar blanca", Description = "Azúcar refinada", Unit = "Kilogram", CurrentStock = 30, MinimumStock = 10, UnitPrice = 0.95m, Supplier = azucar },
            new Ingredient { Name = "Levadura seca", Description = "Levadura instantánea", Unit = "Gram", CurrentStock = 500, MinimumStock = 100, UnitPrice = 0.02m, Supplier = pan },
            new Ingredient { Name = "Mantequilla", Description = "Sin sal", Unit = "Kilogram", CurrentStock = 12, MinimumStock = 15, UnitPrice = 6.50m, Supplier = lacteos },
            new Ingredient { Name = "Sal fina", Description = "Sal de mesa", Unit = "Kilogram", CurrentStock = 20, MinimumStock = 5, UnitPrice = 0.50m, Supplier = salinas });
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/Dashboard"));
app.MapControllerRoute("default", "{controller=Dashboard}/{action=Index}/{id?}");
app.Run();
