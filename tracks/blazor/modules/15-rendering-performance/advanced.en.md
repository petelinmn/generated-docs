---
title: "Blazor: performance — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: performance — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## ShouldRender

`ShouldRender` is called before every render except the first. Immutable data makes the decision easy: a new reference means a new value.

**Code:** [`Ex02_Product.cs`](code/Examples/Ex02_Product.cs), [`Ex02_Row.razor`](code/Examples/Ex02_Row.razor)

```csharp
namespace Examples;

public sealed record Ex02_Product(int Id, string Name, decimal Price);
```

```razor
<li>@Item.Name: @Item.Price (renders: @(++renders))</li>

@code {
    [Parameter, EditorRequired] public Ex02_Product Item { get; set; } = default!;

    private Ex02_Product? shown;
    private bool changed;
    private int renders;

    // A record is immutable here, so a new reference means new data.
    protected override void OnParametersSet()
    {
        changed = !ReferenceEquals(shown, Item);
        shown = Item;
    }

    protected override bool ShouldRender() => changed;
}
```

## Keys in lists

Without `@key` Blazor matches list elements by position, and after a reorder components receive someone else's data. With `@key` an instance moves together with its data:

**Code:** [`Ex02_List.razor`](code/Examples/Ex02_List.razor)

```razor
<button id="reverse" @onclick="() => items.Reverse()">reverse</button>
<button id="raise" @onclick="Raise">raise the first price</button>

<ul>
    @foreach (var item in items)
    {
        <Ex02_Row @key="item.Id" Item="item" />
    }
</ul>

@code {
    private readonly List<Ex02_Product> items = [new(1, "Tea", 3), new(2, "Coffee", 5)];

    private void Raise() => items[0] = items[0] with { Price = items[0].Price + 1 };
}
```

The "reverse" button changes the order of rows, but none renders again: the instances and the data references are the same. A key must be stable and unique among siblings: an identifier from the database, not an index.

## Virtualization

`Virtualize` keeps in the DOM only the visible rows and a small reserve. Data can be given whole (`Items`) or loaded in portions (`ItemsProvider`):

**Code:** [`Ex03_Virtualized.razor`](code/Examples/Ex03_Virtualized.razor)

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize ItemsProvider="Load" Context="number" ItemSize="32">
        <ItemContent>
            <div class="row" @key="number">Row @number</div>
        </ItemContent>
        <Placeholder>
            <div class="row">…</div>
        </Placeholder>
    </Virtualize>
</div>

@code {
    private const int Total = 100_000;

    private ValueTask<ItemsProviderResult<int>> Load(ItemsProviderRequest request)
    {
        var count = Math.Min(request.Count, Total - request.StartIndex);
        var items = Enumerable.Range(request.StartIndex, count);
        return ValueTask.FromResult(new ItemsProviderResult<int>(items, Total));
    }
}
```

- The parent needs a limited height and scrolling, otherwise all rows are "visible".
- `ItemSize` is the expected row height in pixels (50 by default). In .NET 11 the component measures rows and does not require equal heights.
- `OverscanCount` is the reserve of rows beyond the edges; in .NET 11 the default is 15.

## Less work per row

- A component per row is convenient, but every component costs memory and calls; in very large tables use a `RenderFragment` without an instance of its own.
- Do not create new objects and delegates in a row without need.
- For shared constant values use a cascade with `IsFixed="true"`.

## Best practices

- First find what renders needlessly.
- Make parameters simple or immutable.
- Load data in portions, on the server too.

## Common mistakes

- `@key="index"`.
- A `ShouldRender` that forgets one of the changing fields.
- `Virtualize` inside a container without a height.

## Related materials

- [Expert](expert.en.md)
- [Templated components](../04-component-composition/advanced.en.md)

## Sources

- [Performance: rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
- [`@key`](https://learn.microsoft.com/aspnet/core/blazor/components/element-component-model-relationships?view=aspnetcore-11.0)
