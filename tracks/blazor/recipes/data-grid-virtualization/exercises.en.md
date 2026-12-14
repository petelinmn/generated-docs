---
title: "Exercises: a large table"
lang: en
track: blazor
kind: recipe
doc: exercises
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Exercises: a large table

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟡 Seek pagination

**Task:** return the next portion after a "price, identifier" pair without `Skip`.

**Expected result:** portions follow each other without repeats.

<details><summary>Hint</summary>

The condition: the price is greater, or equal and the `Id` is greater.

</details>

<details><summary>Solution</summary>

```csharp
using Examples;

namespace Solutions;

public static class S01_Keyset
{
    // The next page starts after the last seen (Price, Id) pair; nothing is skipped by counting.
    public static IQueryable<Product> After(
        IQueryable<Product> products, decimal price, int id, int take) =>
        products
            .Where(p => p.Price > price || (p.Price == price && p.Id > id))
            .OrderBy(p => p.Price).ThenBy(p => p.Id)
            .Take(take);
}
```

File: [`S01_Keyset.cs`](code/Solutions/S01_Keyset.cs).

</details>

## 2. 🟡 Debounce as a class

**Task:** move the delay out of the component into a reusable class.

**Expected result:** of several quick calls the last one runs.

<details><summary>Hint</summary>

A `CancellationTokenSource` per call and `Task.Delay` with `TimeProvider`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S02_Debouncer(TimeProvider time, TimeSpan delay) : IDisposable
{
    private CancellationTokenSource? pending;

    public async Task RunAsync(Func<Task> action)
    {
        pending?.Cancel();
        pending = new CancellationTokenSource();
        var token = pending.Token;
        try
        {
            await Task.Delay(delay, time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        await action();
    }

    public void Dispose() => pending?.Cancel();
}
```

File: [`S02_Debouncer.cs`](code/Solutions/S02_Debouncer.cs).

</details>

## 3. 🟢 An empty state

**Task:** show "Nothing found" when the list is empty.

**Expected result:** a message instead of an empty area.

<details><summary>Hint</summary>

`EmptyContent` of `Virtualize`.

</details>

<details><summary>Solution</summary>

```razor
<div style="height: 200px; overflow-y: auto">
    <Virtualize Items="Items" Context="item">
        <ItemContent><div @key="item">@item</div></ItemContent>
        <EmptyContent><p id="empty">Nothing found</p></EmptyContent>
    </Virtualize>
</div>

@code {
    [Parameter, EditorRequired] public ICollection<string> Items { get; set; } = [];
}
```

File: [`S03_EmptyList.razor`](code/Solutions/S03_EmptyList.razor).

</details>
