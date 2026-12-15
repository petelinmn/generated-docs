// Example: CQRS-style split - writes through the aggregate, reads through projections and Dapper on the same connection.
// Module: entity-framework-core/17-patterns-and-architecture (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Examples;

public sealed record CartSummary(int Id, string Customer, int Items);

// SQLite returns integers as 64-bit numbers, and Dapper matches the constructor by exact type.
public sealed record CartRow(long Id, string Customer, long Items);

public static class CqrsExamples
{
    static Mem<CartContext> Seeded()
    {
        var db = AggregateExamples.Db();
        using CartContext context = db.Create();
        var ada = new Cart("Ada");
        ada.AddItem("book", 2, 45m);
        ada.AddItem("pen", 1, 2m);
        var linus = new Cart("Linus");
        linus.AddItem("chess", 1, 30m);
        context.Carts.AddRange(ada, linus);
        context.SaveChanges();
        return db;
    }

    // The read side does not need the aggregate: a projection reads only what the screen shows, nothing is tracked.
    public static (CartSummary[] rows, int tracked, string sql) Projection()
    {
        using var db = Seeded();
        using CartContext context = db.Create();
        IQueryable<CartSummary> query = context.Carts.AsNoTracking().OrderBy(c => c.Id)
            .Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count));
        CartSummary[] rows = query.ToArray();
        return (rows, context.ChangeTracker.Entries().Count(), query.ToQueryString());
    }

    // Dapper on the connection EF already owns: hand-written SQL for the read side, one connection.
    public static CartRow[] DapperRead()
    {
        using var db = Seeded();
        using CartContext context = db.Create();
        var connection = context.Database.GetDbConnection();
        return connection.Query<CartRow>(
            "SELECT c.Id, c.Customer, COUNT(l.Id) AS Items FROM Carts c LEFT JOIN CartLines l ON l.CartId = c.Id GROUP BY c.Id, c.Customer ORDER BY c.Id")
            .ToArray();
    }

    // Dapper can join EF's transaction, so a raw write and an EF write commit or roll back together.
    public static (int carts, int rawRows) SharedTransaction(bool commit)
    {
        using var db = Seeded();
        using CartContext context = db.Create();
        using var tx = context.Database.BeginTransaction();
        var connection = context.Database.GetDbConnection();
        connection.Execute("DELETE FROM CartLines WHERE CartId = 2", transaction: tx.GetDbTransaction());
        context.Carts.Add(new Cart("Grace"));
        context.SaveChanges();
        if (commit)
        {
            tx.Commit();
        }
        else
        {
            tx.Rollback();
        }

        using CartContext check = db.Create();
        return (check.Carts.Count(), check.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS \"Value\" FROM CartLines WHERE CartId = 2").Single());
    }
}
