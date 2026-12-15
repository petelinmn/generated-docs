// Example: explicit transactions, savepoints and sharing a transaction.
// Module: entity-framework-core/10-transactions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Examples;

public static class Explicit
{
    static int ProductCount(ShopDatabase db)
    {
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Count();
    }

    // Two SaveChanges calls in one transaction: Rollback undoes both.
    public static (int duringTransaction, int afterRollback) RollbackUndoesBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        int during = context.Products.Count();
        transaction.Rollback();
        return (during, ProductCount(db));
    }

    public static int CommitKeepsBoth(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "A", CategoryId = 1 });
        context.SaveChanges();
        context.Products.Add(new Product { Name = "B", CategoryId = 1 });
        context.SaveChanges();
        transaction.Commit();
        return ProductCount(db);
    }

    // Disposing without Commit rolls back.
    public static int DisposeWithoutCommit(ShopDatabase db)
    {
        using (ShopContext context = db.CreateContext())
        {
            using var transaction = context.Database.BeginTransaction();
            context.Products.Add(new Product { Name = "A", CategoryId = 1 });
            context.SaveChanges();
        }

        return ProductCount(db);
    }

    // A savepoint undoes only the part after it.
    public static string[] Savepoint(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Add(new Product { Name = "Keep", CategoryId = 1 });
        context.SaveChanges();
        transaction.CreateSavepoint("after-keep");
        context.Products.Add(new Product { Name = "Drop", CategoryId = 1 });
        context.SaveChanges();
        transaction.RollbackToSavepoint("after-keep");
        transaction.Commit();
        using ShopContext fresh = db.CreateContext();
        return fresh.Products.Where(p => p.Name == "Keep" || p.Name == "Drop").Select(p => p.Name).ToArray();
    }

    // ExecuteUpdate and SaveChanges can share one atomic unit.
    public static (decimal price, int stock) BulkAndTrackedTogether(ShopDatabase db, bool commit)
    {
        using ShopContext context = db.CreateContext();
        using var transaction = context.Database.BeginTransaction();
        context.Products.Where(p => p.Name == "Robot").ExecuteUpdate(s => s.SetProperty(p => p.Price, 1m));
        Product chess = context.Products.Single(p => p.Name == "Chess");
        chess.Stock = 0;
        context.SaveChanges();
        if (commit)
        {
            transaction.Commit();
        }
        else
        {
            transaction.Rollback();
        }

        using ShopContext fresh = db.CreateContext();
        return (fresh.Products.Single(p => p.Name == "Robot").Price, fresh.Products.Single(p => p.Name == "Chess").Stock);
    }

    // Two contexts on one connection take part in the same transaction through UseTransaction.
    public static (int seenByOther, int afterRollback) SharedTransaction(ShopDatabase db)
    {
        using ShopContext first = db.CreateContext();
        using var transaction = first.Database.BeginTransaction();
        first.Products.Add(new Product { Name = "Shared", CategoryId = 1 });
        first.SaveChanges();

        using ShopContext second = db.CreateContext();
        second.Database.UseTransaction(transaction.GetDbTransaction());
        int seen = second.Products.Count(p => p.Name == "Shared");
        transaction.Rollback();
        return (seen, ProductCount(db) - 6);
    }
}
