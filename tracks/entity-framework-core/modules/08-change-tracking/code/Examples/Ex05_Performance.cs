// Example: DetectChanges costs, HasChanges, Clear and a long-lived context.
// Module: entity-framework-core/08-change-tracking (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class TrackerCosts
{
    public static (bool before, bool after) HasChanges(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        bool before = context.ChangeTracker.HasChanges();
        robot.Price += 1;
        return (before, context.ChangeTracker.HasChanges());
    }

    // With auto-detect off the change is invisible until DetectChanges is called.
    public static (EntityState withoutDetect, EntityState withDetect) ManualDetect(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price += 1;
        EntityState without = context.Entry(robot).State;
        context.ChangeTracker.DetectChanges();
        return (without, context.Entry(robot).State);
    }

    // Clear forgets everything: the tracked entity is no longer saved and the next query returns a new object.
    public static (int entriesAfterClear, bool newInstance) ClearForgets(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product first = context.Products.Single(p => p.Name == "Robot");
        context.ChangeTracker.Clear();
        int afterClear = context.ChangeTracker.Entries().Count();
        Product second = context.Products.Single(p => p.Name == "Robot");
        return (afterClear, !ReferenceEquals(first, second));
    }

    // A long-lived context keeps growing: every loaded entity stays in the tracker.
    public static int EntriesAfterManyQueries(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        for (int i = 0; i < 3; i++)
        {
            _ = context.Products.ToList();
            _ = context.Customers.ToList();
        }

        return context.ChangeTracker.Entries().Count();
    }
}
