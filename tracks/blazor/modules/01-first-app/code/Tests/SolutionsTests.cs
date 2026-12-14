// Tests for the exercise solutions of blazor/01-first-app.
using Microsoft.AspNetCore.Components;
using Solutions;

namespace Tests;

public sealed class SolutionsTests : BunitContext
{
    [Fact]
    public void Exercise1_badge()
    {
        var cut = Render<S01_Badge>(p => p.Add(x => x.Text, "New").Add(x => x.Kind, "warn"));

        cut.MarkupMatches("<span class=\"badge badge-warn\">New</span>");
    }

    [Fact]
    public async Task Exercise2_email_encodes_the_name()
    {
        var html = await S02_Email.WelcomeAsync("<Ann>");

        Assert.Contains("<h1>Welcome, &lt;Ann&gt;</h1>", html);
    }

    [Fact]
    public async Task Exercise3_marker_types()
    {
        var (app, address) = await Examples.Ex04_RenderModeHost.StartAsync();
        await using var _ = app;
        using var http = new HttpClient { BaseAddress = address };
        var token = Xunit.TestContext.Current.CancellationToken;

        Assert.Empty(S03_Markers.RenderModes(await http.GetStringAsync("/static", token)));
        Assert.Equal(["server"], S03_Markers.RenderModes(await http.GetStringAsync("/server", token)));
    }

    [Fact]
    public void Exercise4_stepper_waits_for_interactivity()
    {
        Renderer.SetRendererInfo(new RendererInfo("Static", false));

        var cut = Render<S04_Stepper>();

        Assert.Equal("Connecting...", cut.Find("#loading").TextContent);
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Exercise4_stepper_steps_and_stops_at_the_minimum()
    {
        Renderer.SetRendererInfo(new RendererInfo("Server", true));
        var cut = Render<S04_Stepper>(p => p.Add(x => x.Step, 5).Add(x => x.Min, 10));

        Assert.True(cut.Find("#minus").HasAttribute("disabled"));
        cut.Find("#plus").Click();
        cut.Find("#plus").Click();
        cut.Find("#minus").Click();

        Assert.Equal("15", cut.Find("#value").TextContent);
    }
}
