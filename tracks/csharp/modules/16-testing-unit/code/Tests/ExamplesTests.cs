using Examples;

namespace Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        // Arrange
        var calc = new Calculator();
        // Act
        var result = calc.Add(2, 3);
        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_ByZero_Throws()
    {
        var ex = Assert.Throws<DivideByZeroException>(() => new Calculator().Divide(1, 0));
        Assert.Equal("b is zero", ex.Message);
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_Theory(int a, int b, int expected) => Assert.Equal(expected, new Calculator().Add(a, b));
}

public class LifecycleTests
{
    private readonly Counter _counter = new();

    [Fact] public void A() { _counter.Inc(); Assert.Equal(1, _counter.Value); }
    [Fact] public void B() { _counter.Inc(); Assert.Equal(1, _counter.Value); }   // a new instance: still 1
}

public class AsyncTests
{
    [Fact]
    public async Task Async_Test_Awaits() =>
        Assert.Equal(42, await Task.Run(() => 42, TestContext.Current.CancellationToken));

    [Fact]
    public async Task Async_Throws() =>
        await Assert.ThrowsAsync<InvalidOperationException>(async () => { await Task.Yield(); throw new InvalidOperationException(); });
}
