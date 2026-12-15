// Example: owned types, value conversions and shadow properties.
// Module: entity-framework-core/11-advanced-modeling (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record Address(string Street, string City);

public record Email(string Value);

public enum Tier { Basic, Gold }

public class Client
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public Address? Home { get; set; }

    public Email? Contact { get; set; }

    public Tier Tier { get; set; }
}

public class ClientContext(DbContextOptions<ClientContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(b =>
        {
            b.OwnsOne(c => c.Home);
            b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
            b.Property(c => c.Tier).HasConversion<string>();
            b.Property<DateTime>("LastSeen");
        });
    }
}

public static class OwnedExamples
{
    public static Mem<ClientContext> Db() => new(o => new ClientContext(o));

    // The owned type shares the table of its owner; columns are prefixed with the navigation name.
    public static string[] OwnedColumns()
    {
        using var db = Db();
        return db.Columns("Clients");
    }

    // The value object is stored as plain text and the enum as its name.
    public static (string contact, string tier) ConvertedValues()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.Add(new Client { Name = "Ada", Contact = new Email("ada@example.com"), Tier = Tier.Gold, Home = new Address("1 Main", "London") });
        context.SaveChanges();
        string contact = context.Database.SqlQueryRaw<string>("SELECT Contact AS \"Value\" FROM Clients").Single();
        string tier = context.Database.SqlQueryRaw<string>("SELECT Tier AS \"Value\" FROM Clients").Single();
        return (contact, tier);
    }

    // An owned type is loaded together with its owner; no Include is needed.
    public static string? OwnedIsAlwaysLoaded()
    {
        using var db = Db();
        using (ClientContext seed = db.Create())
        {
            seed.Clients.Add(new Client { Name = "Ada", Home = new Address("1 Main", "London") });
            seed.SaveChanges();
        }

        using ClientContext context = db.Create();
        return context.Clients.Single().Home?.City;
    }

    // Queries can filter on owned properties and converted values.
    public static string[] FilterOnOwnedAndConverted()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.AddRange(
            new Client { Name = "Ada", Tier = Tier.Gold, Home = new Address("1 Main", "London") },
            new Client { Name = "Linus", Tier = Tier.Basic, Home = new Address("2 Side", "Helsinki") });
        context.SaveChanges();
        return context.Clients.Where(c => c.Home!.City == "London" && c.Tier == Tier.Gold).Select(c => c.Name).ToArray();
    }

    // A shadow property has a column but no CLR property; it is read and written through EF.Property/Entry.
    public static (DateTime stored, string[] clrProperties) ShadowProperty()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        var client = new Client { Name = "Ada" };
        context.Clients.Add(client);
        var stamp = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        context.Entry(client).Property("LastSeen").CurrentValue = stamp;
        context.SaveChanges();
        DateTime stored = context.Clients.Select(c => EF.Property<DateTime>(c, "LastSeen")).Single();
        string[] clr = typeof(Client).GetProperties().Select(p => p.Name).Order().ToArray();
        return (stored, clr);
    }
}
