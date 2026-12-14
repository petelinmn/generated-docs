// Solution: exercise 3 - several items, checked in order.
// Module: blazor/14-testing-bunit (exercises)

namespace Solutions;

public sealed class S03_TodoOrderTests : BunitContext
{
    [Fact]
    public void Items_appear_in_the_order_of_adding()
    {
        var cut = Render<TodoList>();

        foreach (var text in new[] { "milk", "bread" })
        {
            cut.Find("input").Change(text);
            cut.Find("button").Click();
        }

        // FindAll is a snapshot, so it is called after all changes.
        var items = cut.FindAll("li").Select(li => li.TextContent);
        Assert.Equal(["milk", "bread"], items);
    }
}
