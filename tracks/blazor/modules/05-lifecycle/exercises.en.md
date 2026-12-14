---
title: "Exercises: lifecycle"
lang: en
track: blazor
kind: module
doc: exercises
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: lifecycle

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟡 A loader with retry

**Task:** "loading", "error" with a retry button and "data" through a template.

**Expected result:** on `HttpRequestException` a message is shown, after retry — the data.

<details><summary>Hint</summary>

`@typeparam T`, one `LoadAsync` method for initialization and the button.

</details>

<details><summary>Solution</summary>

```razor
@typeparam T

@if (error is not null)
{
    <p class="error">@error</p>
    <button @onclick="LoadAsync">Retry</button>
}
else if (!loaded)
{
    <p class="loading">Loading...</p>
}
else
{
    @ChildContent(data!)
}

@code {
    [Parameter, EditorRequired] public Func<Task<T>> Load { get; set; } = default!;
    [Parameter, EditorRequired] public RenderFragment<T> ChildContent { get; set; } = default!;

    private T? data;
    private bool loaded;
    private string? error;

    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        error = null;
        loaded = false;
        try
        {
            data = await Load();
            loaded = true;
        }
        catch (HttpRequestException ex)
        {
            error = ex.Message;
        }
    }
}
```

File: [`S01_Loader.razor`](code/Solutions/S01_Loader.razor).

</details>

## 2. 🟡 A countdown

**Task:** decrease a number every second, raise an event at zero and free the timer.

**Expected result:** the event is raised exactly once.

<details><summary>Hint</summary>

`TimeProvider.CreateTimer` and `InvokeAsync`.

</details>

<details><summary>Solution</summary>

```razor
@implements IDisposable
@inject TimeProvider Time

<p>@left</p>

@code {
    [Parameter] public int Seconds { get; set; } = 3;
    [Parameter] public EventCallback OnFinished { get; set; }

    private int left;
    private ITimer? timer;

    protected override void OnInitialized()
    {
        left = Seconds;
        var second = TimeSpan.FromSeconds(1);
        timer = Time.CreateTimer(_ => _ = InvokeAsync(TickAsync), null, second, second);
    }

    private async Task TickAsync()
    {
        if (left == 0)
        {
            return;
        }

        left--;
        StateHasChanged();
        if (left == 0)
        {
            timer?.Dispose();
            await OnFinished.InvokeAsync();
        }
    }

    public void Dispose() => timer?.Dispose();
}
```

File: [`S02_Countdown.razor`](code/Solutions/S02_Countdown.razor).

</details>

## 3. 🟢 A change counter

**Task:** count how many times `Key` really changed.

**Expected result:** changing `Note` does not increase the counter.

<details><summary>Hint</summary>

Remember the previous value in `OnParametersSet`.

</details>

<details><summary>Solution</summary>

```razor
<p>@Key: @changes</p>

@code {
    [Parameter, EditorRequired] public string Key { get; set; } = "";
    [Parameter] public string? Note { get; set; }

    private string? previous;
    private int changes;

    protected override void OnParametersSet()
    {
        if (previous is not null && previous != Key)
        {
            changes++;
        }
        previous = Key;
    }
}
```

File: [`S03_ChangeCounter.razor`](code/Solutions/S03_ChangeCounter.razor).

</details>

## 4. 🟢 Focus on open

**Task:** focus a field after it appears in the DOM.

**Expected result:** one focus call.

<details><summary>Hint</summary>

`ElementReference` and `OnAfterRenderAsync`.

</details>

<details><summary>Solution</summary>

```razor
<input @ref="input" />

@code {
    private ElementReference input;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await input.FocusAsync();
        }
    }
}
```

File: [`S04_AutoFocus.razor`](code/Solutions/S04_AutoFocus.razor).

</details>
