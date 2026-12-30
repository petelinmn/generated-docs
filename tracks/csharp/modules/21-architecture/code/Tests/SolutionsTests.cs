using System.Reflection;
using Application;
using Domain;
using Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

// Exercise 1.
public class MoneyTests
{
    [Fact] public void Money_Equality_IsByValue() => Assert.Equal(new Money(5, "EUR"), new Money(5, "EUR"));

    [Fact]
    public void Money_AddsAndMultiplies() =>
        Assert.Equal(new Money(7, "EUR"), Money.Zero("EUR") + new Money(2, "EUR") * 3 + new Money(1, "EUR"));

    [Fact]
    public void Money_DifferentCurrencies_Throw() =>
        Assert.Throws<InvalidOperationException>(() => new Money(1, "EUR") + new Money(1, "USD"));
}

// Exercise 2.
public class OrderTests
{
    [Fact]
    public void Place_WithLines_RaisesEventAndComputesTotal()
    {
        var o = new Order("EUR");
        o.AddLine("book", 2, new Money(12.50m, "EUR"));
        o.AddLine("pen", 3, new Money(1.20m, "EUR"));
        o.Place();
        Assert.Equal(28.60m, o.Total.Amount);
        Assert.IsType<OrderPlaced>(Assert.Single(o.Events));
    }

    [Fact] public void Place_Empty_Throws() => Assert.Throws<InvalidOperationException>(() => new Order("EUR").Place());

    [Fact]
    public void AddLine_AfterPlace_Throws()
    {
        var o = new Order("EUR"); o.AddLine("a", 1, new Money(1, "EUR")); o.Place();
        Assert.Throws<InvalidOperationException>(() => o.AddLine("b", 1, new Money(1, "EUR")));
    }

    [Fact] public void AddLine_WrongCurrency_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new Order("EUR").AddLine("a", 1, new Money(1, "USD")));
}

// Exercise 3: the handler depends on ports, so it is testable with fakes.
public class HandlerTests
{
    public class FakeRepo : IOrderRepository
    {
        public List<Order> Added = new();
        public Task AddAsync(Order o, CancellationToken ct) { Added.Add(o); return Task.CompletedTask; }
        public Task<Order?> FindAsync(OrderId id, CancellationToken ct) => Task.FromResult(Added.FirstOrDefault(o => o.Id == id));
    }
    public class FakePublisher : IEventPublisher
    {
        public List<DomainEvent> Events = new();
        public Task PublishAsync(DomainEvent e, CancellationToken ct) { Events.Add(e); return Task.CompletedTask; }
    }

    [Fact]
    public async Task PlaceOrder_StoresOrderAndPublishesEvent()
    {
        var repo = new FakeRepo(); var pub = new FakePublisher();
        var id = await new PlaceOrderHandler(repo, pub).HandleAsync(new PlaceOrderCommand("EUR", [("a", 2, 5m)]), TestContext.Current.CancellationToken);
        Assert.Single(repo.Added);
        Assert.Equal(id, repo.Added[0].Id);
        var placed = Assert.IsType<OrderPlaced>(Assert.Single(pub.Events));
        Assert.Equal(10m, placed.Total.Amount);
    }
}

// Exercise 4: dependency rules as tests.
public class ArchitectureTests
{
    private static IEnumerable<string> RefsOf(Assembly a) => a.GetReferencedAssemblies().Select(r => r.Name!)
        .Where(n => !n.StartsWith("System") && n != "netstandard" && n != "mscorlib" && !n.StartsWith("Microsoft."));

    [Fact] public void Domain_DependsOnNothingElse() => Assert.Empty(RefsOf(typeof(Order).Assembly));
    [Fact] public void Application_DependsOnlyOnDomain() => Assert.Equal(["Domain"], RefsOf(typeof(Mediator).Assembly).Order());
    [Fact] public void Infrastructure_DependsOnApplicationAndDomain() => Assert.Equal(["Application", "Domain"], RefsOf(typeof(InMemoryOrderRepository).Assembly).Order());
}

// Exercise 5, checked through the dispatcher and the real registrations.
public class CompositionTests
{
    [Fact]
    public async Task Place_Summarize_Cancel()
    {
        var ct = TestContext.Current.CancellationToken;
        using var provider = new ServiceCollection().AddApplication().AddInfrastructure().BuildServiceProvider();
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<Mediator>();
        var events = provider.GetRequiredService<InMemoryEventPublisher>();

        var id = await mediator.SendAsync(new PlaceOrderCommand("EUR", [("book", 2, 12.50m), ("pen", 3, 1.20m)]), ct);
        var summary = await mediator.SendAsync(new GetOrderSummaryQuery(id), ct);
        Assert.Equal((2, 28.60m, "EUR"), (summary!.Lines, summary.Total, summary.Currency));

        Assert.True(await mediator.SendAsync(new CancelOrderCommand(id, "changed mind"), ct));
        Assert.False(await mediator.SendAsync(new CancelOrderCommand(OrderId.New(), "x"), ct));
        Assert.IsType<OrderCancelled>(events.Published[^1]);
    }
}
