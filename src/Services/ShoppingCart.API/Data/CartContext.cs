using Microsoft.EntityFrameworkCore;
using ShoppingCart.API.Models;

namespace ShoppingCart.API.Data;

public sealed class CartContext(DbContextOptions<CartContext> options) : DbContext(options)
{
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<CartItem>().HasIndex(x => new { x.BuyerId, x.ProductId }).IsUnique();
    }
}
