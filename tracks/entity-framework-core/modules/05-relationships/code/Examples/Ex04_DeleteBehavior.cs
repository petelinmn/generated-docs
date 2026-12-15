// Example: what happens to dependents when the principal is deleted.
// Module: entity-framework-core/05-relationships (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class DeleteBehaviors
{
    // Shop: Order -> Customer is required, so the default is Cascade and the orders (and their lines) are deleted too.
    public static (int customers, int orders, int lines) CascadeInShop(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Include(c => c.Orders).Single(c => c.Name == "Ada");
        context.Customers.Remove(ada);
        context.SaveChanges();
        return (context.Customers.Count(), context.Orders.Count(), context.OrderLines.Count());
    }

    // Library: Book -> Author is Restrict, so deleting the author fails and nothing changes.
    public static (string exception, int authors) RestrictBlocksDelete(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Single(a => a.Name == "Jon");
        context.Authors.Remove(jon);
        string name;
        try
        {
            context.SaveChanges();
            name = "none";
        }
        catch (DbUpdateException)
        {
            name = nameof(DbUpdateException);
        }

        using LibraryContext fresh = db.CreateContext();
        return (name, fresh.Authors.Count());
    }

    // Library: Employee -> Manager is SetNull, so the reports survive without a manager.
    public static (int employees, int withoutManager) SetNullOnManagerDelete(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Employee boss = context.Employees.Include(e => e.Reports).Single(e => e.Name == "Boss");
        context.Employees.Remove(boss);
        context.SaveChanges();
        return (context.Employees.Count(), context.Employees.Count(e => e.ManagerId == null));
    }

    // Cascade only affects what is tracked when the database does not do it: here the dependents are NOT loaded.
    public static int CascadeWithoutLoadingDependents(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer linus = context.Customers.Single(c => c.Name == "Linus");
        context.Customers.Remove(linus);
        context.SaveChanges();
        return context.Orders.Count(o => o.CustomerId == linus.Id);
    }
}
