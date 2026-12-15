// Example: the implicit transaction of SaveChanges, AutoTransactionBehavior and isolation levels.
// Module: entity-framework-core/10-transactions (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Behavior
{
    // By default one SaveChanges is atomic: the second failing row rolls back the first.
    public static (string error, int added) DefaultIsAtomic(ShopDatabase db) => Save(db, AutoTransactionBehavior.WhenNeeded);

    // With the automatic transaction off, the rows saved before the failure stay in the database.
    public static (string error, int added) NeverLeavesPartialResult(ShopDatabase db) => Save(db, AutoTransactionBehavior.Never);

    static (string error, int added) Save(ShopDatabase db, AutoTransactionBehavior behavior)
    {
        using ShopContext context = db.CreateContext();
        context.Database.AutoTransactionBehavior = behavior;
        context.Products.Add(new Product { Name = "Good", CategoryId = 1 });
        context.Products.Add(new Product { Name = "Bad", CategoryId = 999 });
        string error;
        try
        {
            context.SaveChanges();
            error = "none";
        }
        catch (DbUpdateException)
        {
            error = nameof(DbUpdateException);
        }

        using ShopContext fresh = db.CreateContext();
        return (error, fresh.Products.Count() - 6);
    }

    // CurrentTransaction is null outside of an explicit transaction.
    public static (bool before, bool inside, bool after) CurrentTransaction(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        bool before = context.Database.CurrentTransaction is not null;
        bool inside;
        using (var tx = context.Database.BeginTransaction())
        {
            inside = context.Database.CurrentTransaction is not null;
            tx.Commit();
        }

        return (before, inside, context.Database.CurrentTransaction is not null);
    }

    // The isolation level is requested per transaction; SQLite honors only part of the list.
    public static string[] IsolationLevels(ShopDatabase db)
    {
        var results = new List<string>();
        foreach (IsolationLevel level in new[] { IsolationLevel.Serializable, IsolationLevel.ReadCommitted, IsolationLevel.ReadUncommitted })
        {
            using ShopContext context = db.CreateContext();
            try
            {
                using var tx = context.Database.BeginTransaction(level);
                results.Add($"{level}:ok");
            }
            catch (Exception e)
            {
                results.Add($"{level}:{e.GetType().Name}");
            }
        }

        return results.ToArray();
    }
}
