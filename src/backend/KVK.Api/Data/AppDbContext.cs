using Microsoft.EntityFrameworkCore;
using KVK.Api.Domain.Entities;

namespace KVK.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyMedia> PropertyMedia => Set<PropertyMedia>();
    public DbSet<Viewing> Viewings => Set<Viewing>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
    public DbSet<NotificationEvent> NotificationEvents => Set<NotificationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Property>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        modelBuilder.Entity<Client>()
            .HasIndex(x => x.Phone);

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(x => x.Token)
            .IsUnique();

        modelBuilder.Entity<RefreshToken>()
            .HasOne(x => x.UserAccount)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PropertyMedia>()
            .HasOne(x => x.Property)
            .WithMany(x => x.Media)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Viewing>()
            .HasOne(x => x.Client)
            .WithMany(x => x.Viewings)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Viewing>()
            .HasOne(x => x.Property)
            .WithMany(x => x.Viewings)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Deal>()
            .HasOne(x => x.Client)
            .WithMany(x => x.Deals)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Deal>()
            .HasOne(x => x.Property)
            .WithMany(x => x.Deals)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SavedSearch>()
            .HasOne(x => x.Client)
            .WithMany(x => x.SavedSearches)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NotificationEvent>()
            .HasOne(x => x.SavedSearch)
            .WithMany()
            .HasForeignKey(x => x.SavedSearchId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NotificationEvent>()
            .HasOne(x => x.Property)
            .WithMany()
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.State is EntityState.Modified);

        foreach (var entry in entries)
        {
            entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
