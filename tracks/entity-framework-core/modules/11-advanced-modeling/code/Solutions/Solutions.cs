// Solutions to the exercises of module entity-framework-core/11-advanced-modeling.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: names of clients living in a city, filtering on the owned Address.
    public static string[] ClientsIn(string city)
    {
        using var db = OwnedExamples.Db();
        using ClientContext context = db.Create();
        context.Clients.AddRange(
            new Client { Name = "Ada", Home = new Address("1 Main", "London") },
            new Client { Name = "Linus", Home = new Address("2 Side", "Helsinki") });
        context.SaveChanges();
        return context.Clients.Where(c => c.Home!.City == city).Select(c => c.Name).ToArray();
    }

    // Exercise 2: the total of all payments plus how many are cash, over a TPH hierarchy.
    public static (decimal total, int cash) PaymentStats()
    {
        using var db = new Mem<TphContext>(o => new TphContext(o));
        using TphContext context = db.Create();
        context.Payments.AddRange(new CardPayment { Amount = 10m, Last4 = "1111" }, new CashPayment { Amount = 5m }, new CashPayment { Amount = 7m });
        context.SaveChanges();
        return (context.Payments.AsEnumerable().Sum(p => p.Amount), context.Payments.OfType<CashPayment>().Count());
    }

    // Exercise 3: "delete" a document by flag and prove it vanishes from normal queries but not from IgnoreQueryFilters.
    public static (int visible, int all) SoftDeleteOne()
    {
        using var db = new Mem<DocContext>(o => new DocContext(o));
        using DocContext context = db.Create();
        context.Docs.AddRange(new Doc { Title = "a" }, new Doc { Title = "b" });
        context.SaveChanges();
        context.Docs.First().IsDeleted = true;
        context.SaveChanges();
        return (context.Docs.Count(), context.Docs.IgnoreQueryFilters().Count());
    }

    // Exercise 4: store tags in the JSON column and find documents by tag.
    public static string[] FindByTag(string tag)
    {
        using var db = new Mem<DocContext>(o => new DocContext(o));
        using DocContext context = db.Create();
        context.Docs.AddRange(
            new Doc { Title = "x", Settings = new DocSettings { Tags = ["red", "blue"] } },
            new Doc { Title = "y", Settings = new DocSettings { Tags = ["blue"] } });
        context.SaveChanges();
        return context.Docs.Where(d => d.Settings.Tags.Contains(tag)).OrderBy(d => d.Title).Select(d => d.Title).ToArray();
    }
}
