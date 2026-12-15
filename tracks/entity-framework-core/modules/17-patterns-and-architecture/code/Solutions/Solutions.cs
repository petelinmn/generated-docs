// Solutions to the exercises of module entity-framework-core/17-patterns-and-architecture.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: a specification "checked out" combined with "of customer", used for a count.
    public static int CheckedOutOf(string customer)
    {
        using var db = AggregateExamples.Db();
        using CartContext context = db.Create();
        foreach (var (name, done) in new[] { ("Ada", true), ("Ada", false), ("Linus", true) })
        {
            var cart = new Cart(name);
            cart.AddItem("x", 1, 1m);
            if (done)
            {
                cart.CheckOut();
            }

            context.Carts.Add(cart);
        }

        context.SaveChanges();
        var spec = new Spec<Cart>(c => c.Status == CartStatus.CheckedOut).And(new Spec<Cart>(c => c.Customer == customer));
        return spec.Apply(context.Carts).Count();
    }

    // Exercise 2: the totals of the carts through Dapper, ordered by Id (integers only: SQLite stores decimals loosely).
    public static (long id, long items)[] ItemCounts()
        => CqrsExamples.DapperRead().Select(r => (r.Id, r.Items)).ToArray();

    // Exercise 3: which error does checking out an empty cart give?
    public static string EmptyCheckout()
    {
        try
        {
            new Cart("Ada").CheckOut();
        }
        catch (InvalidOperationException e)
        {
            return e.Message;
        }

        return "";
    }

    // Exercise 4: how many events does the aggregate hold before and after the interceptor dispatched them?
    public static (int held, int heldAfter) EventQueue()
    {
        List<object> published = [];
        using var db = AggregateExamples.Db(new DomainEventInterceptor(published));
        using CartContext context = db.Create();
        var cart = new Cart("Ada");
        cart.AddItem("x", 1, 1m);
        cart.CheckOut();
        int held = cart.Events.Count;
        context.Carts.Add(cart);
        context.SaveChanges();
        return (held, cart.Events.Count);
    }
}
