using System.Text.RegularExpressions;
using BakeMan.Web.Data;
using BakeMan.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Controllers;

[Authorize]
public class SuppliersController : Controller
{
    private readonly AppDbContext _db;
    public SuppliersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var list = await _db.Suppliers.ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
            list = list.Where(s => s.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Search = search;
        return View(list.OrderBy(s => s.Name).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new SupplierForm());

    [HttpPost]
    public async Task<IActionResult> Create(SupplierForm form)
    {
        await Validate(form, null);
        if (form.Errors.Count > 0) return View(form);
        _db.Suppliers.Add(new Supplier { Name = form.Name!.Trim(), Phone = form.Phone, Email = form.Email });
        await _db.SaveChangesAsync();
        TempData["Message"] = "Proveedor creado";
        return Redirect("/Suppliers");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return View("SupplierNotFound");
        return View(new SupplierForm { Name = s.Name, Phone = s.Phone, Email = s.Email });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, SupplierForm form)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return View("SupplierNotFound");
        await Validate(form, id);
        if (form.Errors.Count > 0) return View(form);
        s.Name = form.Name!.Trim(); s.Phone = form.Phone; s.Email = form.Email;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Proveedor actualizado";
        return Redirect("/Suppliers");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return View("SupplierNotFound");
        return View(s);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return View("SupplierNotFound");
        if (await _db.Ingredients.AnyAsync(i => i.SupplierId == id))
        {
            TempData["Error"] = "No se puede eliminar un proveedor con ingredientes asociados";
            return Redirect("/Suppliers");
        }
        _db.Suppliers.Remove(s);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Proveedor eliminado";
        return Redirect("/Suppliers");
    }

    private async Task Validate(SupplierForm f, int? currentId)
    {
        var name = (f.Name ?? "").Trim();
        if (name.Length == 0) f.Errors["Name"] = "El nombre es obligatorio";
        else if (name.Length > 100) f.Errors["Name"] = "El nombre no puede superar 100 caracteres";
        else
        {
            var all = await _db.Suppliers.ToListAsync();
            if (all.Any(s => s.Id != currentId && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
                f.Errors["Name"] = "Ya existe un proveedor con ese nombre";
        }
        var email = (f.Email ?? "").Trim();
        if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            f.Errors["Email"] = "El correo no tiene un formato válido";
    }
}
