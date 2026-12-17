using System.Security.Claims;

namespace Review.Orders;

public sealed record Order(int Id, string Owner, decimal Total);

public sealed class OrderStore(IEnumerable<Order> orders)
{
    private readonly List<Order> _orders = orders.ToList();

    public IReadOnlyList<Order> All() => _orders;

    public Order? Find(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public bool Remove(int id) => _orders.RemoveAll(o => o.Id == id) > 0;
}

public static class OrdersApi
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app, OrderStore store)
    {
        var group = app.MapGroup("/orders");

        group.MapGet("/", () => store.All());

        group.MapGet("/{id:int}", (int id) =>
            store.Find(id) is { } order ? Results.Ok(order) : Results.NotFound())
            .RequireAuthorization();

        group.MapDelete("/{id:int}", (int id, ClaimsPrincipal user) =>
            user.IsInRole("admin") && store.Remove(id) ? Results.NoContent() : Results.Forbid());

        return app;
    }
}
