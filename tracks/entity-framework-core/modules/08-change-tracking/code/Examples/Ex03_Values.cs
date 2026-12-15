// Example: original and current values, GetDatabaseValues, SetValues and the property-level API.
// Module: entity-framework-core/08-change-tracking (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Values
{
    public static (decimal original, decimal current, bool modified) PropertyEntry(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 27m;
        var price = context.Entry(robot).Property(p => p.Price);
        context.ChangeTracker.DetectChanges();
        return (price.OriginalValue, price.CurrentValue, price.IsModified);
    }

    // Names of the properties DetectChanges marked as modified.
    public static string[] ModifiedProperties(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 27m;
        robot.Stock = 1;
        context.ChangeTracker.DetectChanges();
        return context.Entry(robot).Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name).Order().ToArray();
    }

    // SetValues copies a DTO onto the tracked entity; only really changed columns end up in the UPDATE.
    public static (int changedColumns, string sql) SetValuesFromDto(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        Product robot = context.Products.Single(p => p.Name == "Robot");
        var dto = new Product { Id = robot.Id, Name = "Robot", Price = 30m, Stock = robot.Stock, CategoryId = robot.CategoryId };
        context.Entry(robot).CurrentValues.SetValues(dto);
        int changed = context.Entry(robot).Properties.Count(p => p.IsModified);
        context.SaveChanges();
        string sql = log.Last().Split('\n').Skip(1).Aggregate("", (a, l) => a + " " + l.Trim()).Trim();
        return (changed, sql);
    }

    // GetDatabaseValues reads the row as it is now, without touching the tracked object.
    public static (decimal tracked, decimal inDatabase) DatabaseValues(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        using (ShopContext other = db.CreateContext())
        {
            other.Products.Single(p => p.Name == "Robot").Price = 100m;
            other.SaveChanges();
        }

        decimal fromDb = (decimal)context.Entry(robot).GetDatabaseValues()!["Price"]!;
        return (robot.Price, fromDb);
    }

    // Reload discards the in-memory changes and takes the row from the database.
    public static (decimal before, decimal after, EntityState state) ReloadDiscardsChanges(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        decimal before = robot.Price;
        context.Entry(robot).Reload();
        return (before, robot.Price, context.Entry(robot).State);
    }
}
