using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Models;

namespace Semestr4Task4.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasIndex(b => b.Title);
        modelBuilder.Entity<Book>().HasIndex(b => b.Author);
        modelBuilder.Entity<Book>().HasIndex(b => b.Category);
        modelBuilder.Entity<Book>().HasIndex(b => b.Year);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId);
        modelBuilder.Entity<Order>().HasOne(o => o.Book).WithMany().HasForeignKey(o => o.BookId);
        modelBuilder.Entity<Notification>().HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId);
        modelBuilder.Entity<Notification>().HasIndex(n => new { n.OrderId, n.Kind });
    }
}
