using System.Globalization;
using Examples;
using Solutions;

namespace Tests;

file static class C
{
    public static CultureInfo En => CultureInfo.GetCultureInfo("en-US");
    public static CultureInfo De => CultureInfo.GetCultureInfo("de-DE");
    public static CultureInfo Ru => CultureInfo.GetCultureInfo("ru-RU");
}

public class FormattingTests
{
    [Fact]
    public void Display_depends_on_the_culture()
    {
        Assert.Equal("1,234.50", Prices.ForDisplay(1234.5m, C.En));
        Assert.Equal("1.234,50", Prices.ForDisplay(1234.5m, C.De));
    }

    [Fact]
    public void Storage_round_trips_under_any_current_culture()
    {
        var old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = C.De;
            Assert.Equal("1234.5", Prices.ForStorage(1234.5m));
            Assert.Equal(1234.5m, Prices.FromStorage("1234.5"));
            // The trap: parsing with the current culture reads the dot as a group separator.
            Assert.Equal(12345m, decimal.Parse("1234.5", CultureInfo.CurrentCulture));
        }
        finally
        {
            CultureInfo.CurrentCulture = old;
        }
    }
}

public class ComparisonTests
{
    [Fact]
    public void Keys_are_compared_ordinally() => Assert.True(Names.SameKey("ID", "id"));

    [Fact]
    public void Turkish_casing_differs()
    {
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        Assert.Equal("İD", "id".ToUpper(turkish));
        Assert.Equal("ID", "id".ToUpperInvariant());
    }

    [Fact]
    public void Swedish_and_german_sort_differently()
    {
        string[] names = ["z", "ö", "a"];
        Assert.Equal(["a", "ö", "z"], Names.SortFor(names, C.De));
        Assert.Equal(["a", "z", "ö"], Names.SortFor(names, CultureInfo.GetCultureInfo("sv-SE")));
    }

    [Fact]
    public void Search_ignores_case_and_accents() => Assert.True(Names.Contains("Crème brûlée", "creme", C.En));
}

public class ResourcesTests
{
    [Fact]
    public void Ru_ru_falls_back_to_ru() => Assert.Equal("Здравствуйте", Messages.Greeting(C.Ru));

    [Fact]
    public void Unknown_language_falls_back_to_the_neutral_file() =>
        Assert.Equal("Hello", Messages.Greeting(C.De));

    [Fact]
    public void Text_and_number_cultures_are_independent() =>
        Assert.Equal("Order total: 1.234,50 €", Messages.OrderTotal(1234.5m, C.En, C.De));
}

public class PluralsTests
{
    [Theory]
    [InlineData(1, "товар")]
    [InlineData(2, "товара")]
    [InlineData(5, "товаров")]
    [InlineData(11, "товаров")]
    [InlineData(21, "товар")]
    [InlineData(112, "товаров")]
    [InlineData(0, "товаров")]
    public void Russian_forms(int n, string expected) =>
        Assert.Equal(expected, Plurals.Russian(n, "товар", "товара", "товаров"));
}

public class SolutionsTests
{
    [Fact]
    public void Csv_line_is_invariant() =>
        Assert.Equal("Tea;12.5;2026-03-01", Csv.Line("Tea", 12.5m, new DateOnly(2026, 3, 1)));

    [Theory]
    [InlineData("ru-RU", "ru")]
    [InlineData("en-GB", "en")]
    [InlineData("fr-FR", "en")]
    public void Culture_is_resolved_through_parents(string requested, string expected) =>
        Assert.Equal(expected, Cultures.Resolve(requested, ["en", "ru"], "en").Name);

    [Fact]
    public void Numbers_inside_strings_sort_naturally() =>
        Assert.Equal(["item2", "item10"], Natural.Sort(["item10", "item2"]));
}
