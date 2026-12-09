using Microsoft.EntityFrameworkCore;
using Semestr4Task5.Models;

namespace Semestr4Task5.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Trip> Trips => Set<Trip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(u => u.UserName).IsUnique();
            entity.Property(u => u.UserName).HasMaxLength(50);
            entity.Property(u => u.Email).HasMaxLength(100);
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.Property(t => t.Cost).HasPrecision(12, 2);
            entity.Property(t => t.Title).HasMaxLength(100);
            entity.Property(t => t.Country).HasMaxLength(100);
            entity.Property(t => t.City).HasMaxLength(100);
            entity.HasOne(t => t.User)
                  .WithMany(u => u.Trips)
                  .HasForeignKey(t => t.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
