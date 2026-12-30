using Examples;

namespace Tests;

public class OperatorsTests
{
    [Fact]
    public void Method_and_query_syntax()
    {
        Assert.Equal(["Cid", "Ann"], Operators.Older());
        Assert.Equal(["CID", "ANN"], Operators.OlderQuerySyntax());
    }

    [Fact]
    public void Groups_keep_the_order_of_first_appearance() =>
        Assert.Equal(["IT: 2 — Ann/Cid", "HR: 1 — Bob"], Operators.ByDepartment());
}

public class DeferredTests
{
    [Fact]
    public void Query_is_evaluated_on_each_enumeration() => Assert.Equal(("2,3,4", 3, 4), Deferred.Run());
}
