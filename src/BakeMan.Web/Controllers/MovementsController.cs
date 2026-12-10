using System.Globalization;
using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Controllers;

[Authorize]
public class MovementsController : Controller
{
    private static readonly string[] Reasons = { "Producción", "Merma", "Ajuste" };
    private readonly AppDbContext _db;
    public MovementsController(AppDbContext db) => _db = db;

    private async Task LoadLists()
    {
        ViewBag.Ingredients = (await _db.Ingredients.ToListAsync()).OrderBy(i => i.Name).ToList();
        ViewBag.Suppliers = (await _db.Suppliers.ToListAsync()).OrderBy(s => s.Name).ToList();
        ViewBag.Reasons = Reasons;
    }

    // Historial de movimientos (entradas y salidas)
    public async Task<IActionResult> Index()
    {
        var list = await _db.Movements.Include(m => m.Ingredient).Include(m => m.Supplier).ToListAsync();
        return View(list.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).ToList());
    }

    // HU-02: entradas
    [HttpGet]
    public async Task<IActionResult> Entry()
    {
        await LoadLists();
        return View(new MovementForm { Date = DateTime.Today.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Entry(MovementForm f)
    {
        var (ingredient, qty) = await ValidateCommon(f);

        decimal cost = 0;
        var costText = (f.Cost ?? "").Trim();
        if (costText.Length > 0 &&
            (!decimal.TryParse(costText, NumberStyles.Number, CultureInfo.InvariantCulture, out cost) || cost < 0))
            f.Errors["Cost"] = "El costo no puede ser negativo";

        DateTime date = DateTime.Today;
        if (!DateTime.TryParseExact((f.Date ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
            f.Errors["Date"] = "La fecha no es válida";
        else if (date.Date > DateTime.Today)
            f.Errors["Date"] = "La fecha no puede ser futura";

        if (f.Errors.Count > 0) { await LoadLists(); return View(f); }

        ingredient!.CurrentStock += qty;
        _db.Movements.Add(new StockMovement
        {
            IngredientId = ingredient.Id, Type = "Entrada", Quantity = qty, UnitCost = cost, Date = date,
            SupplierId = int.TryParse(f.SupplierId, out var sid) ? sid : null
        });
        await _db.SaveChangesAsync();
        TempData["Message"] = "Entrada registrada";
        return Redirect("/Movements");
    }

    // HU-03: salidas
    [HttpGet]
    public async Task<IActionResult> Exit()
    {
        await LoadLists();
        return View(new MovementForm());
    }

    [HttpPost]
    public async Task<IActionResult> Exit(MovementForm f)
    {
        var (ingredient, qty) = await ValidateCommon(f);

        if (!Reasons.Contains(f.Reason)) f.Errors["Reason"] = "Selecciona un motivo";
        if (ingredient != null && !f.Errors.ContainsKey("Quantity") && qty > ingredient.CurrentStock)
            f.Errors["Quantity"] = "La cantidad supera el stock disponible";

        if (f.Errors.Count > 0) { await LoadLists(); return View(f); }

        ingredient!.CurrentStock -= qty;
        _db.Movements.Add(new StockMovement
        {
            IngredientId = ingredient.Id, Type = "Salida", Quantity = qty, Reason = f.Reason, Date = DateTime.Today
        });
        await _db.SaveChangesAsync();
        TempData["Message"] = "Salida registrada";
        return Redirect("/Movements");
    }

    private async Task<(Ingredient? ingredient, decimal qty)> ValidateCommon(MovementForm f)
    {
        Ingredient? ingredient = null;
        if (int.TryParse(f.IngredientId, out var id)) ingredient = await _db.Ingredients.FindAsync(id);
        if (ingredient == null) f.Errors["Ingredient"] = "Selecciona un ingrediente";

        if (!decimal.TryParse(f.Quantity, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty)
            || qty <= 0 || qty > 999999.99m)
            f.Errors["Quantity"] = "La cantidad debe ser mayor que 0";
        return (ingredient, qty);
    }
}
