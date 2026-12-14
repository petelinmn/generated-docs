// Tests for the runnable examples of blazor/02-components-and-razor.
using Examples;
using Microsoft.Extensions.DependencyInjection;
using Severity = Examples.Ex02_Alert.Severity;

namespace Tests;

public sealed class ExamplesTests : BunitContext
{
    [Fact]
    public void ProductList_renders_empty_state_and_items()
    {
        var empty = Render<Ex01_ProductList>();
        Assert.Equal("Nothing here yet", empty.Find(".empty").TextContent);

        var cut = Render<Ex01_ProductList>(p => p.Add(x => x.Items,
        [
            new(1, "Pen", 1.5m, true),
            new(2, "Cup", 6m, false),
        ]));

        var items = cut.FindAll("li");
        Assert.Equal(["Pen - 1.50", "Cup - 6.00"], items.Select(li => li.TextContent.Trim()));
        Assert.Equal("available", items[0].GetAttribute("class"));
        // A null attribute value removes the attribute.
        Assert.False(items[1].HasAttribute("class"));
        Assert.Equal("Total: 7.50 (@ is an at sign)", cut.Find("p").TextContent);
    }

    [Fact]
    public void Alert_places_child_content()
    {
        var cut = Render<Ex02_Alert>(p => p
            .Add(x => x.Title, "Careful")
            .Add(x => x.Level, Severity.Warning)
            .AddChildContent("<em>low disk space</em>"));

        cut.MarkupMatches("""
            <div class="alert alert-warning" role="alert">
                <strong>Careful</strong>
                <em>low disk space</em>
            </div>
            """);
    }

    [Fact]
    public void Splatting_overrides_earlier_attributes_but_not_later_ones()
    {
        var cut = Render<Ex03_TextInput>(p => p
            .AddUnmatched("class", "mine")
            .AddUnmatched("placeholder", "Name")
            .AddUnmatched("data-owner", "caller"));

        var input = cut.Find("input");
        Assert.Equal("mine", input.GetAttribute("class"));
        Assert.Equal("Name", input.GetAttribute("placeholder"));
        Assert.Equal("Ex03", input.GetAttribute("data-owner"));
    }

    [Fact]
    public void Text_is_encoded_and_MarkupString_is_not()
    {
        var cut = Render<Ex04_Content>(p => p.Add(x => x.Text, "<b>hi</b>"));

        Assert.Empty(cut.Find("#safe").Children);
        Assert.Equal("<b>hi</b>", cut.Find("#safe").TextContent);
        Assert.Equal("B", cut.Find("#raw").Children.Single().TagName);
    }

    [Fact]
    public void Clock_uses_the_injected_time_provider()
    {
        var time = new FixedTime();
        Services.AddSingleton<TimeProvider>(time);

        var cut = Render<Ex05_Clock>();
        Assert.Equal("10:00:00", cut.Find("time").TextContent);

        time.Now = time.Now.AddSeconds(5);
        cut.Find("button").Click();

        Assert.Equal("10:00:05", cut.Find("time").TextContent);
    }

    [Fact]
    public void Parent_rerender_overwrites_a_mutated_parameter()
    {
        var cut = Render<Ex06_Parent>();
        cut.Find("#broken").Click();
        cut.Find("#fixed").Click();
        cut.Find("#noted").Click();

        cut.Find("#parent").Click();

        // Only constant literal parameters: Blazor does not set them again, the change survives.
        Assert.Equal("broken: 11", cut.Find("#broken").TextContent);
        Assert.Equal("fixed: 11", cut.Find("#fixed").TextContent);
        // One parameter changed, so all of them were assigned again and Start is back to 10.
        Assert.Equal("noted 1: 10", cut.Find("#noted").TextContent);
    }

    private sealed class FixedTime : TimeProvider
    {
        public DateTimeOffset Now = new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
