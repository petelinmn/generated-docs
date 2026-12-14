// Example: supplying persisted state and the renderer information.
// Module: blazor/libraries/bunit (expert)
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components;

namespace Examples;

public sealed class Ex04_EnvironmentTests : BunitContext
{
    [Fact]
    public async Task Disposing_the_components_is_part_of_the_test()
    {
        // After disposal cut.Instance throws, so the reference is taken first.
        var component = Render<Disposable>().Instance;

        await DisposeComponentsAsync();

        Assert.True(component.Disposed);
    }

    [Fact]
    public void Persisted_state_can_be_supplied()
    {
        var state = AddBunitPersistentComponentState();
        state.Persist("visits", 42);

        var cut = Render<Visits>();

        Assert.Equal("42", cut.Find("#count").TextContent);

        // Play the end of prerendering and read what the component saved.
        state.TriggerOnPersisting();
        Assert.True(state.TryTake<int>("visits", out var saved));
        Assert.Equal(42, saved);
    }

    [Fact]
    public void The_renderer_info_is_set_by_the_test()
    {
        SetRendererInfo(new RendererInfo("Server", isInteractive: false));

        var cut = Render<Where>();

        cut.MarkupMatches("<p>static</p>");
    }
}
