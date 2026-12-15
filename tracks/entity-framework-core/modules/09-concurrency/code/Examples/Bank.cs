// Model for the concurrency module: accounts guarded by concurrency tokens.
// Module: entity-framework-core/09-concurrency
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Account
{
    public int Id { get; set; }

    public required string Owner { get; set; }

    // A concurrency token: every UPDATE/DELETE adds "AND Balance = <original value>" to its WHERE.
    public decimal Balance { get; set; }

    public string? Note { get; set; }
}

// SQLite has no automatic row version, so this entity keeps its own counter that the application bumps.
public class Ticket
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Version { get; set; }
}

public class BankContext(DbContextOptions<BankContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
        modelBuilder.Entity<Ticket>().Property(t => t.Version).IsConcurrencyToken();
    }
}

public sealed class BankDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public BankDatabase()
    {
        _connection.Open();
        using BankContext context = CreateContext();
        context.Database.EnsureCreated();
        context.Accounts.AddRange(new Account { Owner = "Ada", Balance = 100m }, new Account { Owner = "Linus", Balance = 50m });
        context.Tickets.Add(new Ticket { Title = "Bug", Version = 1 });
        context.SaveChanges();
    }

    public BankContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<BankContext> builder = new DbContextOptionsBuilder<BankContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new BankContext(builder.Options);
    }

    public decimal BalanceOf(string owner)
    {
        using BankContext context = CreateContext();
        return context.Accounts.Single(a => a.Owner == owner).Balance;
    }

    public void Dispose() => _connection.Dispose();
}
