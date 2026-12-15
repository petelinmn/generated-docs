// Example: context pooling, keyset paging and an index seen in the query plan.
// Module: entity-framework-core/13-performance (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public class IndexedContext(DbContextOptions<IndexedContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Product>().HasIndex(p => p.Name);
}

public static class PoolingAndPaging
{
    // A pooled factory hands the same instance back after it is disposed, and resets its state.
    public static (bool sameInstance, int trackedAfterReturn) Pooling(ShopDatabase db)
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddPooledDbContextFactory<ShopContext>(o => o.UseSqlite(db.Connection))
            .BuildServiceProvider();
        var factory = provider.GetRequiredService<IDbContextFactory<ShopContext>>();
        ShopContext first = factory.CreateDbContext();
        _ = first.Products.ToList();
        int trackedBefore = first.ChangeTracker.Entries().Count();
        first.Dispose();
        ShopContext second = factory.CreateDbContext();
        bool same = ReferenceEquals(first, second);
        int tracked = second.ChangeTracker.Entries().Count();
        second.Dispose();
        return (same && trackedBefore == 6, tracked);
    }

    // Offset paging: the database still walks the skipped rows.
    public static string OffsetSql(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.OrderBy(p => p.Id).Skip(20).Take(10).ToQueryString();
    }

    // Keyset paging: continue after the last key, the cost does not grow with the page number.
    public static (string sql, string[] page2) Keyset(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int lastId = 3;
        IQueryable<Product> query = context.Products.Where(p => p.Id > lastId).OrderBy(p => p.Id).Take(2);
        return (query.ToQueryString(), query.Select(p => p.Name).ToArray());
    }

    // The plan shows an index search instead of a table scan.
    public static (string withIndex, string withoutIndex) QueryPlans()
    {
        using var db = new Mem<IndexedContext>(o => new IndexedContext(o));
        using IndexedContext context = db.Create();
        // The plan rows have the columns id, parent, notused, detail.
        string WithAlias(string sql) => string.Join(" | ", context.Database.SqlQueryRaw<PlanRow>($"EXPLAIN QUERY PLAN {sql}").AsEnumerable().Select(r => r.Detail));
        return (WithAlias("SELECT * FROM Products WHERE Name = 'x'"), WithAlias("SELECT * FROM Products WHERE Price = 1"));
    }
}

public record PlanRow(int Id, int Parent, int Notused, string Detail);
