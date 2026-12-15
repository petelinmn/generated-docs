// Example: entity states (Added, Unchanged, Modified, Deleted, Detached) and how operations move between them.
// Module: entity-framework-core/04-saving-data (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class States
{
    public static List<EntityState> Lifecycle(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var states = new List<EntityState>();

        var product = new Product { Name = "Drone", Price = 99m, CategoryId = 1 };
        states.Add(context.Entry(product).State);        // Detached: the context knows nothing about it

        context.Products.Add(product);
        states.Add(context.Entry(product).State);        // Added

        context.SaveChanges();
        states.Add(context.Entry(product).State);        // Unchanged: now it matches the database

        // With automatic detection off, the state stays Unchanged until DetectChanges runs.
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        product.Price = 89m;
        states.Add(context.Entry(product).State);        // still Unchanged
        context.ChangeTracker.DetectChanges();
        states.Add(context.Entry(product).State);        // Modified
        context.ChangeTracker.AutoDetectChangesEnabled = true;

        context.Products.Remove(product);
        states.Add(context.Entry(product).State);        // Deleted

        context.SaveChanges();
        states.Add(context.Entry(product).State);        // Detached again after the row is gone
        return states;
    }

    // By default reading Entry(...).State runs DetectChanges itself, so the change is already visible.
    public static EntityState EntryDetectsChangesByItself(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Robot");
        product.Price = 27m;
        return context.Entry(product).State;
    }

    // Original and current values of a modified property.
    public static (decimal original, decimal current) OriginalValues(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Robot");
        product.Price = 27m;
        var entry = context.Entry(product);
        return (entry.Property(p => p.Price).OriginalValue, entry.Property(p => p.Price).CurrentValue);
    }

    // The same operations on a tracked graph: Add on a parent adds every new child with it.
    public static (int rows, int lines) AddGraph(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var order = new Order
        {
            CustomerId = 3,
            PlacedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            Lines = [new OrderLine { ProductId = 1, Quantity = 2, UnitPrice = 45m }, new OrderLine { ProductId = 4, Quantity = 1, UnitPrice = 12m }],
        };
        context.Orders.Add(order);
        int rows = context.SaveChanges();
        return (rows, order.Lines.Count(l => l.OrderId == order.Id));
    }
}
