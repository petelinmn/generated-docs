// Solution: exercise 1 - test a form-like component.
// Module: blazor/14-testing-bunit (exercises)

namespace Solutions;

public sealed class S01_TodoTests : BunitContext
{
    [Fact]
    public void Adds_a_trimmed_item_and_clears_the_input()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("  milk  ");
        cut.Find("button").Click();

        Assert.Equal("milk", cut.Find("li").TextContent);
        Assert.Equal("", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void The_button_is_disabled_for_blank_text()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("   ");

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }
}
