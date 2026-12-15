// Example: looking at the SQL and at what a query costs, without a stopwatch.
// Module: entity-framework-core/13-performance (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Analyze
{
    // ToQueryString shows the SQL without running the query.
    public static string QueryString(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int min = 10;
        return context.Products.Where(p => p.Stock > min).OrderBy(p => p.Name).Select(p => p.Name).ToQueryString();
    }

    // A projection reads only the needed columns; an entity reads them all.
    public static (string entity, string projection) ColumnsRead(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        static string Select(string sql)
        {
            int from = sql.IndexOf("FROM", StringComparison.Ordinal);
            return sql[sql.IndexOf("SELECT", StringComparison.Ordinal)..from].Replace("SELECT", "").Trim().Replace("\"p\".", "").Replace("\"", "");
        }
        return (Select(context.Products.ToQueryString()), Select(context.Products.Select(p => new { p.Name, p.Price }).ToQueryString()));
    }

    // Tracking costs: tracked queries keep every entity, no-tracking ones keep nothing.
    public static (int tracked, int noTracking) TrackerFootprint(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // The N+1 pattern shows up as a command count: every extra query is a round trip.
    public static (int perOrderCommands, int singleCommands) RoundTrips(ShopDatabase db)
    {
        int Count(Action<ShopContext> action)
        {
            int n = 0;
            using ShopContext c = db.CreateContext(_ => n++);
            action(c);
            return n;
        }

        int perOrder = Count(c =>
        {
            foreach (Order o in c.Orders.ToList())
            {
                _ = c.OrderLines.Where(l => l.OrderId == o.Id).Sum(l => l.Quantity);
            }
        });
        int single = Count(c => _ = c.Orders.Select(o => o.Lines.Sum(l => l.Quantity)).ToList());
        return (perOrder, single);
    }
}
