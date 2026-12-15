using Examples;
using Solutions;

namespace Tests;

public class Ex02_ExpressionsTests
{
    [Fact]
    public void Lambdas()
    {
        (string delegateType, string body) = Expressions.Lambdas();
        Assert.StartsWith("Func", delegateType);
        Assert.Equal("(p.Stock > 5)", body);
    }

    [Fact]
    public void WhereTranslation() => Assert.Equal((6, 4), Expressions.WhereTranslation(new ShopDatabase()));

    [Fact]
    public void FilterBy()
    {
        using var db = new ShopDatabase();
        using ShopContext c = db.CreateContext();
        Assert.Equal(["C# in Depth", "Robot", "Puzzle", "Cards"], Expressions.FilterBy(c.Products, "Stock", 5).Select(p => p.Name).ToArray());
    }

    [Fact]
    public void UntranslatableFails() => Assert.True(Expressions.UntranslatableFails(new ShopDatabase()));
}

public class Ex03_ModelTests
{
    [Fact]
    public void Product()
    {
        (string table, string key, string[] props) = ModelInspection.Product(new ShopDatabase());
        Assert.Equal("Products", table);
        Assert.Equal("Id", key);
        Assert.Equal(["Id:Int32", "CategoryId:Int32", "Name:String", "Price:Decimal", "Stock:Int32"], props);
    }

    [Fact]
    public void ForeignKeys()
    {
        (string[] fks, string behavior) = ModelInspection.ForeignKeys(new ShopDatabase());
        Assert.Equal(["CategoryId->Category"], fks);
        Assert.Equal("Cascade", behavior);
    }

    [Fact]
    public void EntityTypes() => Assert.Equal(["Category", "Customer", "Order", "OrderLine", "Product"], ModelInspection.EntityTypes(new ShopDatabase()));

    [Fact]
    public void ModelIsShared() => Assert.True(ModelInspection.ModelIsShared(new ShopDatabase()));

    [Fact]
    public void Services() => Assert.Equal((true, true), ModelInspection.Services(new ShopDatabase()));
}

public class Ex04_InternalsTests
{
    [Fact]
    public void DetectChangesIsLazy() => Assert.Equal((Microsoft.EntityFrameworkCore.EntityState.Unchanged, Microsoft.EntityFrameworkCore.EntityState.Modified), Internals.DetectChangesIsLazy(new ShopDatabase()));

    [Fact]
    public void Snapshot() => Assert.Equal((25m, 99m), Internals.Snapshot(new ShopDatabase()));

    [Fact]
    public void QueryEvents() => Assert.Equal(["ReaderExecuting", "ReaderExecuted"], Internals.QueryEvents(new ShopDatabase()));

    [Fact]
    public void Deferred() => Assert.Equal((0, 1), Internals.Deferred(new ShopDatabase()));

    [Fact]
    public void SameInstance() => Assert.True(Internals.SameInstance(new ShopDatabase()));
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal(["C# in Depth", "Cards", "Puzzle", "Robot"], Exercises.Dynamic(new ShopDatabase(), "Stock", 5));

    [Fact]
    public void Exercise2()
    {
        (string table, string[] columns) = Exercises.OrderTable(new ShopDatabase());
        Assert.Equal("Orders", table);
        Assert.Equal(["Id", "CustomerId", "PlacedAt", "Status"], columns);
    }

    [Fact]
    public void Exercise3() => Assert.Equal((0, 1), Exercises.Commands(new ShopDatabase()));

    [Fact]
    public void Exercise4() => Assert.Equal((25m, 99m), Exercises.PriceEdit(new ShopDatabase()));
}
