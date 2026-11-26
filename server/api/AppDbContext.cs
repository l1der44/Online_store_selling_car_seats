using lab4_13.Server.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_13.Server.api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<CarSeat> CarSeats => Set<CarSeat>();
    public DbSet<PriceHistoryEntry> PriceHistory => Set<PriceHistoryEntry>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e => e.HasIndex(u => u.Email).IsUnique());
        b.Entity<Session>(e => e.HasIndex(s => s.Token).IsUnique());
        b.Entity<CarSeat>(e => e.HasIndex(x => x.Model).IsUnique());
        b.Entity<PriceHistoryEntry>(e => e.HasOne(x => x.CarSeat).WithMany(x => x.PriceHistory).HasForeignKey(x => x.CarSeatId));
        b.Entity<CartItem>(e => e.HasOne(x => x.CarSeat).WithMany().HasForeignKey(x => x.CarSeatId));
    }
}
