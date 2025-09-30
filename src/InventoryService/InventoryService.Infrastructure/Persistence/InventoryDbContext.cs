using Microsoft.EntityFrameworkCore;
using InventoryService.Domain.Entities;
using InventoryService.Domain.ValueObjects;

namespace InventoryService.Infrastructure.Persistence;

public class InventoryDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.Stock)
            .HasConversion(
                stock => stock.Value,           // to DB (int)
                value => new StockQuantity(value) // from DB (int -> ValueObject)
            )
            .IsRequired();
    }
}