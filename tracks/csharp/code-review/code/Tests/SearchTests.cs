// Task 09: each problem is shown on the original code and checked on the fixed one.
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Old = Shop.Search;
using New = Shop.Search.Fixed;

public sealed class SearchTests : IDisposable
{
    private sealed class QueryCounter : DbCommandInterceptor
    {
        public int Count;

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
            CancellationToken ct = default)
        {
            Count++;
            return ValueTask.FromResult(result);
        }
    }

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly QueryCounter _queries = new();

    public SearchTests()
    {
        _connection.Open();

        using var db = NewContext();
        db.Database.EnsureCreated();

        var mine = new New.Customer { Id = 1, TenantId = 1, Name = "Mine" };
        var other = new New.Customer { Id = 2, TenantId = 2, Name = "Other" };

        // Orders of the other tenant come first in the table.
        for (var i = 1; i <= 3; i++)
        {
            db.Orders.Add(new New.Order { Id = i, Customer = other, Number = $"B-{i}" });
        }

        for (var i = 4; i <= 6; i++)
        {
            db.Orders.Add(new New.Order { Id = i, Customer = mine, Number = $"A-{i}" });
        }

        db.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();

    private New.ShopContext NewContext() =>
        new(new DbContextOptionsBuilder<New.ShopContext>()
            .UseSqlite(_connection).AddInterceptors(_queries).Options);

    private Old.ShopContext OldContext() =>
        new(new DbContextOptionsBuilder<Old.ShopContext>()
            .UseSqlite(_connection).AddInterceptors(_queries).Options);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Text_that_changes_the_query()
    {
        const string attack = "' OR 1=1 --";
        await using var old = OldContext();
        await using var fix = NewContext();

        Assert.Equal(3, (await new Old.OrderSearch(old).FindAsync(1, attack, 0, 100, Ct)).Count);
        Assert.Empty(await new New.OrderSearch(fix).FindAsync(1, attack, 1, 100, Ct));
    }

    [Fact]
    public async Task First_page()
    {
        await using var old = OldContext();
        await using var fix = NewContext();

        // Page 1 skips the first pageSize rows.
        Assert.Empty(await new Old.OrderSearch(old).FindAsync(2, "B-", 1, 3, Ct));
        Assert.Equal(3, (await new New.OrderSearch(fix).FindAsync(2, "B-", 1, 3, Ct)).Count);
    }

    [Fact]
    public async Task Page_of_a_tenant_among_foreign_rows()
    {
        await using var old = OldContext();
        await using var fix = NewContext();

        Assert.Empty(await new Old.OrderSearch(old).FindAsync(1, "", 0, 3, Ct));
        Assert.Equal(3, (await new New.OrderSearch(fix).FindAsync(1, "", 1, 3, Ct)).Count);
    }

    [Fact]
    public async Task Number_of_queries()
    {
        await using var old = OldContext();
        await new Old.OrderSearch(old).FindAsync(1, "", 0, 6, Ct);
        Assert.Equal(7, _queries.Count);

        _queries.Count = 0;
        await using var fix = NewContext();
        await new New.OrderSearch(fix).FindAsync(1, "", 1, 6, Ct);
        Assert.Equal(1, _queries.Count);
    }
}
