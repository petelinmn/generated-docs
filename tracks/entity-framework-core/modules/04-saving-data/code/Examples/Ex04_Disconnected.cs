// Example: saving objects that came from outside (a request, a message) — Attach, Update and selective updates.
// Module: entity-framework-core/04-saving-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Disconnected
{
    // Update marks every property as modified: the UPDATE sets all columns, including unchanged ones.
    public static List<string> WholeObjectUpdate(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        context.Products.Update(new Product { Id = 3, Name = "Robot", Price = 26m, Stock = 7, CategoryId = 2 });
        context.SaveChanges();
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // Attach + IsModified touches only the chosen column.
    public static List<string> SingleColumnUpdate(ShopDatabase db)
    {
        var log = new List<string>();
        using ShopContext context = db.CreateContext(log.Add);
        var stub = new Product { Id = 3, Name = "Robot", CategoryId = 2 };
        context.Products.Attach(stub);
        stub.Price = 26m;
        context.Entry(stub).Property(p => p.Price).IsModified = true;
        context.SaveChanges();
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // Update decides by the key: a default key means a new row, otherwise an existing one.
    public static (EntityState withKey, EntityState withoutKey) UpdateChoosesByKey(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var existing = new Product { Id = 3, Name = "Robot" };
        var created = new Product { Name = "New" };
        context.Products.Update(existing);
        context.Products.Update(created);
        return (context.Entry(existing).State, context.Entry(created).State);
    }

    // TrackGraph-style helper: apply a state to every entity of a graph by a rule.
    public static List<EntityState> TrackGraphByKey(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var order = new Order { Id = 1, CustomerId = 1, Lines = [new OrderLine { Id = 1, OrderId = 1, ProductId = 1 }, new OrderLine { ProductId = 4 }] };
        context.ChangeTracker.TrackGraph(order, node =>
            node.Entry.State = node.Entry.IsKeySet ? EntityState.Unchanged : EntityState.Added);
        return [context.Entry(order).State, ..order.Lines.Select(l => context.Entry(l).State)];
    }
}
