// Solutions to the exercises of module entity-framework-core/10-transactions.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: sell a product: decrease the stock and add an order line in one transaction; roll back when stock is short.
    public static (bool sold, int stock) Sell(ShopDatabase db, string product, int quantity)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        Product p = context.Products.Single(x => x.Name == product);
        if (p.Stock < quantity)
        {
            transaction.Rollback();
            return (false, p.Stock);
        }

        p.Stock -= quantity;
        context.SaveChanges();
        transaction.Commit();
        return (true, p.Stock);
    }

    // Exercise 2: add two products where the second may be invalid; keep the first with a savepoint.
    public static string[] KeepFirstOnly(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "First", CategoryId = 1 });
        context.SaveChanges();
        transaction.CreateSavepoint("first");
        context.Products.Add(new Product { Name = "Second", CategoryId = 999 });
        try
        {
            context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            transaction.RollbackToSavepoint("first");
        }

        transaction.Commit();
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Where(p => p.Name == "First" || p.Name == "Second").Select(p => p.Name).ToArray();
    }

    // Exercise 3: run a unit of work through the retrying strategy and report the attempts.
    public static int RetryUnit(ShopDatabase db) => StrategyExamples.RetriesTheWholeUnit(db).attempts;

    // Exercise 4: show that a failing SaveChanges leaves nothing behind by default.
    public static int LeftBehindByDefault(ShopDatabase db) => Behavior.DefaultIsAtomic(db).added;
}
