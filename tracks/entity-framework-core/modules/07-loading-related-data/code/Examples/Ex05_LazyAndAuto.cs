// Example: lazy loading with proxies and AutoInclude, each in a small context of its own.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

// Lazy-loading proxies need public virtual navigations.
public class Dept
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public virtual List<Emp> Emps { get; set; } = [];
}

public class Emp
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int DeptId { get; set; }

    public virtual Dept? Dept { get; set; }
}

public class LazyContext(DbContextOptions<LazyContext> options) : DbContext(options)
{
    public DbSet<Dept> Depts => Set<Dept>();

    public DbSet<Emp> Emps => Set<Emp>();
}

// The same Category/Product classes as the shop, but Product.Category is always included.
public class AutoContext(DbContextOptions<AutoContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Product>().Navigation(p => p.Category).AutoInclude();
}

public static class LazyAndAuto
{
    static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    // Every first access of a navigation sends its own query: 1 for the list + 1 per department.
    public static (int commands, int[] sizes) LazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.AddRange(
                new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }, new Emp { Name = "b" }] },
                new Dept { Name = "Ops", Emps = [new Emp { Name = "c" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .UseLazyLoadingProxies()
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.OrderBy(d => d.Id).ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // Without proxies the same code sees empty collections and sends no extra queries.
    public static (int commands, int[] sizes) NoLazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.Add(new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // AutoInclude loads the category with no Include; IgnoreAutoIncludes switches it off per query.
    public static (string? withAuto, string? ignored) AutoInclude()
    {
        using SqliteConnection connection = Open();
        var options = new DbContextOptionsBuilder<AutoContext>().UseSqlite(connection).Options;
        using var context = new AutoContext(options);
        context.Database.EnsureCreated();
        context.Products.Add(new Product { Name = "Kite", Category = new Category { Name = "Toys" } });
        context.SaveChanges();
        context.ChangeTracker.Clear();

        string? withAuto = context.Products.Single().Category?.Name;
        context.ChangeTracker.Clear();
        string? ignored = context.Products.IgnoreAutoIncludes().Single().Category?.Name;
        return (withAuto, ignored);
    }
}
