// Example: the smallest working EF Core program — an entity, a DbContext and a round trip through SQLite.
// Module: entity-framework-core/01-orm-and-dbcontext (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Email { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    // Each DbSet<T> is an entry point for queries and a table in the model.
    public DbSet<Customer> Customers => Set<Customer>();
}

public static class FirstContext
{
    // An in-memory SQLite database lives only as long as its connection stays open.
    public static SqliteConnection OpenInMemory()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    public static ShopContext Create(SqliteConnection connection)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .Options;
        return new ShopContext(options);
    }

    public static List<string> RoundTrip()
    {
        using SqliteConnection connection = OpenInMemory();

        using (ShopContext context = Create(connection))
        {
            context.Database.EnsureCreated();
            context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
            context.Customers.Add(new Customer { Name = "Linus" });
            context.SaveChanges();
        }

        // A new context instance: nothing is cached, the data really comes from the database.
        using ShopContext reader = Create(connection);
        return reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
    }
}
