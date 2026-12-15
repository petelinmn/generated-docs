using Examples;
using Solutions;

namespace Tests;

public class Ex02_ConflictTests
{
    [Fact]
    public void SecondWriterFails()
    {
        using var db = new BankDatabase();
        Assert.Equal(("DbUpdateConcurrencyException", 110m), Conflict.SecondWriterFails(db));
    }

    [Fact]
    public void TokenIsInWhere()
    {
        using var db = new BankDatabase();
        string sql = Conflict.UpdateSql(db);
        Assert.Contains("WHERE \"Id\" = @p1 AND \"Balance\" = @p2", sql);
    }

    [Fact]
    public void NonTokenColumn_AlsoFails()
    {
        // The token is part of the WHERE of every UPDATE of the row, even if only another column changed.
        using var db = new BankDatabase();
        (bool failed, string? note) = Conflict.NonTokenColumn(db);
        Assert.Equal((true, (string?)null), (failed, note));
    }
}

public class Ex03_ResolutionTests
{
    [Fact]
    public void DatabaseWins() => Assert.Equal(110m, Resolution.DatabaseWins(new BankDatabase()));

    [Fact]
    public void ClientWins() => Assert.Equal(500m, Resolution.ClientWins(new BankDatabase()));

    [Fact]
    public void Merge() => Assert.Equal((130m, 2), Resolution.MergeWithRetry(new BankDatabase(), 20m));
}

public class Ex04_EdgesTests
{
    [Fact]
    public void UpdateOfDeletedRow() => Assert.Equal(("DbUpdateConcurrencyException", true), Edges.UpdateOfDeletedRow(new BankDatabase()));

    [Fact]
    public void DeleteWithStaleToken() => Assert.Equal("DbUpdateConcurrencyException", Edges.DeleteWithStaleToken(new BankDatabase()));

    [Fact]
    public void VersionToken() => Assert.Equal(("DbUpdateConcurrencyException", 2), Edges.VersionToken(new BankDatabase()));

    [Fact]
    public void AtomicIncrement() => Assert.Equal(120m, Edges.AtomicIncrement(new BankDatabase()));
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal((70m, 80m), Exercises.Transfer(new BankDatabase(), 30m));

    [Fact]
    public void Exercise2()
    {
        var db = new BankDatabase();
        (decimal balance, int attempts) = Exercises.WithdrawWithRetry(db, 10m, () =>
        {
            using var other = db.CreateContext();
            other.Accounts.Single(a => a.Owner == "Ada").Balance += 5;
            other.SaveChanges();
        });
        Assert.Equal((95m, 2), (balance, attempts));
    }

    [Fact]
    public void Exercise3() => Assert.Equal((true, true), Exercises.WhichColumnsConflict(new BankDatabase()));

    [Fact]
    public void Exercise4() => Assert.Equal(125m, Exercises.Deposit(new BankDatabase(), 25m));
}
