// Example: deleted rows, an application-managed version, and atomic updates without a conflict.
// Module: entity-framework-core/09-concurrency (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Edges
{
    // Someone deleted the row we are updating: the conflict is reported and the database values are null.
    public static (string exception, bool rowGone) UpdateOfDeletedRow(BankDatabase db)
    {
        using BankContext context = db.CreateContext();
        Account linus = context.Accounts.Single(a => a.Owner == "Linus");
        linus.Balance += 5;

        using (BankContext other = db.CreateContext())
        {
            other.Accounts.Remove(other.Accounts.Single(a => a.Owner == "Linus"));
            other.SaveChanges();
        }

        try
        {
            context.SaveChanges();
            return ("none", false);
        }
        catch (DbUpdateConcurrencyException e)
        {
            return (nameof(DbUpdateConcurrencyException), e.Entries.Single().GetDatabaseValues() is null);
        }
    }

    // Deleting with a stale token fails as well: the WHERE does not match any row.
    public static string DeleteWithStaleToken(BankDatabase db)
    {
        using BankContext context = db.CreateContext();
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");

        using (BankContext other = db.CreateContext())
        {
            other.Accounts.Single(a => a.Owner == "Ada").Balance += 1;
            other.SaveChanges();
        }

        context.Accounts.Remove(ada);
        try
        {
            context.SaveChanges();
            return "none";
        }
        catch (DbUpdateConcurrencyException)
        {
            return nameof(DbUpdateConcurrencyException);
        }
    }

    // A version counter maintained by the application: bump it with every write.
    public static (string exception, int version) VersionToken(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Ticket t1 = first.Tickets.Single();
        Ticket t2 = second.Tickets.Single();

        t1.Title = "Bug (triaged)";
        t1.Version++;
        first.SaveChanges();

        t2.Title = "Bug (closed)";
        t2.Version++;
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

        using BankContext fresh = db.CreateContext();
        return (name, fresh.Tickets.Single().Version);
    }

    // ExecuteUpdate computes the new value in SQL, so two writers never lose each other's change.
    public static decimal AtomicIncrement(BankDatabase db)
    {
        for (int i = 0; i < 2; i++)
        {
            using BankContext context = db.CreateContext();
            context.Accounts.Where(a => a.Owner == "Ada").ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + 10));
        }

        return db.BalanceOf("Ada");
    }
}
