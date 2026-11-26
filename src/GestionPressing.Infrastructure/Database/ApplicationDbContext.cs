using GestionPressing.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionPressing.Infrastructure.Database;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Company>()
            .HasIndex(c => c.CompanyCode)
            .IsUnique();

        modelBuilder.Entity<Company>()
            .Property(c => c.Name)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => new { u.CompanyId, u.UserName })
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.UserName)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.PasswordHash)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Company)
            .WithMany()
            .HasForeignKey(u => u.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
