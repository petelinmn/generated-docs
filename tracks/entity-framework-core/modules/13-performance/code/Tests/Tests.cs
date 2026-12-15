using Examples;
using Solutions;

namespace Tests;

public class Ex02_AnalyzeTests
{
    [Fact]
    public void QueryString() => Assert.Contains("WHERE \"p\".\"Stock\" > @min", Analyze.QueryString(new ShopDatabase()));

    [Fact]
    public void ColumnsRead() => Assert.Equal(("Id, CategoryId, Name, Price, Stock", "Name, Price"), Analyze.ColumnsRead(new ShopDatabase()));

    [Fact]
    public void TrackerFootprint() => Assert.Equal((6, 0), Analyze.TrackerFootprint(new ShopDatabase()));

    [Fact]
    public void RoundTrips() => Assert.Equal((6, 1), Analyze.RoundTrips(new ShopDatabase()));
}

public class Ex03_CompiledTests
{
    [Fact]
    public void ParameterizedCompilesOnce() => Assert.Equal(1, QueryCache.ParameterizedCompilesOnce(new ShopDatabase()));

    [Fact]
    public void ConstantsCompileEachTime() => Assert.Equal(3, QueryCache.ConstantsCompileEachTime(new ShopDatabase()));

    [Fact]
    public void CacheIsShared() => Assert.Equal((1, 0), QueryCache.CacheIsSharedAcrossContexts(new ShopDatabase()));

    [Fact]
    public void Compiled()
    {
        (string? name, string[] names) = QueryCache.Compiled(new ShopDatabase());
        Assert.Equal("Robot", name);
        Assert.Equal(["C# in Depth", "EF Core in Action"], names);
    }

    [Fact]
    public void CompiledMissing() => Assert.Null(QueryCache.CompiledMissing(new ShopDatabase()));
}

public class Ex04_PoolingPagingTests
{
    [Fact]
    public void Pooling() => Assert.Equal((true, 0), PoolingAndPaging.Pooling(new ShopDatabase()));

    [Fact]
    public void OffsetSql() => Assert.Contains("LIMIT @p1 OFFSET @p", PoolingAndPaging.OffsetSql(new ShopDatabase()));

    [Fact]
    public void Keyset()
    {
        (string sql, string[] page) = PoolingAndPaging.Keyset(new ShopDatabase());
        Assert.Contains("\"p\".\"Id\" > @lastId", sql);
        Assert.Equal(["Puzzle", "Chess"], page);
    }

    [Fact]
    public void QueryPlans()
    {
        (string withIndex, string withoutIndex) = PoolingAndPaging.QueryPlans();
        Assert.Equal("SEARCH Products USING INDEX IX_Products_Name (Name=?)", withIndex);
        Assert.Equal("SCAN Products", withoutIndex);
    }
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal("Name, Price", Exercises.PriceListColumns(new ShopDatabase()));

    [Fact]
    public void Exercise2() => Assert.Equal(["C# in Depth", "Cards", "Puzzle", "Robot"], Exercises.StockAbove(new ShopDatabase(), 5));

    [Fact]
    public void Exercise3() => Assert.Equal(["Chess", "Cards"], Exercises.NextPage(new ShopDatabase(), 4));

    [Fact]
    public void Exercise4() => Assert.Equal((1, 3), Exercises.CompilationCounts(new ShopDatabase()));
}
