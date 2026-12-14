// Task 05: each problem is shown on the original code and checked on the fixed one.
using System.Globalization;
using Old = Shop.Catalog;
using New = Shop.Catalog.Fixed;

public class PriceTests
{
    private const string Header = "sku;price";

    private static void UseCulture(string name) => CultureInfo.CurrentCulture = new CultureInfo(name);

    [Fact]
    public void Dot_on_a_server_with_a_german_culture()
    {
        UseCulture("de-DE");

        Assert.Equal(105m, Old.PriceImporter.Import([Header, "A;10.5"]).Prices["A"]);
        Assert.Equal(10.5m, New.PriceImporter.Import([Header, "A;10.5"]).Prices["A"]);
    }

    [Fact]
    public void Spaces_around_the_sku()
    {
        UseCulture("en-US");

        Assert.False(Old.PriceImporter.Import([Header, " A ;10"]).Prices.ContainsKey("A"));
        Assert.True(New.PriceImporter.Import([Header, " A ;10"]).Prices.ContainsKey("A"));
    }

    [Fact]
    public void Repeated_sku()
    {
        UseCulture("en-US");

        Assert.Throws<ArgumentException>(() => Old.PriceImporter.Import([Header, "A;1", "A;2"]));
        Assert.Equal(2m, New.PriceImporter.Import([Header, "A;1", "A;2"]).Prices["A"]);
    }

    [Fact]
    public void Empty_line()
    {
        Assert.Throws<IndexOutOfRangeException>(() => Old.PriceImporter.Import([Header, ""]));
        Assert.Empty(New.PriceImporter.Import([Header, ""]).Errors);
    }

    [Fact]
    public void Line_number_in_the_message()
    {
        // The bad value is on the second line of the file.
        Assert.StartsWith("Line 1:", Old.PriceImporter.Import([Header, "A;abc"]).Errors[0]);
        Assert.StartsWith("Line 2:", New.PriceImporter.Import([Header, "A;abc"]).Errors[0]);
    }

    [Fact]
    public void Negative_price()
    {
        UseCulture("en-US");

        Assert.Equal(-5m, Old.PriceImporter.Import([Header, "A;-5"]).Prices["A"]);

        var fix = New.PriceImporter.Import([Header, "A;-5"]);
        Assert.Empty(fix.Prices);
        Assert.Single(fix.Errors);
    }
}
