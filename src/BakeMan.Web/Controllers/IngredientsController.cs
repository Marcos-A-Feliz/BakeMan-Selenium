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

    public async Task<IActionResult> Index(string? search)
    {
        var q = _db.Ingredients.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(i => EF.Functions.Like(i.Name, "%" + search.Trim() + "%"));
        ViewBag.Search = search;
        return View(await q.OrderBy(i => i.Name).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View(new IngredientForm());

    [HttpPost]
    public async Task<IActionResult> Create(IngredientForm form)
    {
        var ing = Validate(form);
        if (form.Errors.Count > 0) return View(form);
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
        return View(new IngredientForm
        {
            Name = ing.Name, Description = ing.Description, Unit = ing.Unit,
            Stock = ing.CurrentStock.ToString("0.##", CultureInfo.InvariantCulture),
            Price = ing.UnitPrice.ToString("0.##", CultureInfo.InvariantCulture),
            Supplier = ing.Supplier
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, IngredientForm form)
    {
        var ing = await _db.Ingredients.FindAsync(id);
        if (ing == null) return View("IngredientNotFound");
        var data = Validate(form);
        if (form.Errors.Count > 0) return View(form);
        ing.Name = data!.Name; ing.Description = data.Description; ing.Unit = data.Unit;
        ing.CurrentStock = data.CurrentStock; ing.UnitPrice = data.UnitPrice; ing.Supplier = data.Supplier;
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

        decimal stock = 0, price = 0;
        if (!decimal.TryParse(f.Stock, NumberStyles.Number, CultureInfo.InvariantCulture, out stock))
            f.Errors["Stock"] = "El stock debe estar entre 0 y 999999.99";
        else if (stock < 0) f.Errors["Stock"] = "El stock no puede ser negativo";
        else if (stock > 999999.99m) f.Errors["Stock"] = "El stock debe estar entre 0 y 999999.99";

        if (!decimal.TryParse(f.Price, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0)
            f.Errors["Price"] = "El precio debe ser mayor que 0";

        if (f.Errors.Count > 0) return null;
        return new Ingredient
        {
            Name = name, Description = f.Description, Unit = f.Unit,
            CurrentStock = stock, UnitPrice = price, Supplier = f.Supplier
        };
    }
}
