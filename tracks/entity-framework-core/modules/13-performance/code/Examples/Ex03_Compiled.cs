// Example: the query cache, constants versus parameters, and compiled queries.
// Module: entity-framework-core/13-performance (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class QueryCache
{
    // Counts how many times EF Core had to compile a LINQ query (not served from the cache).
    static int Compilations(ShopDatabase db, Action<ShopContext> action, bool freshCache = true)
    {
        int compiled = 0;
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(db.Connection)
            .LogTo(_ => compiled++, [CoreEventId.QueryCompilationStarting])
            .EnableServiceProviderCaching(!freshCache) // a fresh service provider means an empty query cache
            .ConfigureWarnings(w => w.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning))
            .Options;
        using var context = new ShopContext(options);
        action(context);
        return compiled;
    }

    // A variable becomes a parameter: the same query shape is compiled once for any value.
    public static int ParameterizedCompilesOnce(ShopDatabase db) => Compilations(db, c =>
    {
        foreach (int n in new[] { 1, 5, 10 })
        {
            _ = c.Products.Where(p => p.Stock > n).ToList();
        }
    });

    // Literal constants of different values are different queries: each is compiled separately.
    public static int ConstantsCompileEachTime(ShopDatabase db) => Compilations(db, c =>
    {
        _ = c.Products.Where(p => p.Stock > 1).ToList();
        _ = c.Products.Where(p => p.Stock > 5).ToList();
        _ = c.Products.Where(p => p.Stock > 10).ToList();
    });

    // A second context of the same type reuses the cache (it lives in the service provider, not in the context).
    public static (int first, int second) CacheIsSharedAcrossContexts(ShopDatabase db)
    {
        // A query shape used only here, so other tests cannot warm the cache.
        int first = Compilations(db, c => _ = c.Products.OrderByDescending(p => p.Price).Take(4).ToList(), freshCache: false);
        int second = Compilations(db, c => _ = c.Products.OrderByDescending(p => p.Price).Take(4).ToList(), freshCache: false);
        return (first, second);
    }

    static readonly Func<ShopContext, int, Product?> ById =
        EF.CompileQuery((ShopContext c, int id) => c.Products.SingleOrDefault(p => p.Id == id));

    static readonly Func<ShopContext, decimal, IEnumerable<string>> NamesAbove =
        EF.CompileQuery((ShopContext c, decimal price) => c.Products.Where(p => p.Price > price).OrderBy(p => p.Name).Select(p => p.Name));

    // A compiled query is a delegate: no cache lookup, same result.
    public static (string? name, string[] names) Compiled(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return (ById(context, 3)?.Name, NamesAbove(context, 40m).ToArray());
    }

    // Skip the compiled query for a missing key: null, as with SingleOrDefault.
    public static Product? CompiledMissing(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return ById(context, 999);
    }
}
