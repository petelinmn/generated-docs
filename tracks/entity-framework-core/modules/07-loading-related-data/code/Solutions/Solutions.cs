// Solutions to the exercises of module entity-framework-core/07-loading-related-data.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: names of customers with the titles of products they bought, loaded with one command.
    public static (string[] products, int commands) ProductsOfCustomer(ShopDatabase db, string customer)
    {
        string[] products = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            Customer loaded = c.Customers
                .Include(x => x.Orders).ThenInclude(o => o.Lines).ThenInclude(l => l.Product)
                .Single(x => x.Name == customer);
            products = loaded.Orders.SelectMany(o => o.Lines).Select(l => l.Product!.Name).Order().ToArray();
        });
        return (products, commands);
    }

    // Exercise 2: load only the paid-or-shipped orders of Ada with a filtered Include.
    public static int NotNewOrders(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Customers
            .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
            .Single(c => c.Name == "Ada").Orders.Count;
    }

    // Exercise 3: the order counts of all customers without the N+1 problem; return the counts and the commands.
    public static (int[] counts, int commands) OrderCounts(ShopDatabase db)
    {
        (int commands, int[] counts) = SplitExamples.Aggregated(db);
        return (counts, commands);
    }

    // Exercise 4: load the lines of one order explicitly and say whether the collection counts as loaded.
    public static (int lines, bool loaded) ExplicitLines(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Order order = context.Orders.First();
        var entry = context.Entry(order).Collection(o => o.Lines);
        entry.Load();
        return (order.Lines.Count, entry.IsLoaded);
    }
}
