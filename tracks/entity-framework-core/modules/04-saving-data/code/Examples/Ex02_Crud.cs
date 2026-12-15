// Example: create, update and delete through the change tracker, and the SQL that SaveChanges sends.
// Module: entity-framework-core/04-saving-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Crud
{
    // Add marks the entity; SaveChanges sends INSERT and writes the generated key back into the object.
    public static (int idBefore, int rows, bool idAfterIsSet) Create(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var product = new Product { Name = "Kite", Price = 15m, Stock = 3, CategoryId = 2 };
        int before = product.Id;
        context.Products.Add(product);
        int rows = context.SaveChanges();
        return (before, rows, product.Id > 0);
    }

    // Changing a tracked property is enough: SaveChanges updates only the changed column.
    public static (int rows, List<string> sql) Update(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        Product product = context.Products.Single(p => p.Name == "Chess");
        log.Clear();
        product.Price = 35m;
        int rows = context.SaveChanges();
        return (rows, Sql(log));
    }

    // SaveChanges with no changes sends nothing.
    public static (int rows, int commands) NothingToSave(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        _ = context.Products.ToList();
        commands = 0;
        int rows = context.SaveChanges();
        return (rows, commands);
    }

    public static (int rows, int left) Delete(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product product = context.Products.Single(p => p.Name == "Cards");
        context.Products.Remove(product);
        int rows = context.SaveChanges();
        return (rows, context.Products.Count());
    }

    // The rows can be written without loading them: a stub entity with the key is enough for DELETE.
    public static (int rows, int commands) DeleteByStub(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        context.Products.Remove(new Product { Id = 6, Name = "stub" });
        int rows = context.SaveChanges();
        return (rows, commands);
    }

    static List<string> Sql(List<string> log) =>
        log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
}
