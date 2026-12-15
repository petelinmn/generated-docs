// Example: FromSql, parameters, composition and SQL injection.
// Module: entity-framework-core/12-raw-sql (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class FromSqlExamples
{
    static string OneLine(string message) => string.Join(' ', message.Split('\n').Skip(1).Select(l => l.Trim()));

    // An interpolated string becomes a parameter, not a part of the SQL text.
    public static (string[] names, string sql) Interpolated(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        int min = 7;
        string[] names = context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (names, OneLine(log.Single()));
    }

    // Gotcha: SQLite stores decimal as TEXT; in raw SQL the comparison is textual ('5' >= '30'), unlike in LINQ.
    public static (string[] rawSql, string[] linq) DecimalComparesAsText(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        decimal min = 30m;
        string[] raw = context.Products.FromSql($"SELECT * FROM Products WHERE Price >= {min}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        string[] linq = context.Products.Where(p => p.Price >= min).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
        return (raw, linq);
    }

    // The result of FromSql is composable: LINQ wraps it as a subquery.
    public static string Composed(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        _ = context.Products.FromSql($"SELECT * FROM Products").Where(p => p.Stock > 0).OrderBy(p => p.Price).ToList();
        return OneLine(log.Single());
    }

    // Include works on top of FromSql when the SQL returns all entity columns.
    public static int WithInclude(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.FromSql($"SELECT * FROM Products").Include(p => p.Category).Count(p => p.Category!.Name == "Toys");
    }

    // Concatenation is injectable: the quote breaks out of the literal and the filter is gone.
    public static (int injected, int parameterized) Injection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        string evil = "x' OR '1'='1";
#pragma warning disable EF1002
        int injected = context.Products.FromSqlRaw("SELECT * FROM Products WHERE Name = '" + evil + "'").Count();
#pragma warning restore EF1002
        int safe = context.Products.FromSql($"SELECT * FROM Products WHERE Name = {evil}").Count();
        return (injected, safe);
    }

    // FromSqlRaw with explicit parameters is the safe non-interpolated form.
    public static string[] RawWithParameter(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products
            .FromSqlRaw("SELECT * FROM Products WHERE CategoryId = @category", new SqliteParameter("@category", 1))
            .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // A query that skips a column the entity needs fails at materialization.
    public static string MissingColumn(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        try
        {
            _ = context.Products.FromSql($"SELECT Id, Name FROM Products").ToList();
            return "ok";
        }
        catch (Exception e)
        {
            return e.GetType().Name;
        }
    }
}
