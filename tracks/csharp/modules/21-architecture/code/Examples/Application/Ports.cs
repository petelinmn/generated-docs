// Example: ports: the application declares what it needs from the outside world
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~HandlerTests"
using Domain;

namespace Application;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task<Order?> FindAsync(OrderId id, CancellationToken ct);
}

public interface IEventPublisher
{
    Task PublishAsync(DomainEvent e, CancellationToken ct);
}
