using Examples;
using Solutions;

namespace Tests;

public class Ex01_ExpandContractTests
{
    [Fact]
    public void RenameColumn()
    {
        (string[] afterExpand, string[] oldAppSees, string[] newAppSees, string[] afterContract) = ExpandContractExamples.RenameColumn();
        Assert.Equal(["Id", "Name", "FullName"], afterExpand);
        Assert.Equal(["Ada", "Linus", "Grace"], oldAppSees);
        Assert.Equal(["Ada", "Linus", "Grace"], newAppSees);
        Assert.Equal(["Id", "FullName"], afterContract);
    }

    [Fact]
    public void ContractTooEarly() => Assert.Equal("SQLite Error 1: 'no such column: c.Name'.", ExpandContractExamples.ContractTooEarly());

    [Fact]
    public void DownLosesData()
    {
        (string[] before, string[] after) = ExpandContractExamples.DownLosesData();
        Assert.Equal(["Ada"], before);
        Assert.Equal([""], after);
    }

    [Fact]
    public void Status()
    {
        (string[] applied, string[] pending) = ExpandContractExamples.Status();
        Assert.Equal([Ids.Create, Ids.Expand], applied);
        Assert.Equal([Ids.Contract], pending);
    }

    [Fact]
    public void ScriptBetween()
    {
        string[] script = ExpandContractExamples.ScriptBetween();
        Assert.Contains("ALTER TABLE \"Customers\" ADD \"FullName\" TEXT NULL;", script);
        Assert.Contains("ALTER TABLE Customers DROP COLUMN Name", script);
        Assert.Equal(2, script.Count(l => l == "COMMIT;"));
    }

    [Fact]
    public void IdempotentIsNotSupportedOnSqlite() => Assert.StartsWith(
        "Generating idempotent scripts for migrations is not currently supported for SQLite.",
        ExpandContractExamples.IdempotentOnSqlite());
}

public class Ex02_BatchesAndLinterTests
{
    [Fact]
    public void Backfill() => Assert.Equal((1000, 4, 0), BatchExamples.Backfill(1000, 300));

    [Fact]
    public void LinterFlagsDrop()
    {
        Assert.Empty(MigrationLinter.Check(new M001_Create()));
        Assert.Empty(MigrationLinter.Check(new M002_AddFullName()));
        Assert.Single(MigrationLinter.Check(new M003_DropName()));
    }
}

public class SolutionTests
{
    [Fact]
    public void ColumnsPerStep() => Assert.Equal(
        [["Id", "Name"], ["Id", "Name", "FullName"], ["Id", "FullName"]],
        Exercises.ColumnsPerStep());

    [Fact]
    public void Lint() => Assert.Equal(["Sql: contains DROP, review by hand: ALTER TABLE Customers DROP COLUMN Name"], Exercises.Lint());

    [Fact]
    public void Batches() => Assert.Equal(4, Exercises.Batches());

    [Fact]
    public void PendingAfterCreate() => Assert.Equal([Ids.Expand, Ids.Contract], Exercises.PendingAfterCreate());
}
