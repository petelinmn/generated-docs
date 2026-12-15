// Example: AsNoTracking, identity resolution without tracking, and tracker events.
// Module: entity-framework-core/08-change-tracking (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class NoTracking
{
    // With Include and no tracking, the same customer is materialized once per order.
    public static (int distinctPlain, int distinctResolved) CustomerInstances(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        int plain = a.Orders.AsNoTracking().Include(o => o.Customer).ToList().Select(o => o.Customer).Distinct().Count();
        using ShopContext b = db.CreateContext();
        int resolved = b.Orders.AsNoTrackingWithIdentityResolution().Include(o => o.Customer).ToList().Select(o => o.Customer).Distinct().Count();
        return (plain, resolved);
    }

    // Changing an untracked entity does nothing: SaveChanges sees no changes.
    public static (int saved, decimal inDatabase) ChangingUntrackedIsIgnored(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.AsNoTracking().Single(p => p.Name == "Robot");
        robot.Price = 99m;
        int saved = context.SaveChanges();
        using ShopContext fresh = db.CreateContext();
        return (saved, fresh.Products.Single(p => p.Name == "Robot").Price);
    }

    // The context-wide default can be switched: queries then do not track unless asked with AsTracking.
    public static (int plain, int asTracking) DefaultBehavior(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _ = context.Products.ToList();
        int plain = context.ChangeTracker.Entries().Count();
        _ = context.Products.AsTracking().ToList();
        return (plain, context.ChangeTracker.Entries().Count());
    }

    // Events: Tracked fires for every loaded entity; StateChanged only for later transitions (not for loading).
    public static (int tracked, string[] transitions) Events(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int tracked = 0;
        var transitions = new List<string>();
        context.ChangeTracker.Tracked += (_, e) => tracked++;
        context.ChangeTracker.StateChanged += (_, e) => transitions.Add($"{e.OldState}->{e.NewState}");
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 1m;
        context.SaveChanges();
        return (tracked, transitions.ToArray());
    }
}
