// Example: explicit loading with Entry().Collection()/Reference().
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class ExplicitLoading
{
    public static (bool before, bool after, int count) LoadCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        var entry = context.Entry(ada).Collection(c => c.Orders);
        bool before = entry.IsLoaded;
        entry.Load();
        return (before, entry.IsLoaded, ada.Orders.Count);
    }

    public static string? LoadReference(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        context.Entry(robot).Reference(p => p.Category).Load();
        return robot.Category?.Name;
    }

    // Query() gives an IQueryable to count or filter without loading everything.
    public static (int shipped, int loaded) QueryTheCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        int shipped = context.Entry(ada).Collection(c => c.Orders).Query().Count(o => o.Status == OrderStatus.Shipped);
        return (shipped, ada.Orders.Count);
    }
}
