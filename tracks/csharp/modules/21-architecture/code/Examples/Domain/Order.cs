// Example: a rich aggregate that guards its invariants and records events
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~OrderTests"
namespace Domain;

public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
}

public record OrderLine(string Sku, int Quantity, Money UnitPrice)
{
    public Money Total => UnitPrice * Quantity;
}

public abstract record DomainEvent;
public record OrderPlaced(OrderId OrderId, Money Total) : DomainEvent;
public record OrderCancelled(OrderId OrderId, string Reason) : DomainEvent;

public sealed class Order
{
    private readonly List<OrderLine> _lines = new();
    private readonly List<DomainEvent> _events = new();

    public OrderId Id { get; } = OrderId.New();
    public string Currency { get; }
    public bool IsPlaced { get; private set; }
    public bool IsCancelled { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines;
    public IReadOnlyList<DomainEvent> Events => _events;

    public Order(string currency) => Currency = currency;

    public Money Total => _lines.Aggregate(Money.Zero(Currency), (sum, l) => sum + l.Total);

    public void AddLine(string sku, int quantity, Money unitPrice)
    {
        if (IsPlaced) throw new InvalidOperationException("Order is already placed.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (unitPrice.Currency != Currency) throw new InvalidOperationException("Currency mismatch.");
        _lines.Add(new OrderLine(sku, quantity, unitPrice));
    }

    public void Place()
    {
        if (IsPlaced) throw new InvalidOperationException("Order is already placed.");
        if (_lines.Count == 0) throw new InvalidOperationException("Order is empty.");
        IsPlaced = true;
        _events.Add(new OrderPlaced(Id, Total));
    }

    // Exercise 5.
    public void Cancel(string reason)
    {
        if (!IsPlaced) throw new InvalidOperationException("Only a placed order can be cancelled.");
        if (IsCancelled) throw new InvalidOperationException("Order is already cancelled.");
        IsCancelled = true;
        _events.Add(new OrderCancelled(Id, reason));
    }
}
