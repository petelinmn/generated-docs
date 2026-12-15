// Example: SaveChanges is atomic — either every change is written or none, and the entities stay tracked.
// Module: entity-framework-core/04-saving-data (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex06"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Atomicity
{
    public static (string error, int productsAfter, EntityState badState) FailingSaveRollsBack(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var good = new Product { Name = "Good", Price = 1m, CategoryId = 1 };
        var bad = new Product { Name = "Bad", Price = 1m, CategoryId = 999 };   // no such category: the FK fails
        context.Products.AddRange(good, bad);

        string error;
        try
        {
            context.SaveChanges();
            error = "none";
        }
        catch (DbUpdateException)
        {
            error = nameof(DbUpdateException);
        }

        using ShopContext fresh = db.CreateContext();
        // Both rows are rolled back, and in the first context the entities are still Added.
        return (error, fresh.Products.Count(), context.Entry(good).State);
    }

    // Many inserts: how many commands does SaveChanges send on SQLite?
    public static int CommandsForTenInserts(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        for (int i = 0; i < 10; i++)
        {
            context.Products.Add(new Product { Name = $"Bulk {i}", Price = 1m, CategoryId = 1 });
        }

        context.SaveChanges();
        return commands;
    }
}
