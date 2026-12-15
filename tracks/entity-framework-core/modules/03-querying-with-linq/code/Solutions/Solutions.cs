// Solutions to the exercises of module entity-framework-core/03-querying-with-linq.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: the most expensive product of every category, as "Category: Product", ordered by category.
    public static List<string> TopPerCategory(ShopContext context) =>
        context.Categories
            .OrderBy(c => c.Name)
            .Select(c => c.Name + ": " + c.Products.OrderByDescending(p => p.Price).Select(p => p.Name).First())
            .ToList();

    // Exercise 2: a reusable paging helper over any ordered query.
    public static List<T> Page<T>(IOrderedQueryable<T> query, int page, int size) =>
        query.Skip((page - 1) * size).Take(size).ToList();

    // Exercise 3: customers who ordered a product of a given category, without duplicates.
    public static List<string> BuyersOfCategory(ShopContext context, string category) =>
        context.Customers
            .Where(c => c.Orders.Any(o => o.Lines.Any(l => l.Product!.Category!.Name == category)))
            .OrderBy(c => c.Name)
            .Select(c => c.Name)
            .ToList();

    // Exercise 4: how many SQL commands does listing every order with the customer name cost?
    // The projection keeps it to one; looping over orders and loading customers one by one would cost N+1.
    public static (List<string> rows, int commands) OrdersWithCustomer(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        List<string> rows = context.Orders
            .OrderBy(o => o.Id)
            .Select(o => o.Customer!.Name + " #" + o.Id)
            .ToList();
        return (rows, commands);
    }
}
