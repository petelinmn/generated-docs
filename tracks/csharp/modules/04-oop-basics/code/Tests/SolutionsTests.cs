using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_balance_changes_only_through_valid_operations()
    {
        var account = new BankAccount("Ann", 100);
        account.Deposit(50);
        account.Withdraw(30);
        Assert.Equal(120, account.Balance);
        Assert.Equal("Insufficient funds.", Assert.Throws<InvalidOperationException>(() => account.Withdraw(1000)).Message);
        Assert.Equal("amount", Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(-1)).ParamName);
    }

    [Fact]
    public void S02_polymorphic_areas()
    {
        Shape[] shapes = [new Circle(1), new Rectangle(2, 3)];
        Assert.Equal(9.14, shapes.Sum(s => s.Area()), 2);
        Assert.Equal(["Circle area=3.14", "Rectangle area=6.00"], shapes.Select(s => s.ToString()));
    }

    [Fact]
    public void S03_initialization_order()
    {
        Trace.Log.Clear();
        _ = new Derived();
        Assert.Equal(["derived field", "base field", "base ctor", "derived ctor"], Trace.Log);
    }

    [Fact]
    public void S04_override_is_used_through_the_base_type()
    {
        Animal animal = new Dog();
        Assert.Equal("Dog", animal.Kind());
    }

    [Fact]
    public void S05_value_equality()
    {
        var a = new Money { Amount = 5, Currency = "EUR" };
        var b = new Money { Amount = 5, Currency = "EUR" };
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.Equal("5 EUR", a.ToString());
        Assert.Contains(b, new HashSet<Money> { a });
    }
}
