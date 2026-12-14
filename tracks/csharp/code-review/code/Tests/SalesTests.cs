// Task 04: each problem is shown on the original code and checked on the fixed one.
using Old = Shop.Reports;
using New = Shop.Reports.Fixed;

public class SalesTests
{
    private static readonly DateOnly Day = new(2026, 12, 1);

    private static Old.Order O(string customer, decimal total, bool paid = true) => new(customer, Day, total, paid);

    private static New.Order N(string customer, decimal total, bool paid = true) => new(customer, Day, total, paid);

    [Fact]
    public void Unpaid_orders_in_the_count()
    {
        var old = Old.SalesReportBuilder.Build([O("Ann", 100m), O("Bob", 50m, paid: false)], Day, Day);
        var fix = New.SalesReportBuilder.Build([N("Ann", 100m), N("Bob", 50m, paid: false)], Day, Day);

        Assert.Equal((2, 50m), (old.Orders, old.Average));
        Assert.Equal((1, 100m), (fix.Orders, fix.Average));
    }

    [Fact]
    public void Best_customer_who_comes_fourth_in_the_data()
    {
        (string Name, decimal Total)[] data = [("A", 1m), ("B", 2m), ("C", 3m), ("D", 500m)];

        var old = Old.SalesReportBuilder.Build(data.Select(d => O(d.Name, d.Total)), Day, Day);
        var fix = New.SalesReportBuilder.Build(data.Select(d => N(d.Name, d.Total)), Day, Day);

        Assert.DoesNotContain(old.TopCustomers, c => c.Customer == "D");
        Assert.Equal("D", fix.TopCustomers[0].Customer);
    }

    [Fact]
    public void Order_of_the_top_list()
    {
        var old = Old.SalesReportBuilder.Build([O("Ann", 1m), O("Bob", 9m)], Day, Day);
        var fix = New.SalesReportBuilder.Build([N("Ann", 1m), N("Bob", 9m)], Day, Day);

        Assert.Equal(["Ann", "Bob"], old.TopCustomers.Select(c => c.Customer));
        Assert.Equal(["Bob", "Ann"], fix.TopCustomers.Select(c => c.Customer));
    }

    [Fact]
    public void Empty_period()
    {
        Assert.Throws<DivideByZeroException>(() => Old.SalesReportBuilder.Build([], Day, Day));

        var fix = New.SalesReportBuilder.Build([], Day, Day);
        Assert.Equal((0m, 0, 0m), (fix.Revenue, fix.Orders, fix.Average));
    }

    [Fact]
    public void How_many_times_the_source_is_read()
    {
        var reads = 0;

        IEnumerable<Old.Order> OldSource()
        {
            reads++;
            yield return O("Ann", 1m);
        }

        IEnumerable<New.Order> NewSource()
        {
            reads++;
            yield return N("Ann", 1m);
        }

        Old.SalesReportBuilder.Build(OldSource(), Day, Day);
        Assert.Equal(3, reads);

        reads = 0;
        New.SalesReportBuilder.Build(NewSource(), Day, Day);
        Assert.Equal(1, reads);
    }
}
