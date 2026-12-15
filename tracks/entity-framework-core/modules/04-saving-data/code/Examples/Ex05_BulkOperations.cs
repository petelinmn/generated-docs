// Example: ExecuteUpdate and ExecuteDelete — set-based changes that bypass the change tracker.
// Module: entity-framework-core/04-saving-data (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class BulkOperations
{
    // One UPDATE statement for all matching rows; nothing is loaded.
    public static (int affected, int commands) RaisePrices(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        int affected = context.Products
            .Where(p => p.CategoryId == 2)
            .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price + 1m));
        return (affected, commands);
    }

    public static (int affected, List<string> remaining) DeleteOutOfStock(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int affected = context.Products.Where(p => p.Stock == 0).ExecuteDelete();
        return (affected, context.Products.OrderBy(p => p.Id).Select(p => p.Name).ToList());
    }

    // The tracker is not told: an entity loaded before ExecuteUpdate keeps the old value.
    public static (decimal tracked, decimal inDatabase) TrackerIsNotUpdated(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        context.Products.Where(p => p.Id == robot.Id).ExecuteUpdate(s => s.SetProperty(p => p.Price, 100m));
        decimal tracked = robot.Price;
        context.Entry(robot).Reload();
        return (tracked, robot.Price);
    }

    // Compare with the tracked way: load, change, save — N rows are materialised and updated one by one.
    public static (int rows, int commands) TrackedWay(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        foreach (Product p in context.Products.Where(p => p.CategoryId == 2).ToList())
        {
            p.Price += 1m;
        }

        commands = 0;
        int rows = context.SaveChanges();
        return (rows, commands);
    }
}
