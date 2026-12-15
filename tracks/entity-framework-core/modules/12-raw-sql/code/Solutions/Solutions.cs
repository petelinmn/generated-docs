// Solutions to the exercises of module entity-framework-core/12-raw-sql.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: products with at least the given stock via FromSql, safely parameterized, sorted by name.
    public static string[] WithStockAtLeast(ShopDatabase db, int stock)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {stock}").OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // Exercise 2: a report of order counts per customer through SqlQuery into a DTO.
    public static (string, int)[] OrdersPerCustomer(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.SqlQuery<CustomerOrders>($"""
            SELECT c.Name AS Name, COUNT(o.Id) AS Orders
            FROM Customers c LEFT JOIN Orders o ON o.CustomerId = c.Id
            GROUP BY c.Name ORDER BY c.Name
            """).AsEnumerable().Select(r => (r.Name, r.Orders)).ToArray();
    }

    // Exercise 3: restock all products with zero stock using ExecuteSql; return the number of rows.
    public static int Restock(ShopDatabase db, int amount)
    {
        using ShopContext context = db.CreateContext();
        return context.Database.ExecuteSql($"UPDATE Products SET Stock = {amount} WHERE Stock = 0");
    }

    // Exercise 4: reject an unknown sort column instead of concatenating it into SQL.
    public static string FirstBy(ShopDatabase db, string column) => SqlQueryExamples.SafeOrder(db, column);
}

public record CustomerOrders(string Name, int Orders);
