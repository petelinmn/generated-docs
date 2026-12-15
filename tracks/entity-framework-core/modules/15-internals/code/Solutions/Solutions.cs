// Solutions to the exercises of module entity-framework-core/15-internals.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: names of products with Stock greater than a value, the property chosen at run time.
    public static string[] Dynamic(ShopDatabase db, string property, int value)
    {
        using ShopContext c = db.CreateContext();
        return Expressions.FilterBy(c.Products, property, value).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // Exercise 2: the table name and column list of the Order entity.
    public static (string table, string[] columns) OrderTable(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        var entity = c.Model.FindEntityType(typeof(Order))!;
        return (entity.GetTableName()!, entity.GetProperties().Select(p => p.Name).ToArray());
    }

    // Exercise 3: how many commands does building and executing a query send?
    public static (int afterBuild, int afterToList) Commands(ShopDatabase db) => Internals.Deferred(db);

    // Exercise 4: the original and the current price after an edit.
    public static (decimal original, decimal current) PriceEdit(ShopDatabase db) => Internals.Snapshot(db);
}
