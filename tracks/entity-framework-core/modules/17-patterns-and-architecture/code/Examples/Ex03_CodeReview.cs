// Example: three code review cases - bad code, what the reviewer says, the fixed code - each checked by running.
// Module: entity-framework-core/17-patterns-and-architecture (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

// ---- Case 1: a generic repository that hides nothing and loads everything ----

// BEFORE: GetAll() returns a List, so every filter runs in memory after the whole table is loaded.
public sealed class GenericRepository<T>(DbContext context) where T : class
{
    public List<T> GetAll() => context.Set<T>().ToList();

    public void Save() => context.SaveChanges();
}

// ---- Case 2: an anemic cart: public setters and a public list let any caller break the rules ----

// BEFORE: nothing stops a negative quantity or an empty checkout.
public class AnemicCart
{
    public string Customer { get; set; } = "";

    public string Status { get; set; } = "Open";

    public List<AnemicLine> Lines { get; set; } = [];
}

public class AnemicLine
{
    public string Sku { get; set; } = "";

    public int Quantity { get; set; }
}

public static class CodeReviewExamples
{
    static Mem<CartContext> Seeded()
    {
        var db = AggregateExamples.Db();
        using CartContext context = db.Create();
        foreach (string name in new[] { "Ada", "Linus", "Grace" })
        {
            var cart = new Cart(name);
            cart.AddItem("book", 1, 45m);
            cart.AddItem("pen", 2, 2m);
            context.Carts.Add(cart);
        }

        context.SaveChanges();
        return db;
    }

    // Case 1. Reviewer: "GetAll().Where(...) pulls every cart into memory and tracks it. Ask the database a question instead."
    public static (int trackedBefore, int trackedAfter) FilterInMemoryVsInDatabase()
    {
        using var db = Seeded();
        int before, after;
        using (CartContext c1 = db.Create())
        {
            var repo = new GenericRepository<Cart>(c1);
            _ = repo.GetAll().Where(c => c.Customer == "Ada").ToList();
            before = c1.ChangeTracker.Entries<Cart>().Count();
        }

        using (CartContext c2 = db.Create())
        {
            _ = new CartRepository(c2).OpenCartsOf("Ada");
            after = c2.ChangeTracker.Entries<Cart>().Count();
        }

        return (before, after);
    }

    // Case 2. Reviewer: "The invariants are only in the callers' heads. Make the aggregate refuse invalid changes."
    public static (bool anemicAcceptsBadData, bool aggregateRefuses) InvariantsBeforeAndAfter()
    {
        var anemic = new AnemicCart { Customer = "Ada" };
        anemic.Lines.Add(new AnemicLine { Sku = "book", Quantity = -5 });
        anemic.Status = "CheckedOut";
        bool accepts = anemic.Lines[0].Quantity < 0 && anemic.Status == "CheckedOut";

        var cart = new Cart("Ada");
        bool refuses = false;
        try
        {
            cart.AddItem("book", -5, 45m);
        }
        catch (ArgumentOutOfRangeException)
        {
            refuses = true;
        }

        return (accepts, refuses);
    }

    // Case 3. Reviewer: "A list screen loads the whole aggregates and tracks them. Project to what the screen shows."
    public static (int trackedGraph, int trackedProjection, int graphColumns, int projectionColumns) ListScreen()
    {
        using var db = Seeded();
        int graphTracked, projectionTracked, graphColumns, projectionColumns;
        using (CartContext c1 = db.Create())
        {
            IQueryable<Cart> graph = c1.Carts.Include(c => c.Lines);
            graphColumns = Columns(graph.ToQueryString());
            _ = graph.ToList().Select(c => (c.Id, c.Customer, c.Lines.Count)).ToList();
            graphTracked = c1.ChangeTracker.Entries().Count();
        }

        using (CartContext c2 = db.Create())
        {
            IQueryable<CartSummary> projection = c2.Carts.AsNoTracking().Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count));
            projectionColumns = Columns(projection.ToQueryString());
            _ = projection.ToList();
            projectionTracked = c2.ChangeTracker.Entries().Count();
        }

        return (graphTracked, projectionTracked, graphColumns, projectionColumns);
    }

    // The number of items in the SELECT list of the first statement.
    static int Columns(string sql)
    {
        string select = sql.Split("FROM")[0];
        return select.Split(',').Length;
    }
}
