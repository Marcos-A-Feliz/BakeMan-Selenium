using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Inventory()
    {
        var rows = (await _db.Ingredients.ToListAsync()).OrderBy(i => i.Name).ToList();
        return View(new InventoryReport
        {
            Rows = rows,
            Total = rows.Sum(i => i.CurrentStock * i.UnitPrice),
            GeneratedAt = DateTime.Now
        });
    }
}
