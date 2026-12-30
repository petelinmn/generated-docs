using System.Linq.Expressions;
using Examples;

namespace Tests;

public class ReflectionTests
{
    [Fact]
    public void Properties_are_described() =>
        Assert.Equal(
            ["prop Name: String canWrite=True", "prop Age: Int32 canWrite=False"],
            Reflection.Describe(typeof(Person)));

    [Fact]
    public void Object_is_created_and_called_by_name() => Assert.Equal(("Bob", "Hi, Bob"), Reflection.CreateAndCall());

    [Fact]
    public void Private_field_can_be_read_and_changed()
    {
        var (before, after) = Reflection.ReadAndChangeSecret(new Person("Ann", 30));
        Assert.Equal(7, before);
        Assert.Equal(99, after);
    }
}

public class AttributeTests
{
    [Fact]
    public void Labels_with_a_fallback() =>
        Assert.Equal(["Name: The name", "Age: (no label)"], Labels.Of(typeof(Contact)));
}

public class GenericTests
{
    [Fact]
    public void List_of_int_is_built_at_run_time()
    {
        var list = Generics.CreateList(typeof(int));
        list.Add(5);
        Assert.IsType<List<int>>(list);
        Assert.Single(list);
    }

    [Fact]
    public void Implementations_are_found() => Assert.Equal([typeof(HelloPlugin)], Generics.FindPlugins());
}

public class ExpressionTests
{
    [Fact]
    public void Tree_can_be_inspected_and_compiled()
    {
        var expr = Expressions.DoublePlusOne();
        Assert.Equal("x => ((x * 2) + 1)", expr.ToString());
        Assert.Equal(ExpressionType.Add, expr.Body.NodeType);
        Assert.Equal(11, expr.Compile()(5));
    }
}
