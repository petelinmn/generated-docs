// Example: adapters: in-memory implementations of the ports
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~CompositionTests"
using Application;
using Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<OrderId, Order> _store = new();
    public Task AddAsync(Order order, CancellationToken ct) { _store[order.Id] = order; return Task.CompletedTask; }
    public Task<Order?> FindAsync(OrderId id, CancellationToken ct) => Task.FromResult(_store.GetValueOrDefault(id));
}

public sealed class InMemoryEventPublisher : IEventPublisher
{
    public List<DomainEvent> Published { get; } = [];
    public Task PublishAsync(DomainEvent e, CancellationToken ct) { Published.Add(e); return Task.CompletedTask; }
}

public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryEventPublisher>();
        services.AddSingleton<IEventPublisher>(sp => sp.GetRequiredService<InMemoryEventPublisher>());
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        return services;
    }
}
