using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SafeVault.Models;

namespace SafeVault.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<VaultEntry> VaultEntries => Set<VaultEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<VaultEntry>(entity =>
        {
            entity.HasIndex(entry => entry.OwnerId);
            entity.Property(entry => entry.Title).IsRequired().HasMaxLength(100);
            entity.Property(entry => entry.AccountUsername).IsRequired().HasMaxLength(128);
            entity.Property(entry => entry.Secret).IsRequired().HasMaxLength(256);
            entity.Property(entry => entry.Notes).HasMaxLength(500);

            entity.HasOne(entry => entry.Owner)
                .WithMany(user => user.VaultEntries)
                .HasForeignKey(entry => entry.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
