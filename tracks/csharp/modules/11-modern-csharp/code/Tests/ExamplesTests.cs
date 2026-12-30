using Examples;

namespace Tests;

public class PatternsTests
{
    [Fact]
    public void Type_and_relational_patterns()
    {
        Assert.True(Patterns.IsPositiveInt(42));
        Assert.False(Patterns.IsPositiveInt("42"));
        Assert.Equal("negative", Patterns.Classify(-5));
        Assert.Equal("digit", Patterns.Classify(7));
    }

    [Fact]
    public void Tuple_pattern() =>
        Assert.Equal("1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz",
            string.Join(" ", Enumerable.Range(1, 15).Select(Patterns.Fizz)));
}

public class ModernTypesTests
{
    [Fact]
    public void Primary_constructor_parameter_is_state()
    {
        var account = new Account("Ann", 100);
        account.Deposit(50);
        Assert.Equal("Ann: 150", account.ToString());
        Assert.Equal(3, new Person { Name = "Bob", Age = 3 }.Age);
    }

    [Fact]
    public void Literals_and_lambda_defaults()
    {
        var (list, immutable) = Literals.Collections();
        Assert.Equal([1, 2, 3], list);
        Assert.Equal([4, 5], immutable);
        Assert.Equal("""{"name": "Bob", "ok": true}""", Literals.Json("Bob"));
        Assert.Equal("dflt x", Literals.Greetings());
    }
}
