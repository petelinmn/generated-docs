// Example: why IQueryable takes expression trees, and how to build one by hand.
// Module: entity-framework-core/15-internals (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Expressions
{
    // A lambda is code (Func) or data (Expression<Func>). EF Core needs the data.
    public static (string delegateType, string expressionBody) Lambdas()
    {
        Func<Product, bool> func = p => p.Stock > 5;
        Expression<Func<Product, bool>> expression = p => p.Stock > 5;
        return (func.GetType().Name, expression.Body.ToString());
    }

    // The same filter as Func runs in memory after loading the whole table; as Expression it becomes SQL.
    public static (int rowsLoadedWithFunc, int rowsLoadedWithExpression) WhereTranslation(ShopDatabase db)
    {
        int Loaded(Func<ShopContext, IEnumerable<Product>> query)
        {
            int n = 0;
            using ShopContext c = db.CreateContext();
            // The tracker holds everything that was materialized.
            _ = query(c).ToList();
            n = c.ChangeTracker.Entries().Count();
            return n;
        }

        Func<Product, bool> func = p => p.Stock > 5;
        return (Loaded(c => c.Products.AsEnumerable().Where(func)), Loaded(c => c.Products.Where(p => p.Stock > 5)));
    }

    // Building a predicate at run time: p => p.<property> > value.
    public static IQueryable<Product> FilterBy(IQueryable<Product> source, string property, int value)
    {
        ParameterExpression p = Expression.Parameter(typeof(Product), "p");
        Expression body = Expression.GreaterThan(Expression.Property(p, property), Expression.Constant(value));
        return source.Where(Expression.Lambda<Func<Product, bool>>(body, p));
    }

    // A method EF Core cannot translate is an error at run time, not at compile time.
    public static bool UntranslatableFails(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        try
        {
            _ = c.Products.Where(p => Local(p.Name)).ToList();
            return false;
        }
        catch (InvalidOperationException e)
        {
            return e.Message.Contains("could not be translated");
        }
    }

    static bool Local(string name) => name.Length > 3;
}
