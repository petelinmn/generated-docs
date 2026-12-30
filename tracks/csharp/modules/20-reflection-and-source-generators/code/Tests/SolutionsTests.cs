using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_properties() =>
        Assert.Equal(["Name:String", "Age:Int32"], Exercises.Properties(typeof(Person)));

    [Fact]
    public void S02_captions() => Assert.Equal(["Full name", "Age"], Exercises.Captions(typeof(Person)));

    [Fact]
    public void S03_both_copiers_copy()
    {
        var source = new Person("Ann", 30);
        var slow = new Person("", 0);
        var fast = new Person("", 0);

        Mapper.Copy(source, slow);
        Mapper.CopyFast(source, fast);

        Assert.Equal(("Ann", 30), (slow.Name, slow.Age));
        Assert.Equal(("Ann", 30), (fast.Name, fast.Age));
    }

    [Fact]
    public void S03_compiled_copier_does_not_allocate()
    {
        var source = new Person("Ann", 30);
        var target = new Person("", 0);
        Mapper.CopyFast(source, target);                       // builds and caches the delegate

        var before = GC.GetAllocatedBytesForCurrentThread();
        Mapper.CopyFast(source, target);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public void S04_loads_concrete_implementations_ordered_by_name() =>
        Assert.Equal(["circle", "square"], PluginLoader.Load<IShape>(typeof(IShape).Assembly).Select(s => s.Kind));

    [Fact]
    public void S05_generated_to_string() =>
        Assert.Equal("Customer { Name = Ann, Age = 30 }", new Customer { Name = "Ann", Age = 30 }.ToString());
}
