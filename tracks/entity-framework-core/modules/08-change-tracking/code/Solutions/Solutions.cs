// Solutions to the exercises of module entity-framework-core/08-change-tracking.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: report how many entities of each state the tracker holds after loading products and editing one.
    public static (int unchanged, int modified) CountStates(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        List<Product> products = context.Products.ToList();
        products[0].Stock += 1;
        context.ChangeTracker.DetectChanges();
        return (context.ChangeTracker.Entries().Count(e => e.State == EntityState.Unchanged),
                context.ChangeTracker.Entries().Count(e => e.State == EntityState.Modified));
    }

    // Exercise 2: read products for a report without tracking and without Include duplicates of the category.
    public static (int products, int distinctCategories, int tracked) ReportRead(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        List<Product> list = context.Products.AsNoTrackingWithIdentityResolution().Include(p => p.Category).ToList();
        return (list.Count, list.Select(p => p.Category).Distinct().Count(), context.ChangeTracker.Entries().Count());
    }

    // Exercise 3: update a product from a DTO, touching only the columns that really differ.
    public static string[] ApplyDto(ShopDatabase db, int id, string name, decimal price)
    {
        using ShopContext context = db.CreateContext();
        Product entity = context.Products.Single(p => p.Id == id);
        var dto = new Product { Id = id, Name = name, Price = price, Stock = entity.Stock, CategoryId = entity.CategoryId };
        context.Entry(entity).CurrentValues.SetValues(dto);
        string[] modified = context.Entry(entity).Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name).Order().ToArray();
        context.SaveChanges();
        return modified;
    }

    // Exercise 4: discard unsaved edits of one entity and report its state and price.
    public static (decimal price, EntityState state) Undo(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 1m;
        context.Entry(robot).Reload();
        return (robot.Price, context.Entry(robot).State);
    }
}
