// Solutions to the exercises of module entity-framework-core/04-saving-data.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: add a customer with two orders in a single SaveChanges and return the generated keys.
    public static (int customerId, int[] orderIds) CustomerWithOrders(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var customer = new Customer
        {
            Name = "Alan",
            Orders =
            [
                new Order { PlacedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Order { PlacedAt = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc) },
            ],
        };
        context.Customers.Add(customer);
        context.SaveChanges();
        return (customer.Id, customer.Orders.Select(o => o.Id).ToArray());
    }

    // Exercise 2: change only the stock of a product that came from outside, without loading it first.
    public static List<string> ChangeStockOnly(ShopDatabase db, int productId, int newStock)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        var stub = new Product { Id = productId, Name = "", CategoryId = 0 };
        context.Products.Attach(stub);
        stub.Stock = newStock;
        context.Entry(stub).Property(p => p.Stock).IsModified = true;
        context.SaveChanges();
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // Exercise 3: apply a discount to a category with one command and report how many rows changed.
    public static (int changed, decimal robotPrice) Discount(ShopDatabase db, string category, decimal percent)
    {
        using ShopContext context = db.CreateContext();
        int changed = context.Products
            .Where(p => p.Category!.Name == category)
            .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price * (1 - percent / 100m)));
        return (changed, context.Products.Single(p => p.Name == "Robot").Price);
    }

    // Exercise 4: save two products so that a failure of the second leaves nothing in the database.
    public static (bool saved, int count) AllOrNothing(ShopDatabase db, int secondCategoryId)
    {
        using ShopContext context = db.CreateContext();
        context.Products.Add(new Product { Name = "First", Price = 1m, CategoryId = 1 });
        context.Products.Add(new Product { Name = "Second", Price = 1m, CategoryId = secondCategoryId });
        bool saved;
        try
        {
            context.SaveChanges();
            saved = true;
        }
        catch (DbUpdateException)
        {
            saved = false;
        }

        using ShopContext fresh = db.CreateContext();
        return (saved, fresh.Products.Count());
    }
}
