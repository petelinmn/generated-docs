using Examples;
using Solutions;

namespace Tests;

public class Ex02_FromSqlTests
{
    [Fact]
    public void Interpolated()
    {
        using var db = new ShopDatabase();
        (string[] names, string sql) = FromSqlExamples.Interpolated(db);
        Assert.Equal(["C# in Depth", "Cards", "Puzzle", "Robot"], names);
        Assert.Contains("FROM ( SELECT * FROM Products WHERE Stock >= @p0 ) AS \"e\" ORDER BY \"e\".\"Name\"", sql);
    }

    [Fact]
    public void DecimalAsText()
    {
        (string[] raw, string[] linq) = FromSqlExamples.DecimalComparesAsText(new ShopDatabase());
        Assert.Equal(["C# in Depth", "Cards", "Chess", "EF Core in Action"], raw);
        Assert.Equal(["C# in Depth", "Chess", "EF Core in Action"], linq);
    }

    [Fact]
    public void Composed() => Assert.Contains("FROM ( SELECT * FROM Products ) AS \"e\" WHERE \"e\".\"Stock\" > 0 ORDER BY \"e\".\"Price\"", FromSqlExamples.Composed(new ShopDatabase()));

    [Fact]
    public void WithInclude() => Assert.Equal(2, FromSqlExamples.WithInclude(new ShopDatabase()));

    [Fact]
    public void Injection() => Assert.Equal((6, 0), FromSqlExamples.Injection(new ShopDatabase()));

    [Fact]
    public void RawWithParameter() => Assert.Equal(["C# in Depth", "EF Core in Action"], FromSqlExamples.RawWithParameter(new ShopDatabase()));

    [Fact]
    public void MissingColumn() => Assert.Equal("InvalidOperationException", FromSqlExamples.MissingColumn(new ShopDatabase()));
}

public class Ex03_SqlQueryTests
{
    [Fact]
    public void Scalars() => Assert.Equal([10, 0, 7, 30, 5, 100], SqlQueryExamples.Scalars(new ShopDatabase()));

    [Fact]
    public void Dto()
    {
        CategoryTotal[] rows = SqlQueryExamples.Dto(new ShopDatabase());
        Assert.Equal(["Books", "Games", "Toys"], rows.Select(r => r.Category));
        Assert.Equal([450m, 650m, 535m], rows.Select(r => r.Total));
    }

    [Fact]
    public void DtoComposed() => Assert.Equal(["Books", "Games"], SqlQueryExamples.DtoComposed(new ShopDatabase()));

    [Fact]
    public void ExecuteSqlVsTracker() => Assert.Equal((2, 25m, 26m), SqlQueryExamples.ExecuteSqlVsTracker(new ShopDatabase()));

    [Fact]
    public void SafeOrder()
    {
        var db = new ShopDatabase();
        Assert.Equal("EF Core in Action", SqlQueryExamples.SafeOrder(db, "Stock"));
        Assert.Throws<ArgumentException>(() => SqlQueryExamples.SafeOrder(db, "Price; DROP TABLE Products"));
    }
}

public class Ex04_ViewsFunctionsTests
{
    [Fact]
    public void ViewRows() => Assert.Equal([("Books", 7), ("Toys", 5)], ViewsAndFunctions.ViewRows());

    [Fact]
    public void AddToView() => Assert.Equal("InvalidOperationException", ViewsAndFunctions.AddToView());

    [Fact]
    public void DbFunction() => Assert.Equal(["A", "B", "C"], ViewsAndFunctions.DbFunction());

    [Fact]
    public void Like() => Assert.Equal(["Toys"], ViewsAndFunctions.LikeFunction());
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal(["C# in Depth", "Cards", "Chess", "Puzzle", "Robot"], Exercises.WithStockAtLeast(new ShopDatabase(), 5));

    [Fact]
    public void Exercise2() => Assert.Equal([("Ada", 2), ("Grace", 1), ("Linus", 2)], Exercises.OrdersPerCustomer(new ShopDatabase()));

    [Fact]
    public void Exercise3() => Assert.Equal(1, Exercises.Restock(new ShopDatabase(), 9));

    [Fact]
    public void Exercise4()
    {
        var db = new ShopDatabase();
        Assert.Equal("EF Core in Action", Exercises.FirstBy(db, "Stock"));
        Assert.Throws<ArgumentException>(() => Exercises.FirstBy(db, "1; --"));
    }
}
