using BakeMan.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BakeMan.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
}
