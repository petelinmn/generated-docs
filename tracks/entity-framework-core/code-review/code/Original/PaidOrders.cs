using Microsoft.EntityFrameworkCore;

namespace Review.PaidOrders;

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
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
    public static List<OrderRow> PaidOrdersOver(ShopDb db, long minTotal)
    {
        var rows = new List<OrderRow>();
        foreach (var order in db.Orders.ToList())
        {
            if (order.Paid && order.TotalCents >= minTotal)
            {
                var customer = db.Customers.Find(order.CustomerId)!;
                rows.Add(new OrderRow(order.Id, customer.Name, order.TotalCents));
            }
        }
        return rows.OrderByDescending(r => r.TotalCents).ToList();
    }
}
