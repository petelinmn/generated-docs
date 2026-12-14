using Microsoft.EntityFrameworkCore;

namespace Shop.Search;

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
        var orders = await db.Orders
            .FromSqlRaw($"SELECT * FROM Orders WHERE Number LIKE '{prefix}%'")
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var result = new List<OrderItem>();

        foreach (var order in orders)
        {
            var customer = await db.Customers.FirstAsync(c => c.Id == order.CustomerId, ct);

            if (customer.TenantId == tenantId)
            {
                result.Add(new OrderItem(order.Number, customer.Name));
            }
        }

        return result;
    }
}
