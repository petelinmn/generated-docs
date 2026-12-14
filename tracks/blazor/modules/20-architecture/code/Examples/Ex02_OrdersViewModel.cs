// Example: screen logic in a plain class that needs no renderer to test.
// Module: blazor/20-architecture (advanced)
namespace Examples;

public sealed class Ex02_OrdersViewModel(IOrderSource source)
{
    private IReadOnlyList<Order> all = [];

    public decimal Minimum { get; set; }
    public IEnumerable<Order> Visible => all.Where(o => o.Total >= Minimum);
    public decimal VisibleTotal => Visible.Sum(o => o.Total);

    public async Task LoadAsync(CancellationToken cancellationToken = default) =>
        all = await source.GetAsync(cancellationToken);
}
