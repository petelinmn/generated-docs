// Example: the contract the UI depends on; the host decides the implementation.
// Module: blazor/20-architecture (basics)
namespace Examples;

public sealed record Order(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    // On the server this reads the database, in the browser it calls the API.
    Task<IReadOnlyList<Order>> GetAsync(CancellationToken cancellationToken = default);
}

public sealed class InMemoryOrderSource : IOrderSource
{
    public Task<IReadOnlyList<Order>> GetAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Order>>([new(1, "Ann", 30), new(2, "Bob", 70)]);
}
