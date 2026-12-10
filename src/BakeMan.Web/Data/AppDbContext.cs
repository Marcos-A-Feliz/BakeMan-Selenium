using BakeMan.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<StockMovement> Movements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Ingredient>().HasOne(i => i.Supplier).WithMany(s => s.Ingredients)
            .HasForeignKey(i => i.SupplierId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<StockMovement>().HasOne(m => m.Supplier).WithMany()
            .HasForeignKey(m => m.SupplierId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<StockMovement>().HasOne(m => m.Ingredient).WithMany()
            .HasForeignKey(m => m.IngredientId).OnDelete(DeleteBehavior.Cascade);
    }
}
