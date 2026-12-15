// Example: grouping and aggregation translated to GROUP BY.
// Module: entity-framework-core/03-querying-with-linq (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record CategoryStat(string Category, int Products, decimal MaxPrice);

public static class Grouping
{
    static IQueryable<CategoryStat> Stats(ShopContext context) =>
        context.Products
            .GroupBy(p => p.Category!.Name)
            .OrderBy(g => g.Key)
            .Select(g => new CategoryStat(g.Key, g.Count(), g.Max(p => p.Price)));

    public static List<CategoryStat> ByCategory(ShopContext context) =>
        Stats(context).ToList();

    public static string ByCategorySql(ShopContext context) => Stats(context).ToQueryString();

    // Aggregates over related rows: the revenue of each order.
    public static List<(int orderId, decimal total)> OrderTotals(ShopContext context) =>
        context.Orders
            .Select(o => new { o.Id, Total = o.Lines.Sum(l => l.Quantity * l.UnitPrice) })
            .OrderBy(x => x.Id)
            .AsEnumerable()
            .Select(x => (x.Id, x.Total))
            .ToList();

    // HAVING: groups filtered by an aggregate.
    public static List<string> CitiesWithMoreThanOneOrder(ShopContext context) =>
        context.Orders
            .GroupBy(o => o.Customer!.City)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key ?? "(no city)")
            .OrderBy(c => c)
            .ToList();
}
