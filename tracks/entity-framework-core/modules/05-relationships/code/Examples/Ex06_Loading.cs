// Example: reading both sides of a relationship with Include and filtered Include.
// Module: entity-framework-core/05-relationships (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex06"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class RelationQueries
{
    // Without Include the navigation is simply empty: EF Core does not lazy-load by default.
    public static (int withoutInclude, int withInclude) IncludeMatters(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        int without = context.Customers.Single(c => c.Name == "Ada").Orders.Count;
        using ShopContext second = db.CreateContext();
        int with = second.Customers.Include(c => c.Orders).Single(c => c.Name == "Ada").Orders.Count;
        return (without, with);
    }

    // Filtering what is included: only paid or shipped orders are loaded into the collection.
    public static int FilteredInclude(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Customers
            .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
            .Single(c => c.Name == "Linus")
            .Orders.Count;
    }

    // A required navigation uses INNER JOIN, an optional one LEFT JOIN: employees without a manager are still returned.
    public static string[] OptionalNavigationKeepsRows(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        return context.Employees
            .OrderBy(e => e.Name)
            .Select(e => e.Name + ":" + (e.Manager == null ? "-" : e.Manager.Name))
            .ToArray();
    }

    // One-to-one: the profile is a regular navigation; authors without one are fine.
    public static string?[] Profiles(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        return context.Authors.OrderBy(a => a.Name).Select(a => a.Profile == null ? null : a.Profile.Bio).ToArray();
    }
}
