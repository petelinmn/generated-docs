using Examples;
using Microsoft.Data.Sqlite;
using Solutions;

namespace Tests;

public class Ex01_FirstContextTests
{
    [Fact]
    public void RoundTrip_ReturnsStoredNames() =>
        Assert.Equal(["Ada", "Linus"], FirstContext.RoundTrip());
}

public class Ex02_DiagnosticsTests
{
    [Fact]
    public void QuerySql_UsesParameter()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        using ShopContext context = FirstContext.Create(connection);

        string sql = Diagnostics.QuerySql(context, "Ada");

        Assert.Contains("@name", sql);
        Assert.Contains("FROM \"Customers\"", sql);
    }

    [Fact]
    public void CapturedCommands_ListsInsertAndCount()
    {
        List<string> commands = Diagnostics.CapturedCommands();

        Assert.Equal(2, commands.Count); // the INSERT sent by SaveChanges and the SELECT COUNT(*)
    }

    [Fact]
    public void CreateScript_ContainsTable() =>
        Assert.Contains("CREATE TABLE \"Customers\"", Diagnostics.CreateScript());
}

public class Ex03_LifetimeTests
{
    [Fact]
    public void Scoped_SameInScopeDifferentAcrossScopes() =>
        Assert.Equal((true, true), Lifetime.ScopedBehaviour());

    [Fact]
    public void Factory_GivesIndependentChangeTrackers() =>
        Assert.Equal(0, Lifetime.FactoryCreatesFreshContexts());

    [Fact]
    public void Pooling_ReusesObjectButResetsState() =>
        Assert.Equal((true, 0), Lifetime.PoolingReusesInstances());
}

public class SolutionTests
{
    [Fact]
    public void CheapProducts_FiltersAndSorts() =>
        Assert.Equal(["Pen", "Notebook"], Exercises.CheapProducts(10m));

    [Fact]
    public void CountCommands_CountsRoundTrips()
    {
        int n = Exercises.CountCommands(c =>
        {
            c.Products.Add(new Product { Name = "Pen", Price = 1m });
            c.SaveChanges();
            _ = c.Products.ToList();
        });
        Assert.Equal(2, n);
    }

    [Fact]
    public void TwoContexts_AreIsolated() =>
        Assert.Equal((false, "Pen"), Exercises.TwoContexts());
}
