using Examples;
using Solutions;

namespace Tests;

public class Ex02_QueriesTests
{
    [Fact]
    public void CheapInStock_FiltersAndSorts()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Cards", "Puzzle", "Robot"], Queries.CheapInStock(context, 25m));
    }

    [Fact]
    public void CheapInStockSql_UsesAParameter()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        string sql = Queries.CheapInStockSql(context, 25m);

        Assert.Contains("@maxPrice", sql);
        Assert.Contains("ORDER BY", sql);
    }

    [Fact]
    public void Cards_JoinsTheCategory()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        List<ProductCard> cards = Queries.Cards(context);

        Assert.Equal(new ProductCard("C# in Depth", 45m, "Books"), cards[0]);
        Assert.Contains("JOIN \"Categories\"", Queries.CardsSql(context));
    }

    [Fact]
    public void Terminals_ReturnExpectedValues()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(("Cards", "Chess", true, 4), Queries.Terminals(context));
    }

    [Fact]
    public void SingleOrDefault_ThrowsForManyRows()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal((null, "InvalidOperationException"), Queries.SingleOrDefaultBehaviour(context));
    }
}

public class Ex03_DeferredTests
{
    [Fact]
    public void BuildingSendsNothingEnumeratingSendsOneEach()
    {
        using var db = new ShopDatabase();

        Assert.Equal((0, 1, 2), Deferred.Counts(db));
    }

    [Fact]
    public void Closure_CapturesTheVariable()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal((5, 2), Deferred.ClosureCapturesVariable(context));
    }

    [Fact]
    public void FilterAfterToList_LoadsEverything()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal((6, 4), Deferred.FilterAfterToList(context));
    }
}

public class Ex04_TranslationTests
{
    [Fact]
    public void UntranslatableMethod_Throws()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal("could not be translated", Translation.UntranslatableMethod(context));
    }

    [Fact]
    public void AsEnumerable_SwitchesToMemory()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Chess"], Translation.TranslatedThenInMemory(context));
    }

    [Fact]
    public void Contains_BecomesIn()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Contains(" IN (", Translation.ContainsSql(context));
    }

    [Fact]
    public void Like_FindsByPattern()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["C# in Depth", "Cards", "Chess"], Translation.Like(context));
    }

    [Fact]
    public void Search_ComposesOptionalFilters()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        List<string> names = Translation.Search(context, "s", 30m, null).Select(p => p.Name).ToList();

        Assert.Equal(["Chess", "Cards"], names);
    }

    [Fact]
    public void Page_IsStable()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Cards", "Puzzle"], Translation.Page(context, 1, 2));
        Assert.Equal(["Robot", "Chess"], Translation.Page(context, 2, 2));
    }
}

public class Ex05_GroupingTests
{
    [Fact]
    public void ByCategory_GroupsInTheDatabase()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(
            [new CategoryStat("Books", 2, 50m), new CategoryStat("Games", 2, 30m), new CategoryStat("Toys", 2, 25m)],
            Grouping.ByCategory(context));
        Assert.Contains("GROUP BY", Grouping.ByCategorySql(context));
    }

    [Fact]
    public void OrderTotals_SumRelatedRows()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal([(1, 69m), (2, 25m), (3, 50m), (4, 50m), (5, 90m)], Grouping.OrderTotals(context));
    }

    [Fact]
    public void Having_FiltersGroups()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["London"], Grouping.CitiesWithMoreThanOneOrder(context).Where(c => c == "London"));
    }
}

public class SolutionTests
{
    [Fact]
    public void TopPerCategory_ReturnsMostExpensive()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Books: EF Core in Action", "Games: Chess", "Toys: Robot"], Exercises.TopPerCategory(context));
    }

    [Fact]
    public void Page_Generic()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Cards", "Puzzle"], Exercises.Page(context.Products.OrderBy(p => p.Price), 1, 2).Select(p => p.Name));
    }

    [Fact]
    public void BuyersOfCategory_NoDuplicates()
    {
        using var db = new ShopDatabase();
        using ShopContext context = db.CreateContext();

        Assert.Equal(["Ada", "Grace", "Linus"], Exercises.BuyersOfCategory(context, "Books"));
        Assert.Equal(["Ada"], Exercises.BuyersOfCategory(context, "Toys"));
    }

    [Fact]
    public void OrdersWithCustomer_IsOneCommand()
    {
        using var db = new ShopDatabase();

        (List<string> rows, int commands) = Exercises.OrdersWithCustomer(db);

        Assert.Equal(5, rows.Count);
        Assert.Equal(1, commands);
    }
}
