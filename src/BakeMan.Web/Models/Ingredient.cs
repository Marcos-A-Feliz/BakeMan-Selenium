namespace BakeMan.Web.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Unit { get; set; } = "Kilogram";
    public decimal CurrentStock { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Supplier { get; set; }
}

// Los campos numericos llegan como texto para controlar los mensajes de validacion.
public class IngredientForm
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string Unit { get; set; } = "Kilogram";
    public string? Stock { get; set; }
    public string? Price { get; set; }
    public string? Supplier { get; set; }
    public Dictionary<string, string> Errors { get; set; } = new();
}
