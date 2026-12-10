using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var ingredients = await _db.Ingredients.ToListAsync();
        var movements = await _db.Movements.ToListAsync();
        return View(new DashboardModel
        {
            TotalIngredients = ingredients.Count,
            LowStock = ingredients.Count(i => i.CurrentStock <= i.MinimumStock),
            InventoryValue = ingredients.Sum(i => i.CurrentStock * i.UnitPrice),
            MovementsToday = movements.Count(m => m.Date.Date == DateTime.Today)
        });
    }
}
