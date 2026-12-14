// Example: cascading values, templates and semantic comparison.
// Module: blazor/libraries/bunit (basics)

namespace Examples;

public sealed class Ex01_TemplateTests : BunitContext
{
    [Fact]
    public void Renders_the_template_with_the_cascaded_theme()
    {
        var cut = Render<PriceList>(p => p
            .AddCascadingValue("dark")
            .Add(c => c.Items, [1m, 2m])
            .Add(c => c.Row, price => $"<b>{price} EUR</b>"));

        cut.MarkupMatches("""
            <ul class="dark">
              <li><b>1 EUR</b></li>
              <li><b>2 EUR</b></li>
            </ul>
            """);
    }
}
