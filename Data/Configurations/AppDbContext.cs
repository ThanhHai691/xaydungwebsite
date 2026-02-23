using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Doan1.Entities;

namespace Doan1.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorymanagement>()
            .HasMany(x => x.CategorymanagementLines)
            .WithOne()
            .HasForeignKey(x => x.FatherId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Categorymanagement>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<Categorymanagement> Categorymanagements { get; set; }
    public DbSet<CategorymanagementLine> CategorymanagementLines { get; set; }
    public DbSet<Brandmanagement> Brandmanagements { get; set; }
    public DbSet<User> Users { get; set; }
   
}
       


