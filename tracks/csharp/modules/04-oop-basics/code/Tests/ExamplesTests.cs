using Examples;

namespace Tests;

public class AccountTests
{
    [Fact]
    public void Deposit_changes_the_balance()
    {
        var account = new Account("Ann", 100m);
        account.Deposit(50m);
        Assert.Equal(150m, account.Balance);
        Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(0));
    }
}

public class PropertiesAndConstructorsTests
{
    [Fact]
    public void Computed_property_follows_the_state()
    {
        var product = new Product { Name = "Pen", Sku = "P1" };
        Assert.True(product.IsFree);
        product.Reprice(2);
        Assert.False(product.IsFree);
    }

    [Fact]
    public void Chained_constructor_builds_a_square()
    {
        var square = new Rectangle(3);
        Assert.Equal((3d, 3d), (square.Width, square.Height));
    }

    [Fact]
    public void Primary_constructor_parameter_is_state()
    {
        var counter = new Counter(5);
        Assert.Equal(5, counter.Next());
        Assert.Equal(6, counter.Next());
    }
}

public class PolymorphismTests
{
    [Fact]
    public void Actual_type_decides()
    {
        Animal animal = new Dog();
        Assert.Equal("Woof", animal.Speak());
        Assert.Equal("I am circle", new Circle().Describe());
    }

    [Fact]
    public void Is_as_and_cast()
    {
        Assert.Equal((true, "text"), TypeChecks.Inspect("text"));
        Assert.Equal((false, null), TypeChecks.Inspect(1));
        Assert.Throws<InvalidCastException>(() => TypeChecks.Unbox("text"));
    }
}
