using Examples;

namespace Tests;

public class InterfacesTests
{
    [Fact]
    public void Total_area_of_any_shapes() =>
        Assert.Equal(5 * Math.PI, Shapes.TotalArea([new Circle(1), new Circle(2)]), 10);
}

public class StructCopyTests
{
    [Fact]
    public void Copy_does_not_affect_the_original() => Assert.Equal((1, 99), StructCopy.Run());
}

public class RecordsTests
{
    [Fact]
    public void Equality_is_by_value()
    {
        var a = new Person("Ann", 30);
        var b = new Person("Ann", 30);
        Assert.True(a == b);
        Assert.False(ReferenceEquals(a, b));
        Assert.Equal("Person { Name = Ann, Age = 30 }", a.ToString());
    }

    [Fact]
    public void With_creates_a_changed_copy()
    {
        var a = new Person("Ann", 30);
        var older = a with { Age = 31 };
        Assert.Equal(30, a.Age);
        Assert.Equal(31, older.Age);
        Assert.Equal(new Point(1, 2), new Point(1, 2));
    }
}
