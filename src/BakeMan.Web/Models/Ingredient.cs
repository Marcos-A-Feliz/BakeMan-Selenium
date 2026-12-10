using System.ComponentModel.DataAnnotations.Schema;

namespace BakeMan.Web.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public List<Ingredient> Ingredients { get; set; } = new();
}

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Unit { get; set; } = "Kilogram";
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal UnitPrice { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    [NotMapped]
    public bool IsLow => CurrentStock <= MinimumStock;
}

public class StockMovement
{
    public int Id { get; set; }
    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public string Type { get; set; } = "Entrada"; // Entrada | Salida
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public string? Reason { get; set; }          // solo salidas
    public DateTime Date { get; set; }
    public int? SupplierId { get; set; }         // solo entradas
    public Supplier? Supplier { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

// Los formularios reciben todo como texto para controlar los mensajes de validacion.
public class SupplierForm
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public Dictionary<string, string> Errors { get; set; } = new();
}

public class IngredientForm
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string Unit { get; set; } = "Kilogram";
    public string? Stock { get; set; }
    public string? Minimum { get; set; } = "0";
    public string? Price { get; set; }
    public string? SupplierId { get; set; }
    public Dictionary<string, string> Errors { get; set; } = new();
}

public class MovementForm
{
    public string? IngredientId { get; set; }
    public string? Quantity { get; set; }
    public string? Cost { get; set; }
    public string? Date { get; set; }
    public string? SupplierId { get; set; }
    public string? Reason { get; set; }
    public Dictionary<string, string> Errors { get; set; } = new();
}

public class DashboardModel
{
    public int TotalIngredients { get; set; }
    public int LowStock { get; set; }
    public decimal InventoryValue { get; set; }
    public int MovementsToday { get; set; }
}

public class InventoryReport
{
    public List<Ingredient> Rows { get; set; } = new();
    public decimal Total { get; set; }
    public DateTime GeneratedAt { get; set; }
}
