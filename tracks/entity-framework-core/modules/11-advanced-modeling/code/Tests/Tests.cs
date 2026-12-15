using Examples;
using Solutions;

namespace Tests;

public class Ex02_OwnedTests
{
    [Fact]
    public void OwnedColumns() => Assert.Equal(["Id", "Name", "Home_Street", "Home_City", "Contact", "Tier", "LastSeen"], OwnedExamples.OwnedColumns());

    [Fact]
    public void Converted() => Assert.Equal(("ada@example.com", "Gold"), OwnedExamples.ConvertedValues());

    [Fact]
    public void OwnedLoaded() => Assert.Equal("London", OwnedExamples.OwnedIsAlwaysLoaded());

    [Fact]
    public void Filter() => Assert.Equal(["Ada"], OwnedExamples.FilterOnOwnedAndConverted());

    [Fact]
    public void Shadow()
    {
        (DateTime stored, string[] clr) = OwnedExamples.ShadowProperty();
        Assert.Equal(new DateTime(2026, 5, 1), stored);
        Assert.DoesNotContain("LastSeen", clr);
    }
}

public class Ex03_InheritanceTests
{
    [Fact]
    public void Tph()
    {
        (string[] tables, string[] columns) = InheritanceExamples.Tph();
        Assert.Equal(["Payments"], tables);
        Assert.Equal(["Id", "Amount", "Discriminator", "Last4", "Change"], columns);
    }

    [Fact]
    public void Tpt() => Assert.Equal(["CardPayment", "CashPayment", "Payments"], InheritanceExamples.Tpt());

    [Fact]
    public void Tpc() => Assert.Equal(["CardPayment", "CashPayment"], InheritanceExamples.Tpc());

    [Fact]
    public void Polymorphic() => Assert.Equal((2, 1), InheritanceExamples.PolymorphicQuery());

    [Fact]
    public void Discriminators() => Assert.Equal(["CardPayment", "CashPayment"], InheritanceExamples.Discriminators());

    [Fact]
    public void Sql()
    {
        (string tph, string tpt) = InheritanceExamples.SqlForCards();
        Assert.Contains("WHERE \"p\".\"Discriminator\" = 'CardPayment'", tph);
        Assert.Contains("LEFT JOIN \"CardPayment\" AS \"c\" ON \"p\".\"Id\" = \"c\".\"Id\"", tpt);
    }
}

public class Ex04_FiltersJsonTests
{
    [Fact]
    public void SoftDelete()
    {
        (string[] visible, string[] all) = FilterJsonExamples.SoftDelete();
        Assert.Equal(["keep"], visible);
        Assert.Equal(["keep", "gone"], all);
    }

    [Fact]
    public void ByName() => Assert.Equal(["keep", "gone"], FilterJsonExamples.IgnoreByName());

    [Fact]
    public void FilterSql() => Assert.Contains("WHERE NOT (\"d\".\"IsDeleted\")", FilterJsonExamples.FilterSql());

    [Fact]
    public void Json()
    {
        (string[] columns, string json, string[] withTag) = FilterJsonExamples.JsonColumn();
        Assert.Equal(["Id", "Title", "IsDeleted", "Settings"], columns);
        Assert.Equal("{\"Tags\":[\"a\",\"b\"],\"Theme\":\"dark\"}", json);
        Assert.Equal(["keep"], withTag);
    }

    [Fact]
    public void ExecuteUpdate() => Assert.Equal(1, FilterJsonExamples.ExecuteUpdateRespectsFilter());
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal(["Ada"], Exercises.ClientsIn("London"));

    [Fact]
    public void Exercise2() => Assert.Equal((22m, 2), Exercises.PaymentStats());

    [Fact]
    public void Exercise3() => Assert.Equal((1, 2), Exercises.SoftDeleteOne());

    [Fact]
    public void Exercise4() => Assert.Equal(["x"], Exercises.FindByTag("red"));
}
