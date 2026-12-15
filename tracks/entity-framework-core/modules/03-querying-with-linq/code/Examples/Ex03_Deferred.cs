// Example: deferred execution — a query is only a description until it is enumerated.
// Module: entity-framework-core/03-querying-with-linq (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Deferred
{
    // Counts the SQL commands sent while a block runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> work)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        work(context);
        return count;
    }

    // Building the query sends nothing; enumerating it twice sends two commands.
    public static (int build, int onceEnumerated, int twiceEnumerated) Counts(ShopDatabase db)
    {
        int build = CountCommands(db, c => { IQueryable<Product> q = c.Products.Where(p => p.Price > 10); });
        int once = CountCommands(db, c => { _ = c.Products.Where(p => p.Price > 10).ToList(); });
        int twice = CountCommands(db, c =>
        {
            IQueryable<Product> q = c.Products.Where(p => p.Price > 10);
            _ = q.ToList();
            _ = q.Count();
        });
        return (build, once, twice);
    }

    // The query captures the variable, not its value: changing it before enumeration changes the result.
    public static (int first, int second) ClosureCapturesVariable(ShopContext context)
    {
        decimal limit = 10m;
        IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
        int first = query.Count();
        limit = 40m;
        int second = query.Count();
        return (first, second);
    }

    // Filtering in memory after ToList() loads every row first.
    public static (int rowsLoaded, int result) FilterAfterToList(ShopContext context)
    {
        List<Product> all = context.Products.ToList();
        int result = all.Count(p => p.Price > 20);
        return (all.Count, result);
    }
}
