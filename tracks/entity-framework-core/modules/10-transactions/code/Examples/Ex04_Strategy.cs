// Example: an execution strategy that retries transient failures; the whole unit is repeated.
// Module: entity-framework-core/10-transactions (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Examples;

// Retries on TimeoutException up to 3 times with no delay (deterministic for tests).
public class RetryOnTimeout(ExecutionStrategyDependencies dependencies)
    : ExecutionStrategy(dependencies, maxRetryCount: 3, maxRetryDelay: TimeSpan.Zero)
{
    protected override bool ShouldRetryOn(Exception exception) => exception is TimeoutException;
}

public static class StrategyExamples
{
    static ShopContext CreateWithStrategy(ShopDatabase db)
    {
        // The strategy is part of the provider options, so we build the options here from the shared connection.
        var builder = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(db.Connection, o => o.ExecutionStrategy(d => new RetryOnTimeout(d)));
        return new ShopContext(builder.Options);
    }

    // The default SQLite strategy never retries.
    public static string DefaultStrategy(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.CreateExecutionStrategy().GetType().Name;
    }

    // The unit of work is repeated from the start: the transaction and the data changes are rebuilt each time.
    public static (int attempts, int products) RetriesTheWholeUnit(ShopDatabase db)
    {
        using ShopContext context = CreateWithStrategy(db);
        int attempts = 0;
        var strategy = context.Database.CreateExecutionStrategy();
        strategy.Execute(() =>
        {
            attempts++;
            context.ChangeTracker.Clear();   // forget what the failed attempt tracked
            using var tx = context.Database.BeginTransaction();
            context.Products.Add(new Product { Name = "Retried", CategoryId = 1 });
            context.SaveChanges();
            if (attempts < 3)
            {
                throw new TimeoutException("transient");
            }

            tx.Commit();
        });

        using ShopContext fresh = db.CreateContext();
        return (attempts, fresh.Products.Count(p => p.Name == "Retried"));
    }

    // Gotcha: without clearing the tracker the second attempt hits an identity conflict (the key is reused after rollback).
    public static (string outer, string inner) StaleTrackerBreaksRetry(ShopDatabase db)
    {
        using ShopContext context = CreateWithStrategy(db);
        int attempts = 0;
        try
        {
            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                attempts++;
                using var tx = context.Database.BeginTransaction();
                context.Products.Add(new Product { Name = "Retried", CategoryId = 1 });
                context.SaveChanges();
                if (attempts < 3)
                {
                    throw new TimeoutException("transient");
                }

                tx.Commit();
            });
            return ("none", "none");
        }
        catch (Exception e)
        {
            return (e.GetType().Name, e.InnerException?.GetType().Name ?? "none");
        }
    }

    // Exceptions the strategy does not consider transient are not retried.
    public static (int attempts, string error) NonTransientIsNotRetried(ShopDatabase db)
    {
        using ShopContext context = CreateWithStrategy(db);
        int attempts = 0;
        string error = "none";
        try
        {
            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                attempts++;
                throw new InvalidOperationException("permanent");
            });
        }
        catch (InvalidOperationException)
        {
            error = nameof(InvalidOperationException);
        }

        return (attempts, error);
    }

    // After the retry limit the failure surfaces as RetryLimitExceededException.
    public static (int attempts, string error) LimitExceeded(ShopDatabase db)
    {
        using ShopContext context = CreateWithStrategy(db);
        int attempts = 0;
        string error = "none";
        try
        {
            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                attempts++;
                throw new TimeoutException();
            });
        }
        catch (RetryLimitExceededException)
        {
            error = nameof(RetryLimitExceededException);
        }

        return (attempts, error);
    }
}
