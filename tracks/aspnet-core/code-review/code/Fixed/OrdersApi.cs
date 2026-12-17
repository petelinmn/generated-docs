using System.Security.Claims;

namespace Review.Orders.Fixed;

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
    public const string AdminRole = "Admin";

    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app, OrderStore store)
    {
        var group = app.MapGroup("/orders").RequireAuthorization();

        group.MapGet("/", (ClaimsPrincipal user) =>
            store.All().Where(o => CanSee(user, o)).ToList());

        group.MapGet("/{id:int}", (int id, ClaimsPrincipal user) =>
            store.Find(id) is { } order && CanSee(user, order) ? Results.Ok(order) : Results.NotFound());

        group.MapDelete("/{id:int}", (int id) =>
            store.Remove(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization(policy => policy.RequireRole(AdminRole));

        return app;
    }

    private static bool CanSee(ClaimsPrincipal user, Order order) =>
        user.IsInRole(AdminRole) || order.Owner == user.Identity?.Name;
}
