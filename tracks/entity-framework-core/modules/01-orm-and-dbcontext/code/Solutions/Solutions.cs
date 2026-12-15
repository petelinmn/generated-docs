// Solutions to the exercises of module entity-framework-core/01-orm-and-dbcontext.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Solutions;

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public decimal Price { get; set; }
}

public class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public static class Exercises
{
    public static CatalogContext CreateCatalog(SqliteConnection connection, Action<string>? log = null)
    {
        DbContextOptionsBuilder<CatalogContext> builder = new DbContextOptionsBuilder<CatalogContext>().UseSqlite(connection);
        if (log is not null)
        {
            builder.LogTo(log, [RelationalEventId.CommandExecuted]);
        }

        return new CatalogContext(builder.Options);
    }

    // Exercise 1: store products and return the names of those cheaper than a limit, cheapest first.
    public static List<string> CheapProducts(decimal limit)
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using CatalogContext context = CreateCatalog(connection);
        context.Database.EnsureCreated();
        context.Products.AddRange(
            new Product { Name = "Pen", Price = 2m },
            new Product { Name = "Notebook", Price = 5m },
            new Product { Name = "Backpack", Price = 40m });
        context.SaveChanges();

        // Filtering and ordering run in the database; the limit travels as a parameter.
        return context.Products.Where(p => p.Price < limit).OrderBy(p => p.Price).Select(p => p.Name).ToList();
    }

    // Exercise 2: count how many SQL commands a block of work sends to the database.
    public static int CountCommands(Action<CatalogContext> work)
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        int count = 0;
        using CatalogContext context = CreateCatalog(connection, _ => count++);
        context.Database.EnsureCreated();
        count = 0;
        work(context);
        return count;
    }

    // Exercise 3: a fresh context sees committed data, the old one keeps its tracked instance.
    public static (bool sameInstance, string nameInSecond) TwoContexts()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using CatalogContext first = CreateCatalog(connection);
        first.Database.EnsureCreated();
        first.Products.Add(new Product { Name = "Pen", Price = 2m });
        first.SaveChanges();

        using CatalogContext second = CreateCatalog(connection);
        Product p1 = first.Products.Single();
        Product p2 = second.Products.Single();
        p1.Name = "Changed in memory only";
        return (ReferenceEquals(p1, p2), p2.Name);
    }
}
