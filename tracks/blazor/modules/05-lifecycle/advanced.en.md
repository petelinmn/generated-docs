---
title: "Blazor: lifecycle — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: lifecycle — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Parameter changes and cancellation

`OnParametersSetAsync` is called even when the parameter you care about did not change. Remember the key and cancel the previous request.

**Code:** [`Ex03_ParametersSet.razor`](code/Examples/Ex03_ParametersSet.razor)

```razor
@implements IDisposable

<p id="result">@result</p>

@code {
    [Parameter] public int Id { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter, EditorRequired] public Func<int, CancellationToken, Task<string>> Load { get; set; } = default!;

    private int? loadedId;
    private string result = "";
    private CancellationTokenSource? cts;

    protected override async Task OnParametersSetAsync()
    {
        if (loadedId == Id)
        {
            return;                     // only Title changed, nothing to reload
        }
        loadedId = Id;

        cts?.Cancel();
        cts?.Dispose();
        var current = cts = new CancellationTokenSource();
        result = "...";
        try
        {
            var value = await Load(Id, current.Token);
            if (!current.IsCancellationRequested)
            {
                result = value;         // a late answer must not overwrite a newer one
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        cts?.Cancel();
        cts?.Dispose();
    }
}
```

If the answer for `Id=1` arrives after the one for `Id=2`, the result of the second request stays on the screen.

## `OnAfterRender`

**Code:** [`Ex04_AfterRender.razor`](code/Examples/Ex04_AfterRender.razor)

```razor
<p id="renders">@message</p>

@code {
    private string message = "first";
    private int renders;

    protected override void OnAfterRender(bool firstRender)
    {
        renders++;
        // Without the guard StateHasChanged here would render forever.
        if (firstRender)
        {
            message = "second";
            StateHasChanged();
        }
    }

    public int Renders => renders;
}
```

- `firstRender` is `true` only once.
- Changes made here are not rendered by themselves: `StateHasChanged` is needed, and always under a condition, or you get a loop.
- This is where JavaScript libraries are initialized and focus is set (`ElementReference.FocusAsync`).

## Disposal

**Code:** [`Ex05_Timer.razor`](code/Examples/Ex05_Timer.razor)

```razor
@implements IAsyncDisposable
@inject TimeProvider Time

<p id="ticks">@ticks</p>

@code {
    private int ticks;
    private PeriodicTimer? timer;
    private Task loop = Task.CompletedTask;

    protected override void OnInitialized()
    {
        timer = new PeriodicTimer(TimeSpan.FromSeconds(1), Time);
        loop = RunAsync(timer);
    }

    private async Task RunAsync(PeriodicTimer source)
    {
        while (await source.WaitForNextTickAsync())
        {
            ticks++;
            await InvokeAsync(StateHasChanged);
        }
    }

    public async ValueTask DisposeAsync()
    {
        timer?.Dispose();      // makes WaitForNextTickAsync return false
        await loop;
    }
}
```

`TimeProvider` is registered in DI (`builder.Services.AddSingleton(TimeProvider.System)`) and replaced in checks. `DisposeAsync` stops the timer first and then awaits the loop. A component is disposed when it leaves the tree:

**Code:** [`Ex05_Host.razor`](code/Examples/Ex05_Host.razor)

```razor
<button @onclick="() => show = !show">toggle</button>
@if (show)
{
    <Ex01_Lifecycle Log="Log" Value="1" />
}

@code {
    [Parameter, EditorRequired] public List<string> Log { get; set; } = default!;

    private bool show = true;
}
```

## Best practices

- Unsubscribe whatever you subscribed, stop whatever you started.
- Pass a `CancellationToken` to long operations and cancel it in `Dispose`.
- Do not do heavy work in `OnParametersSet` without checking that the input changed.
- Call JavaScript only from `OnAfterRenderAsync` and handlers.

## Common mistakes

- ❌ `StateHasChanged` in `OnAfterRender` without a condition → ✅ `if (firstRender)`.
- ❌ Subscribing to a singleton's event without unsubscribing → ✅ `IDisposable`.
- ❌ Expecting `Dispose` to interrupt an `await` in progress → ✅ cancel with a token and check.

## Comparison with other tracks

| Stage | Blazor | React | Angular |
|---|---|---|---|
| Initialization | `OnInitialized` | `useEffect` with `[]` | `ngOnInit` |
| New inputs | `OnParametersSet` | effect dependencies | `ngOnChanges`, signals |
| DOM ready | `OnAfterRender` | `useEffect` | `afterNextRender` |
| Cleanup | `Dispose` | cleanup function | `DestroyRef` |

## Related materials

- [Expert](expert.en.md)
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
