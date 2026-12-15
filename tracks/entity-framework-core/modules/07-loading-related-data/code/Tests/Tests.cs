using Examples;
using Solutions;

namespace Tests;

public class Ex02_IncludeTests
{
    [Fact]
    public void Include_OneCommand()
    {
        using var db = new ShopDatabase();
        Assert.Equal((2, 1), IncludeExamples.IncludeOrders(db));
    }

    [Fact]
    public void ThenInclude_OneCommand()
    {
        using var db = new ShopDatabase();
        Assert.Equal((3, 1), IncludeExamples.ThenIncludeLines(db));
    }

    [Fact]
    public void ProductsWithCategory()
    {
        using var db = new ShopDatabase();
        Assert.Equal(["Books", "Toys", "Games"], IncludeExamples.ProductsWithCategory(db));
    }

    [Fact]
    public void IncludeAfterSelect_IsIgnored()
    {
        using var db = new ShopDatabase();
        Assert.True(IncludeExamples.IncludeIgnoredAfterSelect(db));
    }

    [Fact]
    public void Fixup_AcrossQueries()
    {
        using var db = new ShopDatabase();
        Assert.Equal(2, IncludeExamples.FixupAcrossQueries(db));
    }
}

public class Ex03_ExplicitTests
{
    [Fact]
    public void LoadCollection()
    {
        using var db = new ShopDatabase();
        Assert.Equal((false, true, 2), ExplicitLoading.LoadCollection(db));
    }

    [Fact]
    public void LoadReference()
    {
        using var db = new ShopDatabase();
        Assert.Equal("Toys", ExplicitLoading.LoadReference(db));
    }

    [Fact]
    public void QueryTheCollection_CountsWithoutLoading()
    {
        using var db = new ShopDatabase();
        Assert.Equal((1, 0), ExplicitLoading.QueryTheCollection(db));
    }
}

public class Ex04_SplitTests
{
    [Fact]
    public void Single_OneCommand()
    {
        using var db = new ShopDatabase();
        Assert.Equal((1, 5), SplitExamples.SingleQuery(db));
    }

    [Fact]
    public void Split_ThreeCommands()
    {
        using var db = new ShopDatabase();
        Assert.Equal((3, 5), SplitExamples.SplitQuery(db));
    }

    [Fact]
    public void NPlusOne_OnePlusN()
    {
        using var db = new ShopDatabase();
        (int commands, int[] counts) = SplitExamples.NPlusOne(db);
        Assert.Equal(4, commands);
        Assert.Equal([2, 2, 1], counts);
    }

    [Fact]
    public void Aggregated_OneCommand()
    {
        using var db = new ShopDatabase();
        (int commands, int[] counts) = SplitExamples.Aggregated(db);
        Assert.Equal(1, commands);
        Assert.Equal([2, 2, 1], counts);
    }
}

public class Ex05_LazyAndAutoTests
{
    [Fact]
    public void LazyLoop_SendsAQueryPerDepartment()
    {
        (int commands, int[] sizes) = LazyAndAuto.LazyLoop();
        Assert.Equal(3, commands);
        Assert.Equal([2, 1], sizes);
    }

    [Fact]
    public void NoLazy_SeesEmptyCollections()
    {
        (int commands, int[] sizes) = LazyAndAuto.NoLazyLoop();
        Assert.Equal(1, commands);
        Assert.Equal([0], sizes);
    }

    [Fact]
    public void AutoInclude_AndIgnore()
    {
        Assert.Equal(("Toys", null), LazyAndAuto.AutoInclude());
    }
}

public class SolutionTests
{
    [Fact]
    public void Exercise1()
    {
        using var db = new ShopDatabase();
        (string[] products, int commands) = Exercises.ProductsOfCustomer(db, "Ada");
        Assert.Equal(["C# in Depth", "Puzzle", "Robot"], products);
        Assert.Equal(1, commands);
    }

    [Fact]
    public void Exercise2() => Assert.Equal(2, Exercises.NotNewOrders(new ShopDatabase()));

    [Fact]
    public void Exercise3()
    {
        (int[] counts, int commands) = Exercises.OrderCounts(new ShopDatabase());
        Assert.Equal([2, 2, 1], counts);
        Assert.Equal(1, commands);
    }

    [Fact]
    public void Exercise4() => Assert.Equal((2, true), Exercises.ExplicitLines(new ShopDatabase()));
}
