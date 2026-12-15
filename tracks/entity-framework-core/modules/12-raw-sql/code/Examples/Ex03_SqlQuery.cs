// Example: SqlQuery for scalars and DTOs, ExecuteSql for commands.
// Module: entity-framework-core/12-raw-sql (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

// A DTO that is not an entity: columns are matched by name.
public record CategoryTotal(string Category, decimal Total);

public static class SqlQueryExamples
{
    // Scalars must be returned in a column named Value.
    public static int[] Scalars(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<int>($"SELECT Stock AS Value FROM Products ORDER BY Id").ToArray();
    }

    public static CategoryTotal[] Dto(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"""
            SELECT c.Name AS Category, SUM(p.Price * p.Stock) AS Total
            FROM Products p JOIN Categories c ON c.Id = p.CategoryId
            GROUP BY c.Name ORDER BY c.Name
            """).ToArray();
    }

    // The DTO query is composable as well.
    public static string[] DtoComposed(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CategoryTotal>($"SELECT c.Name AS Category, 1.0 AS Total FROM Categories c")
            .Where(t => t.Category != "Toys").OrderBy(t => t.Category).Select(t => t.Category).ToArray();
    }

    // ExecuteSql sends a command and returns the number of affected rows; the tracker knows nothing about it.
    public static (int rows, decimal tracked, decimal inDatabase) ExecuteSqlVsTracker(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        int rows = context.Database.ExecuteSql($"UPDATE Products SET Price = Price + 1 WHERE CategoryId = {robot.CategoryId}");
        decimal inDb = context.Database.SqlQuery<decimal>($"SELECT Price AS Value FROM Products WHERE Id = {robot.Id}").Single();
        return (rows, robot.Price, inDb);
    }

    // Dynamic identifiers cannot be parameters: validate against a whitelist.
    public static string SafeOrder(ShopDatabase db, string column)
    {
        string[] allowed = ["Name", "Stock"];
        if (!allowed.Contains(column))
        {
            throw new ArgumentException("column is not allowed", nameof(column));
        }

        using ShopContext context = db.CreateContext();
#pragma warning disable EF1002
        return context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First().Name;
#pragma warning restore EF1002
    }
}
