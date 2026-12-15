// Example: single query versus split query, and the N+1 problem.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class SplitExamples
{
    // Two collections through one customer: one command, but the rows multiply.
    public static (int commands, int orders) SingleQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // AsSplitQuery: one command per included collection; same result, no multiplication.
    public static (int commands, int orders) SplitQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .AsSplitQuery()
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // N+1: one query for the list, then one query per element.
    public static (int commands, int[] counts) NPlusOne(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).ToList()
                .Select(x => c.Orders.Count(o => o.CustomerId == x.Id)).ToArray();
        });
        return (commands, counts);
    }

    // The fix: let the database aggregate, a single command.
    public static (int commands, int[] counts) Aggregated(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).Select(x => x.Orders.Count).ToArray();
        });
        return (commands, counts);
    }
}
