// Example: what can and cannot be translated to SQL, and how to compose queries.
// Module: entity-framework-core/03-querying-with-linq (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Translation
{
    // A method that exists only in C#: EF Core cannot translate it to SQL.
    static bool IsRound(decimal price) => price % 10 == 0;

    public static string UntranslatableMethod(ShopContext context)
    {
        try
        {
            return string.Join(",", context.Products.Where(p => IsRound(p.Price)).Select(p => p.Name).ToList());
        }
        catch (InvalidOperationException e)
        {
            // The message is "The LINQ expression '...' could not be translated. Either rewrite the query ...".
            return e.Message.Contains("could not be translated") ? "could not be translated" : e.Message;
        }
    }

    // The fix: do what the database can first, then switch to LINQ to Objects with AsEnumerable().
    public static List<string> TranslatedThenInMemory(ShopContext context) =>
        context.Products
            .Where(p => p.Stock > 0)
            .AsEnumerable()
            .Where(p => IsRound(p.Price))
            .Select(p => p.Name)
            .OrderBy(n => n)
            .ToList();

    // Contains on a local list becomes IN (...).
    public static string ContainsSql(ShopContext context)
    {
        int[] ids = [1, 3, 5];
        return context.Products.Where(p => ids.Contains(p.Id)).Select(p => p.Id).ToQueryString();
    }

    // EF.Functions.Like keeps pattern matching in the database.
    public static List<string> Like(ShopContext context) =>
        context.Products.Where(p => EF.Functions.Like(p.Name, "C%")).OrderBy(p => p.Name).Select(p => p.Name).ToList();

    // Optional filters: build the query step by step, each step is still one SQL statement.
    public static IQueryable<Product> Search(ShopContext context, string? namePart, decimal? maxPrice, int? categoryId)
    {
        IQueryable<Product> query = context.Products;
        if (!string.IsNullOrEmpty(namePart))
        {
            query = query.Where(p => p.Name.Contains(namePart));
        }

        if (maxPrice is not null)
        {
            query = query.Where(p => p.Price <= maxPrice);
        }

        if (categoryId is not null)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        return query.OrderBy(p => p.Id);
    }

    // Skip/Take needs a stable ORDER BY, otherwise pages can overlap or skip rows.
    public static List<string> Page(ShopContext context, int page, int size) =>
        context.Products.OrderBy(p => p.Price).ThenBy(p => p.Id).Skip((page - 1) * size).Take(size).Select(p => p.Name).ToList();
}
