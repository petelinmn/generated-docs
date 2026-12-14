---
title: "Blazor: lifecycle — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: lifecycle — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [03 · Data binding and events](../03-data-binding-and-events/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Loading data, reacting to a new parameter, touching the DOM, stopping a timer — every action has its right place.

## The order of calls

**Code:** [`Ex01_Lifecycle.razor`](code/Examples/Ex01_Lifecycle.razor)

```razor
@implements IDisposable

<p>@Value</p>

@code {
    [Parameter] public int Value { get; set; }
    [Parameter, EditorRequired] public List<string> Log { get; set; } = default!;
    [Parameter] public Func<Task>? Load { get; set; }

    public override Task SetParametersAsync(ParameterView parameters)
    {
        // Log is read from the view: the properties are not assigned yet.
        parameters.GetValueOrDefault<List<string>>(nameof(Log))?.Add("SetParametersAsync");
        return base.SetParametersAsync(parameters);
    }

    protected override void OnInitialized() => Log.Add("OnInitialized");

    protected override async Task OnInitializedAsync()
    {
        Log.Add("OnInitializedAsync start");
        if (Load is not null)
        {
            await Load();
        }
        Log.Add("OnInitializedAsync end");
    }

    protected override void OnParametersSet() => Log.Add($"OnParametersSet Value={Value}");

    protected override bool ShouldRender()
    {
        Log.Add("ShouldRender");
        return true;
    }

    protected override void OnAfterRender(bool firstRender) =>
        Log.Add($"OnAfterRender firstRender={firstRender}");

    public void Dispose() => Log.Add("Dispose");
}
```

The log at the first render, while `Load` is not finished yet:

```text
SetParametersAsync | OnInitialized | OnInitializedAsync start | OnAfterRender firstRender=True
```

After `Load` completes:

```text
OnInitializedAsync end | OnParametersSet Value=1 | ShouldRender | OnAfterRender firstRender=False
```

A new parameter value:

```text
OnParametersSet Value=2 | ShouldRender | OnAfterRender firstRender=False
```

Note that the first render happened **before** `OnParametersSet`, and `ShouldRender` was not called for it.

```mermaid
flowchart TD
    A[SetParametersAsync] --> B{first time?}
    B -->|yes| C[OnInitialized / Async] --> D[OnParametersSet / Async]
    B -->|no| D
    D --> E[render] --> F[OnAfterRender / Async]
    F -.->|removed| G[Dispose]
```

## The loading state

**Code:** [`Ex02_AsyncInit.razor`](code/Examples/Ex02_AsyncInit.razor)

```razor
@if (items is null)
{
    <p class="loading">Loading...</p>
}
else
{
    <ul>
        @foreach (var item in items)
        {
            <li @key="item">@item</li>
        }
    </ul>
}

@code {
    [Parameter, EditorRequired] public Func<Task<string[]>> Load { get; set; } = default!;

    private string[]? items;

    protected override async Task OnInitializedAsync() => items = await Load();
}
```

At the first incomplete `await` Blazor renders the component as it is. The field is still `null`, so the markup must handle it, otherwise you get a `NullReferenceException`.

## Beginner mistakes

- ❌ Using data in markup without a `null` check → ✅ a "Loading" branch.
- ❌ Loading by a route parameter only in `OnInitialized` → ✅ the component is reused when the parameter changes: `OnParametersSet`.
- ❌ `async void OnInitialized()` → ✅ `async Task OnInitializedAsync()`.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
