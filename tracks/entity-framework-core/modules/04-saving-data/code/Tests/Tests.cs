using Examples;
using Microsoft.EntityFrameworkCore;
using Solutions;

namespace Tests;

public class Ex02_CrudTests
{
    [Fact]
    public void Create_WritesTheGeneratedKeyBack()
    {
        using var db = new ShopDatabase();

        (int before, int rows, bool idSet) = Crud.Create(db);

        Assert.Equal((0, 1, true), (before, rows, idSet));
    }

    [Fact]
    public void Update_SendsOnlyTheChangedColumn()
    {
        using var db = new ShopDatabase();

        (int rows, List<string> sql) = Crud.Update(db);

        Assert.Equal(1, rows);
        Assert.Single(sql);
        Assert.Contains("SET \"Price\" = @p0", sql[0]);
        Assert.DoesNotContain("\"Name\"", sql[0]);
    }

    [Fact]
    public void NothingToSave_SendsNoCommands()
    {
        using var db = new ShopDatabase();

        Assert.Equal((0, 0), Crud.NothingToSave(db));
    }

    [Fact]
    public void Delete_RemovesTheRow()
    {
        using var db = new ShopDatabase();

        Assert.Equal((1, 5), Crud.Delete(db));
    }

    [Fact]
    public void DeleteByStub_NeedsNoSelect()
    {
        using var db = new ShopDatabase();

        Assert.Equal((1, 1), Crud.DeleteByStub(db));
    }
}

public class Ex03_StatesTests
{
    [Fact]
    public void Lifecycle_WalksThroughAllStates()
    {
        using var db = new ShopDatabase();

        Assert.Equal(
            [EntityState.Detached, EntityState.Added, EntityState.Unchanged, EntityState.Unchanged, EntityState.Modified, EntityState.Deleted, EntityState.Detached],
            States.Lifecycle(db));
    }

    [Fact]
    public void Entry_DetectsChangesByItself() =>
        Assert.Equal(EntityState.Modified, States.EntryDetectsChangesByItself(new ShopDatabase()));

    [Fact]
    public void OriginalValues_AreKept() =>
        Assert.Equal((25m, 27m), States.OriginalValues(new ShopDatabase()));

    [Fact]
    public void AddGraph_InsertsParentAndChildren()
    {
        using var db = new ShopDatabase();

        Assert.Equal((3, 2), States.AddGraph(db));
    }
}

public class Ex04_DisconnectedTests
{
    [Fact]
    public void Update_SetsAllColumns()
    {
        using var db = new ShopDatabase();

        string sql = Assert.Single(Disconnected.WholeObjectUpdate(db));

        Assert.Contains("SET \"CategoryId\" = @p0, \"Name\" = @p1, \"Price\" = @p2, \"Stock\" = @p3", sql);
    }

    [Fact]
    public void IsModified_TouchesOneColumn()
    {
        using var db = new ShopDatabase();

        string sql = Assert.Single(Disconnected.SingleColumnUpdate(db));

        Assert.Contains("SET \"Price\" = @p0", sql);
        Assert.DoesNotContain("\"Name\"", sql);
    }

    [Fact]
    public void Update_ChoosesByKey() =>
        Assert.Equal((EntityState.Modified, EntityState.Added), Disconnected.UpdateChoosesByKey(new ShopDatabase()));

    [Fact]
    public void TrackGraph_AppliesTheRuleToEveryNode() =>
        Assert.Equal([EntityState.Unchanged, EntityState.Unchanged, EntityState.Added], Disconnected.TrackGraphByKey(new ShopDatabase()));
}

public class Ex05_BulkOperationsTests
{
    [Fact]
    public void ExecuteUpdate_IsOneCommand() =>
        Assert.Equal((2, 1), BulkOperations.RaisePrices(new ShopDatabase()));

    [Fact]
    public void ExecuteDelete_RemovesOutOfStock()
    {
        (int affected, List<string> remaining) = BulkOperations.DeleteOutOfStock(new ShopDatabase());

        Assert.Equal(1, affected);
        Assert.Equal(["C# in Depth", "Robot", "Puzzle", "Chess", "Cards"], remaining);
    }

    [Fact]
    public void ExecuteUpdate_DoesNotTouchTheTracker() =>
        Assert.Equal((25m, 100m), BulkOperations.TrackerIsNotUpdated(new ShopDatabase()));

    [Fact]
    public void TrackedWay_NeedsOneCommandPerRow() =>
        Assert.Equal((2, 2), BulkOperations.TrackedWay(new ShopDatabase()));
}

public class Ex06_AtomicityTests
{
    [Fact]
    public void FailingSave_RollsBackEverything() =>
        Assert.Equal(("DbUpdateException", 6, EntityState.Added), Atomicity.FailingSaveRollsBack(new ShopDatabase()));

    [Fact]
    public void TenInserts_AreSentSeparatelyOnSqlite() =>
        Assert.Equal(10, Atomicity.CommandsForTenInserts(new ShopDatabase()));
}

public class SolutionTests
{
    [Fact]
    public void CustomerWithOrders_ReturnsKeys()
    {
        (int customerId, int[] orderIds) = Exercises.CustomerWithOrders(new ShopDatabase());

        Assert.True(customerId > 3);
        Assert.Equal(2, orderIds.Length);
        Assert.All(orderIds, id => Assert.True(id > 5));
    }

    [Fact]
    public void ChangeStockOnly_UpdatesOneColumn()
    {
        string sql = Assert.Single(Exercises.ChangeStockOnly(new ShopDatabase(), 3, 70));

        Assert.Contains("SET \"Stock\" = @p0", sql);
        Assert.DoesNotContain("\"Name\"", sql);
    }

    [Fact]
    public void Discount_UsesExecuteUpdate()
    {
        (int changed, decimal price) = Exercises.Discount(new ShopDatabase(), "Toys", 20m);

        Assert.Equal(2, changed);
        Assert.Equal(20m, price);
    }

    [Fact]
    public void AllOrNothing_RollsBack()
    {
        Assert.Equal((false, 6), Exercises.AllOrNothing(new ShopDatabase(), 999));
        Assert.Equal((true, 8), Exercises.AllOrNothing(new ShopDatabase(), 2));
    }
}
