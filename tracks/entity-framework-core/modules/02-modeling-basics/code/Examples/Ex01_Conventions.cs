// Example: what EF Core infers from a plain class without any configuration (conventions).
// Module: entity-framework-core/02-modeling-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL

    public int? StockLevel { get; set; }         // nullable value type -> NULL

    public DateTime CreatedUtc { get; set; }

    public bool IsActive { get; set; }

    public Category Category { get; set; } = null!;   // navigation, not a column

    public int CategoryId { get; set; }               // foreign key by convention: "<Navigation>Id"
}

public class Category
{
    public int CategoryId { get; set; }          // "<Type>Id" is also recognised as the key

    public required string Title { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class ConventionsContext(DbContextOptions<ConventionsContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    // Category has no DbSet, but it is reachable from Product, so EF Core adds it to the model.
}

public static class Conventions
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    // Tables in the model: Category was discovered through the navigation, its table is named after the class.
    public static List<string> TableNames()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Model.GetEntityTypes().Select(e => e.GetTableName()!).Order().ToList();
    }
}

public static class ModelingHelpers
{
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }
}
