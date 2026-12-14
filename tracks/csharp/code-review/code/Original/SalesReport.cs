namespace Shop.Reports;

public sealed record Order(string Customer, DateOnly Date, decimal Total, bool IsPaid);

public sealed record CustomerSpend(string Customer, decimal Spent);

public sealed record SalesReport(
    decimal Revenue, int Orders, decimal Average, IReadOnlyList<CustomerSpend> TopCustomers);

public static class SalesReportBuilder
{
    public static SalesReport Build(IEnumerable<Order> orders, DateOnly from, DateOnly to)
    {
        var inPeriod = orders.Where(o => o.Date >= from && o.Date <= to);

        var revenue = inPeriod.Where(o => o.IsPaid).Sum(o => o.Total);
        var count = inPeriod.Count();

        var top = inPeriod
            .Where(o => o.IsPaid)
            .GroupBy(o => o.Customer)
            .Take(3)
            .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.Total)))
            .OrderByDescending(c => c.Spent)
            .OrderBy(c => c.Customer)
            .ToList();

        var average = Math.Round(revenue / count, 2, MidpointRounding.AwayFromZero);

        return new SalesReport(revenue, count, average, top);
    }
}
