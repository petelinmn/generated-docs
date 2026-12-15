// Example: an aggregate with invariants, mapped through a backing field; repository + Unit of Work on one DbContext.
// Module: entity-framework-core/17-patterns-and-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class AggregateExamples
{
    public static Mem<CartContext> Db(params Microsoft.EntityFrameworkCore.Diagnostics.IInterceptor[] interceptors)
        => new(o => new CartContext(o), b => b.AddInterceptors(interceptors));

    // The invariants live in the aggregate: repeated AddItem merges lines, bad input is refused.
    public static (int lines, int quantity, decimal total) Merge()
    {
        var cart = new Cart("Ada");
        cart.AddItem("book", 1, 45m);
        cart.AddItem("book", 2, 45m);
        cart.AddItem("pen", 3, 2m);
        return (cart.Lines.Count, cart.Lines.Single(l => l.Sku == "book").Quantity, cart.Total);
    }

    public static string[] Refusals()
    {
        var cart = new Cart("Ada");
        List<string> errors = [];
        try { cart.AddItem("book", 0, 45m); } catch (ArgumentOutOfRangeException) { errors.Add("zero quantity"); }
        try { cart.CheckOut(); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        cart.AddItem("book", 1, 45m);
        cart.CheckOut();
        try { cart.AddItem("pen", 1, 2m); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        return errors.ToArray();
    }

    // EF fills the private collection through the backing field; the public view is read-only.
    public static (int lines, bool isReadOnlyView, CartStatus status) RoundTrip()
    {
        using var db = Db();
        using (CartContext context = db.Create())
        {
            var cart = new Cart("Ada");
            cart.AddItem("book", 2, 45m);
            cart.AddItem("pen", 1, 2m);
            cart.CheckOut();
            context.Carts.Add(cart);
            context.SaveChanges();
        }

        using CartContext reader = db.Create();
        Cart loaded = new CartRepository(reader).Find(1)!;
        return (loaded.Lines.Count, loaded.Lines is not List<CartLine>, loaded.Status);
    }

    // The context is the Unit of Work: two repositories over it are saved by one SaveChanges, in one transaction.
    public static (int commits, int carts) UnitOfWork()
    {
        var counter = new CommitCounter();
        using var db = Db(counter);
        using CartContext context = db.Create();
        var carts = new CartRepository(context);
        var a = new Cart("Ada");
        a.AddItem("book", 1, 45m);
        var b = new Cart("Linus");
        b.AddItem("pen", 2, 2m);
        carts.Add(a);
        carts.Add(b);
        int before = counter.Commits;
        context.SaveChanges();
        int commits = counter.Commits - before;
        return (commits, context.Carts.Count());
    }

    // Domain events reach the handler only after the commit.
    public static (int beforeSave, int afterSave, string payload) Events()
    {
        List<object> published = [];
        using var db = Db(new DomainEventInterceptor(published));
        using CartContext context = db.Create();
        var cart = new Cart("Ada");
        cart.AddItem("book", 2, 45m);
        cart.CheckOut();
        context.Carts.Add(cart);
        int before = published.Count;
        context.SaveChanges();
        var e = (CartCheckedOut)published.Single();
        return (before, published.Count, $"{e.Customer} {e.Total}");
    }

    // A specification is a value: two of them combine into one SQL condition.
    public static (string[] names, string sql) Specifications()
    {
        using var db = Db();
        using CartContext context = db.Create();
        foreach (var (customer, checkedOut) in new[] { ("Ada", false), ("Ada", true), ("Linus", false) })
        {
            var cart = new Cart(customer);
            cart.AddItem("x", 1, 1m);
            if (checkedOut)
            {
                cart.CheckOut();
            }

            context.Carts.Add(cart);
        }

        context.SaveChanges();
        var open = new Spec<Cart>(c => c.Status == CartStatus.Open);
        var ofAda = new Spec<Cart>(c => c.Customer == "Ada");
        IQueryable<Cart> query = open.And(ofAda).Apply(context.Carts);
        return (query.Select(c => c.Customer + c.Id).ToArray(), query.ToQueryString().Split('\n').Last(l => l.Contains("WHERE")).Trim());
    }
}
