using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Theory]
    [InlineData(200, 175)]
    [InlineData(3, 0)]
    public void S01_discounts_apply_in_order_and_never_go_negative(int price, int expected) =>
        Assert.Equal(expected, Discounts.ApplyAll(price, [new PercentDiscount(10), new FixedDiscount(5)]));

    [Fact]
    public void S02_record_equality_with_and_deconstruction()
    {
        var p1 = new Point(1, 2);
        var p3 = p1 with { X = 10 };
        var (x, y) = p3;
        Assert.Equal(new Point(1, 2), p1);
        Assert.Equal("Point { X = 10, Y = 2 }", p3.ToString());
        Assert.Equal((10, 2), (x, y));
    }

    [Fact]
    public void S03_immutable_struct_in_a_list()
    {
        var list = new List<Vec> { new(1, 2) };
        list[0] = list[0] with { X = 5 };
        Assert.Equal(new Vec(5, 2), list[0]);
        Assert.Equal(new Vec(4, 6), new Vec(1, 2) + new Vec(3, 4));
    }

    [Fact]
    public void S04_mutating_a_key_loses_it()
    {
        var key = new BadKey { Id = 1 };
        var set = new HashSet<BadKey> { key };
        key.Id = 2;
        Assert.Single(set);
        var found = set.Contains(key);          // a hash lookup, not a scan of the elements
        Assert.False(found);
        Assert.Contains(new GoodKey(1), new HashSet<GoodKey> { new(1) });
    }

    [Fact]
    public void S05_static_abstract_and_explicit_members()
    {
        Assert.Equal(3.5, Sums.Total([new Meters(1.5), new Meters(2)]).Value);
        Assert.Equal("I am reader", ((IReader)new File2()).Describe());
        Assert.Equal("writer", ((IWriter)new File2()).Name);
    }
}
