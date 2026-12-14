// Fixed version of task 09. Tests: dotnet test --filter "FullyQualifiedName~SearchTests"
using Microsoft.EntityFrameworkCore;

namespace Shop.Search.Fixed;

public class Customer
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Number { get; set; } = "";
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public sealed record OrderItem(string Number, string CustomerName);

public sealed class OrderSearch(ShopContext db)
{
    public async Task<List<OrderItem>> FindAsync(
        int tenantId, string prefix, int page, int pageSize, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);

        // LINQ sends the value as a parameter; one query does the filtering, then the paging.
        return await db.Orders
            .Where(o => o.Customer.TenantId == tenantId && o.Number.StartsWith(prefix))
            .OrderBy(o => o.Number)
            .ThenBy(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderItem(o.Number, o.Customer.Name))
            .ToListAsync(ct);
    }
}
