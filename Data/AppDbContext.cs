using Microsoft.EntityFrameworkCore;
using Practica01.Models;

namespace Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Personas> personas { get; set; }
    public DbSet<Articulos> articulos { get; set; }
    public DbSet<Entidades> entidades { get; set; }
    public DbSet<ArticuloEntidades> articuloEntidades { get; set; }
    public DbSet<BudgetLine> budgetLines { get; set; }
    public DbSet<Clientes> clientes { get; set; }
    public DbSet<Proveedores> proveedores { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BudgetLine>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });
    }
}