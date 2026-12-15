// Solutions to the exercises of module entity-framework-core/09-concurrency.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: transfer money between two accounts in one SaveChanges; return both balances.
    public static (decimal from, decimal to) Transfer(BankDatabase db, decimal amount)
    {
        using BankContext context = db.CreateContext();
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        Account linus = context.Accounts.Single(a => a.Owner == "Linus");
        ada.Balance -= amount;
        linus.Balance += amount;
        context.SaveChanges();
        return (db.BalanceOf("Ada"), db.BalanceOf("Linus"));
    }

    // Exercise 2: withdraw with an optimistic retry: on a conflict re-read and try again, at most three times.
    public static (decimal balance, int attempts) WithdrawWithRetry(BankDatabase db, decimal amount, Action? beforeFirstSave = null)
    {
        int attempts = 0;
        while (true)
        {
            attempts++;
            using BankContext context = db.CreateContext();
            Account ada = context.Accounts.Single(a => a.Owner == "Ada");
            ada.Balance -= amount;
            if (attempts == 1)
            {
                beforeFirstSave?.Invoke();
            }

            try
            {
                context.SaveChanges();
                return (db.BalanceOf("Ada"), attempts);
            }
            catch (DbUpdateConcurrencyException) when (attempts < 3)
            {
            }
        }
    }

    // Exercise 3: report whether saving a stale object fails when the token column changed and when only another column changed.
    public static (bool tokenFails, bool noteFails) WhichColumnsConflict(BankDatabase db)
    {
        (bool failedNote, _) = Conflict.NonTokenColumn(db);
        (string exception, _) = Conflict.SecondWriterFails(db);
        return (exception == nameof(DbUpdateConcurrencyException), failedNote);
    }

    // Exercise 4: add an amount atomically without loading the account, return the new balance.
    public static decimal Deposit(BankDatabase db, decimal amount)
    {
        using BankContext context = db.CreateContext();
        context.Accounts.Where(a => a.Owner == "Ada").ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + amount));
        return db.BalanceOf("Ada");
    }
}
