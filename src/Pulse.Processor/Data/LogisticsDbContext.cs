using Microsoft.EntityFrameworkCore;
namespace Pulse.Processor.Data;

// The DbContext is the core of Entity Framework Core. 
// We receive DbContextOptions (injected by Aspire/DI) and pass them directly 
// down to the base DbContext.
public class LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : DbContext(options)
{
    // A DbSet<T> represents a collection of all entities in the context.
    public DbSet<ProcessedPackage> Packages => Set<ProcessedPackage>();

    // This is where you configure the mapping between your C# classes 
    // and the relational tables using the Fluent API.
    // This approach replaces the need for scattering annotations (like @Entity, @Table, @Id) 
    // across your domain classes, keeping your domain models "pure" (POCOs).
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensures the injected modelBuilder is not null before we use it.
        ArgumentNullException.ThrowIfNull(modelBuilder);
        // Always call the base implementation first to apply default conventions.
        base.OnModelCreating(modelBuilder);
        // Here we configure the ProcessedPackage entity mapping.
        // We use C# discards ('_ =') because the Fluent API returns builder objects we don't need to capture.
        _ = modelBuilder.Entity<ProcessedPackage>(entity =>
        {
            // Maps the entity to a specific table name.
            _ = entity.ToTable("ProcessedPackages");
            // Explicitly defines the Primary Key. EF Core would infer this automatically because the property is 
            // named "Id", but explicit configuration prevents accidental breaks if the property is renamed later.
            _ = entity.HasKey(e => e.Id);
            // Unique index on OriginalPackageId to prevent duplicate entries.
            _ = entity.HasIndex(e => e.OriginalPackageId).IsUnique();
        });
    }
}