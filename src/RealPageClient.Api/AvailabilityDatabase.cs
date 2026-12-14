using Microsoft.EntityFrameworkCore;

namespace Shane32.RealPageClient.Api;

internal sealed class AvailabilityDatabase(DbContextOptions<AvailabilityDatabase> options) : DbContext(options)
{
    public DbSet<AllowedOrigin> AllowedOrigins => Set<AllowedOrigin>();
    public DbSet<AllowedProperty> AllowedProperties => Set<AllowedProperty>();
    public DbSet<UnitCache> UnitCaches => Set<UnitCache>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AllowedOrigin>().HasKey(origin => origin.Origin);

        modelBuilder.Entity<AllowedProperty>(property => {
            property.HasKey(entry => entry.PropertyId);
            property.Property(entry => entry.PropertyId).ValueGeneratedNever();
        });

        modelBuilder.Entity<UnitCache>(cache => {
            cache.HasKey(entry => entry.PropertyId);
            cache.HasOne<AllowedProperty>()
                .WithOne()
                .HasForeignKey<UnitCache>(entry => entry.PropertyId);
        });
    }
}

internal sealed class AllowedOrigin
{
    public required string Origin { get; init; }
}

internal sealed class AllowedProperty
{
    public int PropertyId { get; init; }
    public int PmcId { get; set; }
}

internal sealed class UnitCache
{
    public int PropertyId { get; init; }
    public int PmcId { get; init; }
    public long FetchedUtcTicks { get; init; }
    public required string Payload { get; init; }
}
