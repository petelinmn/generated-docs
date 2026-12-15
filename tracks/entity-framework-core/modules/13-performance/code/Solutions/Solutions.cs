// Solutions to the exercises of module entity-framework-core/13-performance.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: names and prices for a price list with a projection; return the column list of the SQL.
    public static string PriceListColumns(ShopDatabase db) => Analyze.ColumnsRead(db).projection;

    // Exercise 2: the compiled query: names of products with stock above a number, sorted.
    public static string[] StockAbove(ShopDatabase db, int stock)
    {
        using ShopContext context = db.CreateContext();
        return StockQuery(context, stock).ToArray();
    }

    static readonly Func<ShopContext, int, IEnumerable<string>> StockQuery =
        EF.CompileQuery((ShopContext c, int stock) => c.Products.Where(p => p.Stock > stock).OrderBy(p => p.Name).Select(p => p.Name));

    // Exercise 3: page through products by key, two per page, starting after a given id.
    public static string[] NextPage(ShopDatabase db, int afterId)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.Where(p => p.Id > afterId).OrderBy(p => p.Id).Take(2).Select(p => p.Name).ToArray();
    }

    // Exercise 4: the number of compilations for a loop with a variable and for three literal constants.
    public static (int variable, int constants) CompilationCounts(ShopDatabase db) =>
        (QueryCache.ParameterizedCompilesOnce(db), QueryCache.ConstantsCompileEachTime(db));
}
