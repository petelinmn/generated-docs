using Microsoft.EntityFrameworkCore;

namespace Review.PaidOrders.Fixed;

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public long TotalCents { get; set; }
    public bool Paid { get; set; }
}

public sealed record OrderRow(int OrderId, string Customer, long TotalCents);

public sealed class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public static class Reports
{
    public static List<OrderRow> PaidOrdersOver(ShopDb db, long minTotal) =>
        db.Orders
            .Where(o => o.Paid && o.TotalCents >= minTotal)
            .OrderByDescending(o => o.TotalCents)
            .Select(o => new OrderRow(o.Id, o.Customer.Name, o.TotalCents))
            .ToList();
}
