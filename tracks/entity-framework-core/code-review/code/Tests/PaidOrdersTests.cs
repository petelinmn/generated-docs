// Task 01: each problem is shown on the original code and checked on the fixed one.
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Old = Review.PaidOrders;
using New = Review.PaidOrders.Fixed;

public class PaidOrdersTests
{
    private sealed class CommandLog : DbCommandInterceptor
    {
        public List<string> Commands { get; } = [];

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Commands.Add(command.CommandText);
            return result;
        }
    }

    private static (T Db, SqliteConnection Connection, CommandLog Log) Open<T>(Func<DbContextOptions<T>, T> create)
        where T : DbContext
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var log = new CommandLog();
        var options = new DbContextOptionsBuilder<T>().UseSqlite(connection).AddInterceptors(log).Options;
        var db = create(options);
        db.Database.EnsureCreated();
        return (db, connection, log);
    }

    // 3 customers, 12 orders: 4 per customer, half of them paid, totals 100..1200
    private static void Seed(Old.ShopDb db)
    {
        db.Customers.AddRange(Enumerable.Range(1, 3).Select(i => new Old.Customer { Id = i, Name = $"customer {i}" }));
        db.Orders.AddRange(Enumerable.Range(1, 12).Select(i => new Old.Order
        {
            Id = i, CustomerId = i % 3 + 1, TotalCents = i * 100, Paid = i % 2 == 0,
        }));
        db.SaveChanges();
    }

    private static void Seed(New.ShopDb db)
    {
        db.Customers.AddRange(Enumerable.Range(1, 3).Select(i => new New.Customer { Id = i, Name = $"customer {i}" }));
        db.Orders.AddRange(Enumerable.Range(1, 12).Select(i => new New.Order
        {
            Id = i, CustomerId = i % 3 + 1, TotalCents = i * 100, Paid = i % 2 == 0,
        }));
        db.SaveChanges();
    }

    [Fact]
    public void Both_versions_return_the_same_rows()
    {
        var (original, connection1, _) = Open<Old.ShopDb>(o => new(o));
        using var _1 = connection1;
        Seed(original);
        var (fixedDb, connection2, _) = Open<New.ShopDb>(o => new(o));
        using var _2 = connection2;
        Seed(fixedDb);

        var before = Old.Reports.PaidOrdersOver(original, 600).Select(r => (r.OrderId, r.Customer, r.TotalCents));
        var after = New.Reports.PaidOrdersOver(fixedDb, 600).Select(r => (r.OrderId, r.Customer, r.TotalCents));
        Assert.Equal(after, before);
        Assert.Equal([12, 10, 8, 6], after.Select(r => r.OrderId));
    }

    [Fact]
    public void The_whole_table_is_loaded_and_a_query_is_made_per_customer()
    {
        var (original, connection, log) = Open<Old.ShopDb>(o => new(o));
        using var _ = connection;
        Seed(original);
        log.Commands.Clear();
        original.ChangeTracker.Clear();

        Old.Reports.PaidOrdersOver(original, 600);

        // one query for all 12 orders, then one for every customer met
        Assert.Equal(1 + 3, log.Commands.Count);
        Assert.DoesNotContain("TotalCents\" >=", log.Commands[0]);
        Assert.Equal(12 + 3, original.ChangeTracker.Entries().Count());
    }

    [Fact]
    public void The_fixed_report_is_a_single_filtered_query_and_tracks_nothing()
    {
        var (fixedDb, connection, log) = Open<New.ShopDb>(o => new(o));
        using var _ = connection;
        Seed(fixedDb);
        fixedDb.ChangeTracker.Clear();
        log.Commands.Clear();

        New.Reports.PaidOrdersOver(fixedDb, 600);

        var command = Assert.Single(log.Commands);
        Assert.Contains("WHERE", command);
        Assert.Contains("ORDER BY", command);
        Assert.Empty(fixedDb.ChangeTracker.Entries());
    }
}
