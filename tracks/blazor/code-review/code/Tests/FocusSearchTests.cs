// Task 03: each problem is shown on the original code and checked on the fixed one.
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Old = Original;
using New = Fixed;

public class FocusSearchTests : BunitContext
{
    private sealed class FakeModule : IJSObjectReference
    {
        public List<ElementReference> Focused { get; } = [];
        public int Disposed { get; private set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        {
            if (identifier == "focus" && args?[0] is ElementReference element)
            {
                Focused.Add(element);
            }
            return ValueTask.FromResult(default(TValue)!);
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
            InvokeAsync<TValue>(identifier, args);

        public ValueTask DisposeAsync()
        {
            Disposed++;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class FakeRuntime(FakeModule module) : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            ValueTask.FromResult((TValue)(object)module);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
            InvokeAsync<TValue>(identifier, args);
    }

    private readonly FakeModule _module = new();

    public FocusSearchTests() => Services.AddSingleton<IJSRuntime>(new FakeRuntime(_module));

    [Fact]
    public void The_original_focuses_an_element_that_does_not_exist_yet()
    {
        Render<Old.FocusSearch>();

        // the reference is still empty: its Id is assigned only when the element is rendered
        Assert.Null(Assert.Single(_module.Focused).Id);
    }

    [Fact]
    public void The_fixed_search_focuses_the_rendered_element()
    {
        var cut = Render<New.FocusSearch>();

        cut.WaitForAssertion(() => Assert.NotNull(Assert.Single(_module.Focused).Id));
    }

    [Fact]
    public async Task The_module_is_released_only_by_the_fixed_search()
    {
        Render<Old.FocusSearch>();
        await DisposeComponentsAsync();
        Assert.Equal(0, _module.Disposed);

        Render<New.FocusSearch>().WaitForAssertion(() => Assert.Single(_module.Focused, e => e.Id is not null));
        await DisposeComponentsAsync();
        Assert.Equal(1, _module.Disposed);
    }

    [Fact]
    public void The_original_reports_the_text_only_when_the_box_loses_focus()
    {
        var typed = new List<string>();
        var original = Render<Old.FocusSearch>(p => p.Add(c => c.OnSearch, text => typed.Add(text)));

        // the element has no handler for the input event at all
        Assert.Throws<MissingEventHandlerException>(() => original.Find("input").Input("tea"));
        Assert.Empty(typed);
        original.Find("input").Change("tea");
        Assert.Equal(["tea"], typed);
    }

    [Fact]
    public void The_fixed_search_reports_every_input()
    {
        var typed = new List<string>();
        var cut = Render<New.FocusSearch>(p => p.Add(c => c.OnSearch, text => typed.Add(text)));

        cut.Find("input").Input("t");
        cut.Find("input").Input("te");

        Assert.Equal(["t", "te"], typed);
    }
}
