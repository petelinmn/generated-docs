// Example: the tracker, identity resolution and what lives in ChangeTracker.Entries().
// Module: entity-framework-core/08-change-tracking (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Identity
{
    // Every entity returned by a tracking query is registered in the tracker.
    public static (int tracked, int noTracking) EntriesAfterQuery(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // Identity resolution: the same row is always the same object within one context.
    public static (bool sameInstance, bool otherContext) SameRowTwice(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        Product first = a.Products.Single(p => p.Name == "Robot");
        Product second = a.Products.Single(p => p.Name == "Robot");
        using ShopContext b = db.CreateContext();
        Product third = b.Products.Single(p => p.Name == "Robot");
        return (ReferenceEquals(first, second), ReferenceEquals(first, third));
    }

    // A tracking query does not overwrite values you already changed in memory.
    public static (decimal price, decimal original) QueryDoesNotOverwrite(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        Product again = context.Products.Single(p => p.Name == "Robot");
        return (again.Price, context.Entry(again).Property(p => p.Price).OriginalValue);
    }

    // Find looks in the tracker first: the second call sends no command.
    public static int FindCommands(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        _ = context.Products.Find(1);
        _ = context.Products.Find(1);
        return commands;
    }

    public static Dictionary<EntityState, int> StatesAfterEdits(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        List<Product> products = context.Products.OrderBy(p => p.Id).ToList();
        products[0].Price += 1;
        context.Products.Remove(products[1]);
        context.Products.Add(new Product { Name = "New", CategoryId = 1 });
        context.ChangeTracker.DetectChanges();
        return context.ChangeTracker.Entries().GroupBy(e => e.State).ToDictionary(g => g.Key, g => g.Count());
    }
}
