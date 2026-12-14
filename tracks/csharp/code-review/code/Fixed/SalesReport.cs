// Fixed version of task 04. Tests: dotnet test --filter "FullyQualifiedName~SalesTests"
namespace Shop.Reports.Fixed;

public sealed record Order(string Customer, DateOnly Date, decimal Total, bool IsPaid);

public sealed record CustomerSpend(string Customer, decimal Spent);

public sealed record SalesReport(
    decimal Revenue, int Orders, decimal Average, IReadOnlyList<CustomerSpend> TopCustomers);

public static class SalesReportBuilder
{
    public static SalesReport Build(IEnumerable<Order> orders, DateOnly from, DateOnly to)
    {
        // One filter for every number in the report, and one pass over the source.
        var paid = orders.Where(o => o.IsPaid && o.Date >= from && o.Date <= to).ToList();

        var revenue = paid.Sum(o => o.Total);

        var top = paid
            .GroupBy(o => o.Customer)
            .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.Total)))
            .OrderByDescending(c => c.Spent)
            .ThenBy(c => c.Customer, StringComparer.Ordinal)
            .Take(3)
            .ToList();

        var average = paid.Count == 0
            ? 0
            : Math.Round(revenue / paid.Count, 2, MidpointRounding.AwayFromZero);

        return new SalesReport(revenue, paid.Count, average, top);
    }
}
