// Example: a lost update that EF Core detects with a concurrency token.
// Module: entity-framework-core/09-concurrency (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conflict
{
    // Two users load the same account; the second save fails because the balance changed under it.
    public static (string exception, decimal balance) SecondWriterFails(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Balance += 20;
        string name;
        try
        {
            second.SaveChanges();
            name = "none";
        }
        catch (DbUpdateConcurrencyException)
        {
            name = nameof(DbUpdateConcurrencyException);
        }

        return (name, db.BalanceOf("Ada"));
    }

    // The token joins the WHERE clause: this is how the conflict is noticed.
    public static string UpdateSql(BankDatabase db)
    {
        var log = new List<string>();
        using BankContext context = db.CreateContext(log.Add);
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance += 1;
        log.Clear();
        context.SaveChanges();
        return string.Join(' ', log.Single().Split('\n').Skip(1).Select(l => l.Trim()));
    }

    // The token is checked for every UPDATE of the row: changing only another column conflicts as well.
    public static (bool failed, string? note) NonTokenColumn(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Note = "vip";
        bool failed = false;
        try
        {
            second.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            failed = true;
        }

        using BankContext fresh = db.CreateContext();
        return (failed, fresh.Accounts.Single(a => a.Owner == "Ada").Note);
    }
}
