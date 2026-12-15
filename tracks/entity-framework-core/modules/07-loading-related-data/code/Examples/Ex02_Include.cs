// Example: Include, ThenInclude and how many commands each form sends.
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class IncludeExamples
{
    // Counts the commands sent while the action runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> action)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        action(context);
        return count;
    }

    // One Include: one command with a join.
    public static (int orders, int commands) IncludeOrders(ShopDatabase db)
    {
        int orders = 0;
        int commands = CountCommands(db, c => orders = c.Customers.Include(x => x.Orders).Single(x => x.Name == "Ada").Orders.Count);
        return (orders, commands);
    }

    // ThenInclude goes one level deeper; still one command.
    public static (int lines, int commands) ThenIncludeLines(ShopDatabase db)
    {
        int lines = 0;
        int commands = CountCommands(db, c => lines = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .Single(x => x.Name == "Ada").Orders.Sum(o => o.Lines.Count));
        return (lines, commands);
    }

    // A required reference is joined with INNER JOIN, so the products come with their category.
    public static string[] ProductsWithCategory(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.Include(p => p.Category).OrderBy(p => p.Id).Select(p => p.Category!.Name).Distinct().ToArray();
    }

    // Include after a projection is ignored: the shape is already decided by Select.
    public static bool IncludeIgnoredAfterSelect(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var names = context.Customers.Include(c => c.Orders).Select(c => c.Name).ToList();
        return names.Count == 3;
    }

    // Fix-up joins what was loaded by separate queries on the same context.
    public static int FixupAcrossQueries(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        _ = context.Orders.Where(o => o.CustomerId == ada.Id).ToList();
        return ada.Orders.Count;
    }
}
