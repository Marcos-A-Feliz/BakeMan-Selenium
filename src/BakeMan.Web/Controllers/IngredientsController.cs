using System.Globalization;
using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Controllers;

[Authorize]
public class IngredientsController : Controller
{
    private readonly AppDbContext _db;
    public IngredientsController(AppDbContext db) => _db = db;

    private async Task LoadSuppliers() =>
        ViewBag.Suppliers = await _db.Suppliers.OrderBy(s => s.Name).ToListAsync();

    public async Task<IActionResult> Index(string? search)
    {
        var list = await _db.Ingredients.Include(i => i.Supplier).ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
            list = list.Where(i => i.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Search = search;
        return View(list.OrderBy(i => i.Name).ToList());
    }

    // HU-04: ingredientes en o por debajo de su stock minimo, del mas urgente al menos urgente.
    public async Task<IActionResult> LowStock()
    {
        var all = await _db.Ingredients.Include(i => i.Supplier).ToListAsync();
        var low = all.Where(i => i.CurrentStock <= i.MinimumStock)
            .OrderBy(i => i.MinimumStock == 0 ? 0m : i.CurrentStock / i.MinimumStock)
            .ThenBy(i => i.Name)
            .ToList();
        return View(low);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadSuppliers();
        return View(new IngredientForm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(IngredientForm form)
    {
        var ing = Validate(form);
        if (form.Errors.Count > 0) { await LoadSuppliers(); return View(form); }
        _db.Ingredients.Add(ing!);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Ingrediente creado";
        return Redirect("/Ingredients");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ing = await _db.Ingredients.FindAsync(id);
        if (ing == null) return View("IngredientNotFound");
        await LoadSuppliers();
        return View(new IngredientForm
        {
            Name = ing.Name, Description = ing.Description, Unit = ing.Unit,
            Stock = ing.CurrentStock.ToString("0.##", CultureInfo.InvariantCulture),
            Minimum = ing.MinimumStock.ToString("0.##", CultureInfo.InvariantCulture),
            Price = ing.UnitPrice.ToString("0.##", CultureInfo.InvariantCulture),
            SupplierId = ing.SupplierId?.ToString()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, IngredientForm form)
    {
        var ing = await _db.Ingredients.FindAsync(id);
        if (ing == null) return View("IngredientNotFound");
        var data = Validate(form);
        if (form.Errors.Count > 0) { await LoadSuppliers(); return View(form); }
        ing.Name = data!.Name; ing.Description = data.Description; ing.Unit = data.Unit;
        ing.CurrentStock = data.CurrentStock; ing.MinimumStock = data.MinimumStock;
        ing.UnitPrice = data.UnitPrice; ing.SupplierId = data.SupplierId;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Ingrediente actualizado";
        return Redirect("/Ingredients");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var ing = await _db.Ingredients.FindAsync(id);
        if (ing == null) return View("IngredientNotFound");
        return View(ing);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ing = await _db.Ingredients.FindAsync(id);
        if (ing == null) return View("IngredientNotFound");
        _db.Ingredients.Remove(ing);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Ingrediente eliminado";
        return Redirect("/Ingredients");
    }

    private static Ingredient? Validate(IngredientForm f)
    {
        var name = (f.Name ?? "").Trim();
        if (name.Length == 0) f.Errors["Name"] = "El nombre es obligatorio";
        else if (name.Length > 100) f.Errors["Name"] = "El nombre no puede superar 100 caracteres";

        if (!decimal.TryParse(f.Stock, NumberStyles.Number, CultureInfo.InvariantCulture, out var stock))
            f.Errors["Stock"] = "El stock debe estar entre 0 y 999999.99";
        else if (stock < 0) f.Errors["Stock"] = "El stock no puede ser negativo";
        else if (stock > 999999.99m) f.Errors["Stock"] = "El stock debe estar entre 0 y 999999.99";

        decimal minimum = 0;
        var minText = (f.Minimum ?? "").Trim();
        if (minText.Length > 0 &&
            (!decimal.TryParse(minText, NumberStyles.Number, CultureInfo.InvariantCulture, out minimum) || minimum < 0))
            f.Errors["Minimum"] = "El stock mínimo debe ser 0 o mayor";

        if (!decimal.TryParse(f.Price, NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price <= 0)
            f.Errors["Price"] = "El precio debe ser mayor que 0";

        int? supplierId = int.TryParse(f.SupplierId, out var sid) ? sid : null;

        if (f.Errors.Count > 0) return null;
        return new Ingredient
        {
            Name = name, Description = f.Description, Unit = f.Unit,
            CurrentStock = stock, MinimumStock = minimum, UnitPrice = price, SupplierId = supplierId
        };
    }
}
