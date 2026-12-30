// Example: commands, queries and a small dispatcher
// Module: csharp/21-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~HandlerTests"
using Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public interface IRequest<TResponse> { }

public interface IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken ct);
}

public sealed class Mediator(IServiceProvider sp)
{
    public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
    {
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = sp.GetRequiredService(handlerType);
        return handler.HandleAsync((dynamic)request, ct);
    }
}

// Command: changes state
public record PlaceOrderCommand(string Currency, IReadOnlyList<(string Sku, int Qty, decimal Price)> Lines) : IRequest<OrderId>;

public sealed class PlaceOrderHandler(IOrderRepository repo, IEventPublisher events) : IRequestHandler<PlaceOrderCommand, OrderId>
{
    public async Task<OrderId> HandleAsync(PlaceOrderCommand cmd, CancellationToken ct)
    {
        var order = new Order(cmd.Currency);
        foreach (var l in cmd.Lines) order.AddLine(l.Sku, l.Qty, new Money(l.Price, cmd.Currency));
        order.Place();
        await repo.AddAsync(order, ct);
        foreach (var e in order.Events) await events.PublishAsync(e, ct);
        return order.Id;
    }
}

// Query: returns data and changes nothing
public record GetOrderSummaryQuery(OrderId Id) : IRequest<OrderSummary?>;
public record OrderSummary(Guid Id, int Lines, decimal Total, string Currency);

public sealed class GetOrderSummaryHandler(IOrderRepository repo) : IRequestHandler<GetOrderSummaryQuery, OrderSummary?>
{
    public async Task<OrderSummary?> HandleAsync(GetOrderSummaryQuery q, CancellationToken ct) =>
        await repo.FindAsync(q.Id, ct) is { } o ? new OrderSummary(o.Id.Value, o.Lines.Count, o.Total.Amount, o.Currency) : null;
}

// Exercise 5: the rules stay in the domain, the handler only orchestrates.
public record CancelOrderCommand(OrderId Id, string Reason) : IRequest<bool>;

public sealed class CancelOrderHandler(IOrderRepository repo, IEventPublisher events) : IRequestHandler<CancelOrderCommand, bool>
{
    public async Task<bool> HandleAsync(CancelOrderCommand cmd, CancellationToken ct)
    {
        var order = await repo.FindAsync(cmd.Id, ct);
        if (order is null) return false;
        order.Cancel(cmd.Reason);
        await events.PublishAsync(order.Events[^1], ct);
        return true;
    }
}

public static class ApplicationServices
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services
        .AddScoped<Mediator>()
        .AddScoped<IRequestHandler<PlaceOrderCommand, OrderId>, PlaceOrderHandler>()
        .AddScoped<IRequestHandler<GetOrderSummaryQuery, OrderSummary?>, GetOrderSummaryHandler>()
        .AddScoped<IRequestHandler<CancelOrderCommand, bool>, CancelOrderHandler>();
}
