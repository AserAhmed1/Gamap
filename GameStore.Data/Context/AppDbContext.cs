using GameStore.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data.Context;

public class AppDbContext : DbContext
{
#region Constructor

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

#endregion
#region DbSets


    public DbSet<User> Users => Set<User>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<LibraryItem> LibraryItems => Set<LibraryItem>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

#endregion
#region Model Configuration


    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Game>()
            .Property(g => g.Price)
            .HasPrecision(18, 2);

        mb.Entity<OrderItem>()
            .Property(o => o.Price)
            .HasPrecision(18, 2);

        mb.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        mb.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<OrderItem>()
            .HasOne(oi => oi.Game)
            .WithMany(g => g.OrderItems)
            .HasForeignKey(oi => oi.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<LibraryItem>()
            .HasOne(li => li.User)
            .WithMany(u => u.Library)
            .HasForeignKey(li => li.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<LibraryItem>()
            .HasOne(li => li.Game)
            .WithMany(g => g.LibraryItems)
            .HasForeignKey(li => li.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<LibraryItem>()
            .HasIndex(li => new { li.UserId, li.GameId })
            .IsUnique();

        mb.Entity<WishlistItem>()
            .HasOne(wi => wi.User)
            .WithMany(u => u.Wishlist)
            .HasForeignKey(wi => wi.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<WishlistItem>()
            .HasOne(wi => wi.Game)
            .WithMany(g => g.WishlistItems)
            .HasForeignKey(wi => wi.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<WishlistItem>()
            .HasIndex(wi => new { wi.UserId, wi.GameId })
            .IsUnique();
    }



#endregion
}
