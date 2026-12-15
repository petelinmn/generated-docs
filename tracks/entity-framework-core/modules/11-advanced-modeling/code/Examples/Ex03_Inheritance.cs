// Example: TPH, TPT and TPC mapping of one hierarchy into different table layouts.
// Module: entity-framework-core/11-advanced-modeling (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public abstract class Payment
{
    public int Id { get; set; }

    public decimal Amount { get; set; }
}

public class CardPayment : Payment
{
    public required string Last4 { get; set; }
}

public class CashPayment : Payment
{
    public decimal Change { get; set; }
}

public abstract class PaymentContextBase(DbContextOptions options) : DbContext(options)
{
    public DbSet<Payment> Payments => Set<Payment>();
}

// Default: Table Per Hierarchy, one table with a discriminator.
public class TphContext(DbContextOptions<TphContext> options) : PaymentContextBase(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CardPayment>();
        modelBuilder.Entity<CashPayment>();
    }
}

// Table Per Type: a table for the base and one per derived type, joined by key.
public class TptContext(DbContextOptions<TptContext> options) : PaymentContextBase(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().UseTptMappingStrategy();
        modelBuilder.Entity<CardPayment>();
        modelBuilder.Entity<CashPayment>();
    }
}

// Table Per Concrete Type: every concrete type has its own full table.
public class TpcContext(DbContextOptions<TpcContext> options) : PaymentContextBase(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().UseTpcMappingStrategy();
        modelBuilder.Entity<CardPayment>();
        modelBuilder.Entity<CashPayment>();
    }
}

public static class InheritanceExamples
{
    static void Seed(PaymentContextBase context)
    {
        context.Payments.AddRange(new CardPayment { Amount = 10m, Last4 = "4242" }, new CashPayment { Amount = 5m, Change = 1m });
        context.SaveChanges();
    }

    public static (string[] tables, string[] columns) Tph()
    {
        using var db = new Mem<TphContext>(o => new TphContext(o));
        return (db.Tables(), db.Columns("Payments"));
    }

    public static string[] Tpt()
    {
        using var db = new Mem<TptContext>(o => new TptContext(o));
        return db.Tables();
    }

    public static string[] Tpc()
    {
        using var db = new Mem<TpcContext>(o => new TpcContext(o));
        return db.Tables();
    }

    // Polymorphic queries work the same in every strategy.
    public static (int all, int cards) PolymorphicQuery()
    {
        using var db = new Mem<TphContext>(o => new TphContext(o));
        using TphContext context = db.Create();
        Seed(context);
        return (context.Payments.Count(), context.Payments.OfType<CardPayment>().Count());
    }

    // In TPH the discriminator column tells the type of every row.
    public static string[] Discriminators()
    {
        using var db = new Mem<TphContext>(o => new TphContext(o));
        using TphContext context = db.Create();
        Seed(context);
        return context.Database.SqlQueryRaw<string>("SELECT Discriminator AS \"Value\" FROM Payments ORDER BY Id").ToArray();
    }

    // Reading one derived type: TPH filters on the discriminator, TPT joins the base table.
    public static (string tph, string tpt) SqlForCards()
    {
        string Sql<T>(Func<DbContextOptions<T>, T> factory) where T : PaymentContextBase
        {
            using var db = new Mem<T>(factory);
            var log = new List<string>();
            using T context = db.Create(log.Add);
            _ = context.Payments.OfType<CardPayment>().ToList();
            return string.Join(' ', log.Single().Split('\n').Skip(1).Select(l => l.Trim()));
        }

        return (Sql<TphContext>(o => new TphContext(o)), Sql<TptContext>(o => new TptContext(o)));
    }
}
