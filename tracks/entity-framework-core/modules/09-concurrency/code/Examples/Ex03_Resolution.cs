// Example: three ways to resolve a concurrency conflict.
// Module: entity-framework-core/09-concurrency (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Resolution
{
    // Simulates a competitor that changes the balance between our read and our write.
    static void Competitor(BankDatabase db, decimal delta)
    {
        using BankContext other = db.CreateContext();
        other.Accounts.Single(a => a.Owner == "Ada").Balance += delta;
        other.SaveChanges();
    }

    // Database wins: drop our change and take the current row.
    public static decimal DatabaseWins(BankDatabase db)
    {
        using BankContext context = db.CreateContext();
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance += 20;
        Competitor(db, 10);
        try
        {
            context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException e)
        {
            e.Entries.Single().Reload();
        }

        return ada.Balance;
    }

    // Client wins: keep our value but accept the database values as the new originals, then save again.
    public static decimal ClientWins(BankDatabase db)
    {
        using BankContext context = db.CreateContext();
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance = 500m;
        Competitor(db, 10);
        try
        {
            context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException e)
        {
            var entry = e.Entries.Single();
            entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
            context.SaveChanges();
        }

        return db.BalanceOf("Ada");
    }

    // Merge: re-apply our delta on top of the current database value, with a bounded number of retries.
    public static (decimal balance, int attempts) MergeWithRetry(BankDatabase db, decimal delta)
    {
        using BankContext context = db.CreateContext();
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance += delta;
        Competitor(db, 10);

        int attempts = 0;
        while (true)
        {
            attempts++;
            try
            {
                context.SaveChanges();
                break;
            }
            catch (DbUpdateConcurrencyException e) when (attempts < 3)
            {
                var entry = e.Entries.Single();
                decimal original = (decimal)entry.OriginalValues["Balance"]!;
                decimal current = (decimal)entry.GetDatabaseValues()!["Balance"]!;
                decimal mine = (decimal)entry.CurrentValues["Balance"]!;
                entry.OriginalValues.SetValues(entry.GetDatabaseValues()!);
                entry.CurrentValues["Balance"] = current + (mine - original);
            }
        }

        return (db.BalanceOf("Ada"), attempts);
    }
}
