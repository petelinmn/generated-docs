using NSubstitute;
using Solutions;

namespace Tests;

// Exercise 1: one theory covers every branch of the rule.
public class Ex1_LeapYear
{
    [Theory]
    [InlineData(2024, true)]
    [InlineData(1900, false)]
    [InlineData(2000, true)]
    [InlineData(2023, false)]
    public void IsLeapYear_Cases(int year, bool expected) => Assert.Equal(expected, DateRules.IsLeapYear(year));
}

// Exercise 2: happy path, an error path that leaves the state intact, and a theory for invalid input.
public class Ex2_Account
{
    [Fact]
    public void Withdraw_ReducesBalance()
    {
        var a = new Account(100m);
        a.Withdraw(30m);
        Assert.Equal(70m, a.Balance);
    }

    [Fact]
    public void Withdraw_TooMuch_ThrowsAndKeepsBalance()
    {
        var a = new Account(100m);
        var ex = Assert.Throws<InvalidOperationException>(() => a.Withdraw(500m));
        Assert.Equal("Insufficient funds.", ex.Message);
        Assert.Equal(100m, a.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Withdraw_NonPositive_Throws(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>("amount", () => new Account(100m).Withdraw(amount));
}

// Exercise 3: typed theory data.
public class Ex3_Fizz
{
    public static TheoryData<int, string> Cases => new()
    {
        { 1, "1" }, { 3, "Fizz" }, { 5, "Buzz" }, { 15, "FizzBuzz" }, { 14, "14" },
    };

    [Theory, MemberData(nameof(Cases))]
    public void Of_Cases(int n, string expected) => Assert.Equal(expected, Fizz.Of(n));
}

// Exercise 4: verifying interaction with a mock.
public class Ex4_Mock
{
    [Fact]
    public void BigOrder_NotifiesOnce()
    {
        var notifier = Substitute.For<INotifier>();
        var ok = new OrderService(notifier).Place(150m);
        Assert.True(ok);
        notifier.Received(1).Notify("Big order: 150");
    }

    [Fact]
    public void SmallOrder_DoesNotNotify()
    {
        var notifier = Substitute.For<INotifier>();
        Assert.True(new OrderService(notifier).Place(10m));
        notifier.DidNotReceive().Notify(Arg.Any<string>());
    }

    [Fact]
    public void InvalidOrder_ReturnsFalse() => Assert.False(new OrderService(Substitute.For<INotifier>()).Place(0m));
}

// Exercise 5: async stubs and cancellation-token propagation.
public class Ex5_AsyncStub
{
    [Fact]
    public async Task Name_WhenFound_ReturnsName()
    {
        var repo = Substitute.For<IRepo>();
        repo.FindAsync(1, Arg.Any<CancellationToken>()).Returns("Ann");
        Assert.Equal("Ann", await new Lookup(repo).NameAsync(1, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Name_WhenMissing_ReturnsUnknown()
    {
        var repo = Substitute.For<IRepo>();
        repo.FindAsync(2, Arg.Any<CancellationToken>()).Returns((string?)null);
        Assert.Equal("unknown", await new Lookup(repo).NameAsync(2, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Name_PassesTheCancellationToken()
    {
        var repo = Substitute.For<IRepo>();
        using var cts = new CancellationTokenSource();
        repo.FindAsync(3, cts.Token).Returns("x");
        await new Lookup(repo).NameAsync(3, cts.Token);
        await repo.Received(1).FindAsync(3, cts.Token);
    }
}

