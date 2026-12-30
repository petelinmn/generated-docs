using Examples;

namespace Tests;

public class CollectionsTests
{
    [Fact]
    public void List_editing() => Assert.Equal(["Zed", "Ann", "Cid"], Collections.EditNames());

    [Fact]
    public void Missing_key_does_not_throw()
    {
        var ages = new Dictionary<string, int> { ["Ann"] = 30 };
        Assert.Equal("30", Collections.AgeOf(ages, "Ann"));
        Assert.Equal("no such key", Collections.AgeOf(ages, "Cid"));
        Assert.Throws<KeyNotFoundException>(() => ages["Cid"]);
    }

    [Fact]
    public void Any_enumerable_can_be_summed()
    {
        Assert.Equal(6, Collections.Total(new HashSet<int> { 1, 2, 3 }));
        Assert.Equal([1, 2, 3, 4], Collections.Append());
    }
}

public class GenericsTests
{
    [Fact]
    public void Constraint_allows_comparison()
    {
        Assert.Equal(7, Generics.Max(3, 7));
        Assert.Equal("b", Generics.Max("a", "b"));
        Assert.Equal("s", new Box<string>("s").Value);
        Assert.NotEqual(typeof(Box<int>), typeof(Box<string>));
    }
}
