// Tests for the runnable examples of blazor/03-data-binding-and-events.
using System.Globalization;
using Examples;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public sealed class ExamplesTests : BunitContext
{
    [Fact]
    public void Bind_updates_on_change_or_on_input()
    {
        var cut = Render<Ex01_BindBasics>();

        cut.Find("#name").Change("Ann");
        cut.Find("#live").Input("typing");
        cut.Find("#agree").Change(true);

        Assert.Equal("name=Ann; live=typing; age=18; agree=True", cut.Find("#out").TextContent);
        Assert.Throws<MissingEventHandlerException>(() => cut.Find("#name").Input("x"));
    }

    [Fact]
    public void Bind_keeps_the_old_value_when_the_text_cannot_be_parsed()
    {
        var cut = Render<Ex01_BindBasics>();

        cut.Find("#age").Change("abc");

        Assert.Contains("age=18", cut.Find("#out").TextContent);
        Assert.Equal("18", cut.Find("#age").GetAttribute("value"));
    }

    [Fact]
    public void Bind_after_filters_the_list()
    {
        var cut = Render<Ex02_BindAfter>();

        cut.Find("#query").Input("AP");

        Assert.Equal(["apple", "apricot"], cut.FindAll("li").Select(x => x.TextContent));
    }

    [Fact]
    public void Bind_set_transforms_the_value()
    {
        var cut = Render<Ex03_BindGetSet>();

        cut.Find("#coupon").Input("ab-1 2");

        Assert.Equal("AB12", cut.Find("#coupon").GetAttribute("value"));
        Assert.Equal("AB12", cut.Find("#out").TextContent);
    }

    [Fact]
    public void Bind_value_changes_the_parent_state()
    {
        var cut = Render<Ex04_Parent>();

        cut.Find(".inc").Click();
        cut.Find(".inc").Click();

        Assert.Equal("3", cut.Find(".picker span").TextContent);
        Assert.Equal("total: 15", cut.Find("#total").TextContent);
    }

    [Fact]
    public void EventCallback_rerenders_the_parent_and_Action_does_not()
    {
        var cut = Render<Ex04_Parent>();

        cut.Find("#action").Click();
        Assert.Equal("actions=0 callbacks=0", cut.Find("#counts").TextContent);

        cut.Find("#callback").Click();
        Assert.Equal("actions=1 callbacks=1", cut.Find("#counts").TextContent);
    }

    [Fact]
    public void Culture_controls_how_numbers_and_dates_are_shown_and_parsed()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
        try
        {
            var cut = Render<Ex05_Culture>();
            string? Value(string id) => cut.Find(id).GetAttribute("value");

            Assert.Equal("1,5", Value("#german"));
            Assert.Equal("1.5", Value("#number"));
            Assert.Equal("2026-12-31", Value("#date"));
            Assert.Equal("31.12.2026", Value("#text-date"));

            cut.Find("#german").Change("2,25");
            Assert.StartsWith("2.25 ", cut.Find("#out").TextContent);

            cut.Find("#number").Change("3.75");
            Assert.StartsWith("3.75 ", cut.Find("#out").TextContent);

            cut.Find("#date").Change("2027-01-02");
            Assert.EndsWith(" 2027-01-02", cut.Find("#out").TextContent);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void Events_bubble_unless_stopped()
    {
        var cut = Render<Ex06_Events>();

        cut.Find("#bubble").Click();
        cut.Find("#stop").Click();

        Assert.Equal("inner,outer,inner", cut.Find("#out").TextContent);
    }

    [Fact]
    public void Events_carry_arguments()
    {
        var cut = Render<Ex06_Events>();

        cut.Find("#point").Click(new MouseEventArgs { ClientX = 7, ShiftKey = true });
        cut.Find("#key").KeyDown("a");
        cut.Find("#key").KeyDown("Enter");

        Assert.StartsWith("x=7 shift=True,enter", cut.Find("#out").TextContent);
    }

    [Theory]
    [InlineData(false, "step 1")]
    [InlineData(true, "step 2")]
    public void Async_handler_renders_between_awaits_only_on_request(bool notify, string seen)
    {
        var first = new TaskCompletionSource();
        var second = new TaskCompletionSource();
        var cut = Render<Ex07_Async>(p => p
            .Add(x => x.FirstStep, () => first.Task)
            .Add(x => x.SecondStep, () => second.Task)
            .Add(x => x.NotifyBetween, notify));

        cut.Find("button").Click();
        Assert.Equal("step 1", cut.Find("#status").TextContent);

        first.SetResult();
        cut.WaitForAssertion(() => Assert.Equal(seen, cut.Find("#status").TextContent));

        second.SetResult();
        cut.WaitForAssertion(() => Assert.Equal("done", cut.Find("#status").TextContent));
    }

    [Fact]
    public async Task External_event_updates_the_component_through_InvokeAsync()
    {
        var notifier = new Notifier();
        Services.AddSingleton(notifier);
        var cut = Render<Ex08_Inbox>();

        await Task.Run(() => notifier.Publish("hello"), Xunit.TestContext.Current.CancellationToken);

        cut.WaitForAssertion(() => Assert.Equal("hello", cut.Find("#last").TextContent));
    }
}
