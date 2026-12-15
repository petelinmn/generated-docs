// Example: the basic query operators and projections, with the SQL they produce.
// Module: entity-framework-core/03-querying-with-linq (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record ProductCard(string Name, decimal Price, string Category);

public static class Queries
{
    // Filtering and ordering happen in the database; only the names come back.
    public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToList();

    public static string CheapInStockSql(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToQueryString();

    // A projection to a DTO: EF Core joins Categories itself and selects only the needed columns.
    public static List<ProductCard> Cards(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToList();

    public static string CardsSql(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToQueryString();

    // First / Single / Any / Count — the terminal operators that run the query.
    public static (string first, string single, bool any, int count) Terminals(ShopContext context) =>
    (
        context.Products.OrderBy(p => p.Price).First().Name,
        context.Products.Single(p => p.Name == "Chess").Name,
        context.Products.Any(p => p.Stock == 0),
        context.Products.Count(p => p.Price > 20)
    );

    // SingleOrDefault returns null for no row and throws for more than one.
    public static (string? none, string exception) SingleOrDefaultBehaviour(ShopContext context)
    {
        string? none = context.Products.SingleOrDefault(p => p.Name == "Nope")?.Name;
        try
        {
            _ = context.Products.SingleOrDefault(p => p.Price > 0);
            return (none, "no exception");
        }
        catch (InvalidOperationException)
        {
            return (none, nameof(InvalidOperationException));
        }
    }
}
