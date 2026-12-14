// Tests for the runnable examples of blazor/01-first-app.
using Examples;
using Microsoft.AspNetCore.Components;

namespace Tests;

public sealed class ExamplesTests : BunitContext
{
    [Fact]
    public void Greeting_shows_the_parameter_and_counts_clicks()
    {
        var cut = Render<Ex01_Greeting>(p => p.Add(x => x.Name, "Ann"));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal("Hello, Ann!", cut.Find("h1").TextContent);
        Assert.Equal("Clicked 2 times", cut.Find("p").TextContent);
    }

    [Fact]
    public async Task HtmlRenderer_produces_markup_without_event_handlers()
    {
        var html = await Ex02_HtmlRendering.RenderAsync<Ex01_Greeting>();

        Assert.Contains("<h1>Hello, Blazor!</h1>", html);
        Assert.Contains("<button>Click me</button>", html);
        Assert.DoesNotContain("onclick", html);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void RenderInfo_disables_the_button_until_interactive(bool interactive, bool disabled)
    {
        Renderer.SetRendererInfo(new RendererInfo(interactive ? "Server" : "Static", interactive));

        var cut = Render<Ex03_RenderInfo>();

        Assert.Equal(disabled, cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public async Task Static_and_server_pages_differ_only_by_the_marker()
    {
        var (app, address) = await Ex04_RenderModeHost.StartAsync();
        await using var _ = app;
        using var http = new HttpClient { BaseAddress = address };
        var token = Xunit.TestContext.Current.CancellationToken;

        var staticPage = await http.GetStringAsync("/static", token);
        var serverPage = await http.GetStringAsync("/server", token);

        // Both are prerendered on the server with the static renderer.
        Assert.Contains("renderer=Static interactive=False", staticPage);
        Assert.Contains("renderer=Static interactive=False", serverPage);
        // Only the interactive page carries a marker telling blazor.web.js to start a circuit.
        Assert.DoesNotContain("<!--Blazor:{\"type\"", staticPage);
        Assert.Contains("<!--Blazor:{\"type\":\"server\"", serverPage);
    }
}
