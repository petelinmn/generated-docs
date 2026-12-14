---
title: "Exercises: rendering performance"
lang: en
track: blazor
kind: module
doc: exercises
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: rendering performance

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A price without extra renders

**Task:** a component shows a number with one decimal place and does not render until the visible text changes.

**Expected result:** the change 1.01 → 1.02 causes no render, 1.02 → 1.2 does.

<details><summary>Hint</summary>

Compare the formatted strings in `OnParametersSet`.

</details>

<details><summary>Solution</summary>

```razor
<span>@shown</span>

@code {
    [Parameter] public decimal Value { get; set; }

    private string shown = "";
    private bool changed;

    protected override void OnParametersSet()
    {
        var text = Value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        changed = text != shown;
        shown = text;
    }

    protected override bool ShouldRender() => changed;
}
```

File: [`S01_Price.razor`](code/Solutions/S01_Price.razor).

</details>

## 2. 🟡 A provider for virtualization

**Task:** turn a paged method `(skip, take)` into an `ItemsProviderDelegate<T>`.

**Expected result:** a request with `StartIndex` 10 and `Count` 3 returns items 10, 11, 12 and the total count.

<details><summary>Hint</summary>

`ItemsProviderRequest` has `StartIndex`, `Count` and `CancellationToken`.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace Solutions;

public static class S02_Pages
{
    public delegate Task<(IReadOnlyList<T> Items, int Total)> PageLoader<T>(
        int skip, int take, CancellationToken cancellationToken);

    public static ItemsProviderDelegate<T> From<T>(PageLoader<T> load) => async request =>
    {
        var (items, total) = await load(request.StartIndex, request.Count, request.CancellationToken);
        return new ItemsProviderResult<T>(items, total);
    };
}
```

File: [`S02_Pages.cs`](code/Solutions/S02_Pages.cs).

</details>

## 3. 🔴 Progress without thousands of renders

**Task:** a loop of 10,000 steps updates an indicator but renders only when the percentage changes.

**Expected result:** about a hundred renders instead of ten thousand.

<details><summary>Hint</summary>

Compare the new percentage with the old one and `await Task.Yield()` after `StateHasChanged`.

</details>

<details><summary>Solution</summary>

```razor
<button @onclick="RunAsync">run</button>
<progress max="100" value="@percent"></progress>

@code {
    [Parameter] public int Items { get; set; } = 10_000;

    private int percent;

    private async Task RunAsync()
    {
        for (var i = 1; i <= Items; i++)
        {
            var next = i * 100 / Items;
            if (next == percent)
            {
                continue;
            }
            percent = next;
            StateHasChanged();
            // Give the renderer a chance to send the update.
            await Task.Yield();
        }
    }
}
```

File: [`S03_Progress.razor`](code/Solutions/S03_Progress.razor).

</details>
