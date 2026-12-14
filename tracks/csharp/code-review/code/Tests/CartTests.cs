// Task 01: each problem is shown on the original code and checked on the fixed one.
using Old = Shop.Checkout;
using New = Shop.Checkout.Fixed;

public class CartTests
{
    private static readonly DateTime Noon = new(2026, 12, 31, 12, 0, 0);

    private static Old.Cart OldCart(decimal price, int quantity = 1) => new([new("A", price, quantity)]);

    private static New.Cart NewCart(decimal price, int quantity = 1) => new([new("A", price, quantity)]);

    private static Old.CartCalculator OldCalculator() =>
        new([new("SALE10", 10, new DateTime(2026, 12, 31))]);

    private static New.CartCalculator NewCalculator() =>
        new([new("SALE10", 10, new DateOnly(2026, 12, 31))]);

    [Fact]
    public void Percent_discount()
    {
        var yesterday = Noon.AddDays(-1);

        Assert.Equal(100m, OldCalculator().CalculateTotal(OldCart(100m), "SALE10", yesterday));
        Assert.Equal(90m, NewCalculator().CalculateTotal(NewCart(100m), "SALE10", yesterday));
    }

    [Fact]
    public void Code_on_its_last_day()
    {
        // 100 % makes the integer division harmless, so only the date check is visible.
        var old = new Old.CartCalculator([new("FREE", 100, new DateTime(2026, 12, 31))]);
        var fixedOne = new New.CartCalculator([new("FREE", 100, new DateOnly(2026, 12, 31))]);

        Assert.Equal(100m, old.CalculateTotal(OldCart(100m), "FREE", Noon));
        Assert.Equal(0m, fixedOne.CalculateTotal(NewCart(100m), "FREE", Noon));
    }

    [Fact]
    public void Code_in_another_case()
    {
        var old = new Old.CartCalculator([new("FREE", 100, new DateTime(2027, 1, 1))]);
        var fixedOne = new New.CartCalculator([new("FREE", 100, new DateOnly(2027, 1, 1))]);

        Assert.Equal(100m, old.CalculateTotal(OldCart(100m), "free", Noon));
        Assert.Equal(0m, fixedOne.CalculateTotal(NewCart(100m), "free", Noon));
    }

    [Fact]
    public void Half_a_cent()
    {
        Assert.Equal(0.12m, OldCalculator().CalculateTotal(OldCart(0.125m), null, Noon));
        Assert.Equal(0.13m, NewCalculator().CalculateTotal(NewCart(0.125m), null, Noon));
    }

    [Fact]
    public void Invalid_quantity()
    {
        Assert.Equal(0m, OldCalculator().CalculateTotal(OldCart(100m, -1), null, Noon));
        Assert.Throws<ArgumentException>(() => NewCalculator().CalculateTotal(NewCart(100m, -1), null, Noon));
    }
}
