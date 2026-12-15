// Shared model for the examples: a small shop (categories, products, customers, orders) in in-memory SQLite.
// Module: entity-framework-core (shared shop model)
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? City { get; set; }

    public List<Order> Orders { get; set; } = [];
}

public enum OrderStatus
{
    New = 0,
    Paid = 1,
    Shipped = 2,
}

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime PlacedAt { get; set; }

    public OrderStatus Status { get; set; }

    public List<OrderLine> Lines { get; set; } = [];
}

public class OrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
}

// One open connection keeps the in-memory database alive; every test creates its own.
public sealed class ShopDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public SqliteConnection Connection => _connection;

    public ShopDatabase()
    {
        _connection.Open();
        using ShopContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public ShopContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<ShopContext> builder = new DbContextOptionsBuilder<ShopContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new ShopContext(builder.Options);
    }

    static void Seed(ShopContext context)
    {
        var books = new Category { Name = "Books" };
        var toys = new Category { Name = "Toys" };
        var games = new Category { Name = "Games" };
        context.Categories.AddRange(books, toys, games);

        Product[] products =
        [
            new() { Name = "C# in Depth", Price = 45m, Stock = 10, Category = books },
            new() { Name = "EF Core in Action", Price = 50m, Stock = 0, Category = books },
            new() { Name = "Robot", Price = 25m, Stock = 7, Category = toys },
            new() { Name = "Puzzle", Price = 12m, Stock = 30, Category = toys },
            new() { Name = "Chess", Price = 30m, Stock = 5, Category = games },
            new() { Name = "Cards", Price = 5m, Stock = 100, Category = games },
        ];
        context.Products.AddRange(products);

        var ada = new Customer { Name = "Ada", City = "London" };
        var linus = new Customer { Name = "Linus", City = "Helsinki" };
        var grace = new Customer { Name = "Grace" };
        context.Customers.AddRange(ada, linus, grace);

        Order O(Customer c, int day, OrderStatus s, params (Product p, int q)[] lines) => new()
        {
            Customer = c,
            PlacedAt = new DateTime(2026, 1, day, 0, 0, 0, DateTimeKind.Utc),
            Status = s,
            Lines = lines.Select(l => new OrderLine { Product = l.p, Quantity = l.q, UnitPrice = l.p.Price }).ToList(),
        };

        context.Orders.AddRange(
            O(ada, 1, OrderStatus.Shipped, (products[0], 1), (products[3], 2)),
            O(ada, 5, OrderStatus.Paid, (products[2], 1)),
            O(linus, 3, OrderStatus.New, (products[4], 1), (products[5], 4)),
            O(linus, 9, OrderStatus.Shipped, (products[1], 1)),
            O(grace, 7, OrderStatus.Paid, (products[0], 2)));
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
