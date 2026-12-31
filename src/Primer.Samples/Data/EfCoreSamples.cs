using Microsoft.EntityFrameworkCore;

namespace Primer.Samples.Data;

/// <summary>
/// EF Core samples that run against SQLite, covering features from EF 8 through EF 11
/// that do not require SQL Server-only types.
/// </summary>
public static class EfCoreSamples
{
    public static async Task<string> Example_ComplexType()
    {
        await using var db = await CatalogContext.CreateAsync();
        db.Stores.Add(new Store
        {
            Name = "Harbor",
            Address = new Address { City = "Seattle", PostalCode = "98101" },
        });
        await db.SaveChangesAsync();
        var store = await db.Stores.SingleAsync();
        return $"{store.Name}:{store.Address.City}";
    }

    public static async Task<int> Example_PrimitiveCollection()
    {
        await using var db = await CatalogContext.CreateAsync();
        db.Stores.Add(new Store
        {
            Name = "Tags",
            Address = new Address { City = "Austin", PostalCode = "78701" },
            Tags = ["retail", "flagship"],
        });
        await db.SaveChangesAsync();
        return (await db.Stores.SingleAsync()).Tags.Count;
    }

    public static async Task<int> Example_ExecuteUpdate()
    {
        await using var db = await CatalogContext.CreateAsync();
        db.Stores.AddRange(
            new Store { Name = "A", Address = new Address { City = "X", PostalCode = "1" }, IsOpen = true },
            new Store { Name = "B", Address = new Address { City = "Y", PostalCode = "2" }, IsOpen = true });
        await db.SaveChangesAsync();
        return await db.Stores.Where(store => store.IsOpen).ExecuteUpdateAsync(setters => setters.SetProperty(store => store.IsOpen, false));
    }

    public static async Task<int> Example_NamedQueryFilters()
    {
        await using var db = await CatalogContext.CreateAsync(tenantId: 7);
        db.Stores.AddRange(
            new Store { Name = "Live", TenantId = 7, IsDeleted = false, Address = new Address { City = "X", PostalCode = "1" } },
            new Store { Name = "Gone", TenantId = 7, IsDeleted = true, Address = new Address { City = "X", PostalCode = "1" } },
            new Store { Name = "Other", TenantId = 8, IsDeleted = false, Address = new Address { City = "X", PostalCode = "1" } });
        await db.SaveChangesAsync();
        return await db.Stores.CountAsync();
    }

    public static async Task<int> Example_IgnoreNamedFilter()
    {
        await using var db = await CatalogContext.CreateAsync(tenantId: 7);
        db.Stores.AddRange(
            new Store { Name = "Live", TenantId = 7, IsDeleted = false, Address = new Address { City = "X", PostalCode = "1" } },
            new Store { Name = "Gone", TenantId = 7, IsDeleted = true, Address = new Address { City = "X", PostalCode = "1" } });
        await db.SaveChangesAsync();
        return await db.Stores.IgnoreQueryFilters(["SoftDeletionFilter"]).CountAsync();
    }

    public static async Task<string> Example_JsonColumn()
    {
        await using var db = await CatalogContext.CreateAsync();
        db.Stores.Add(new Store
        {
            Name = "Json",
            Address = new Address { City = "X", PostalCode = "1" },
            Metadata = new StoreMetadata { Region = "west", Rating = 5 },
        });
        await db.SaveChangesAsync();
        var store = await db.Stores.SingleAsync();
        return $"{store.Metadata.Region}:{store.Metadata.Rating}";
    }
}

public sealed class CatalogContext : DbContext
{
    private readonly int _tenantId;

    private CatalogContext(DbContextOptions<CatalogContext> options, int tenantId)
        : base(options)
    {
        _tenantId = tenantId;
    }

    public DbSet<Store> Stores => Set<Store>();

    public static async Task<CatalogContext> CreateAsync(int tenantId = 1)
    {
        var options = new DbContextOptionsBuilder<CatalogContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var context = new CatalogContext(options, tenantId);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();
        return context;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ComplexProperty(store => store.Address);
            entity.ComplexProperty(store => store.Metadata, builder => builder.ToJson());
            entity.PrimitiveCollection(store => store.Tags);
            entity.HasQueryFilter("SoftDeletionFilter", store => !store.IsDeleted);
            entity.HasQueryFilter("TenantFilter", store => store.TenantId == _tenantId);
        });
    }
}

public sealed class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TenantId { get; set; } = 1;
    public bool IsDeleted { get; set; }
    public bool IsOpen { get; set; } = true;
    public Address Address { get; set; } = new();
    public StoreMetadata Metadata { get; set; } = new();
    public List<string> Tags { get; set; } = [];
}

public sealed class Address
{
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}

public sealed class StoreMetadata
{
    public string Region { get; set; } = string.Empty;
    public int Rating { get; set; }
}
