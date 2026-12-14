---
title: "A table of 100,000 rows — the minimal solution"
lang: en
track: blazor
kind: recipe
doc: basics
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# A table of 100,000 rows — the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [rendering performance](../../modules/15-rendering-performance/basics.en.md).

## Why it matters

If you print a hundred thousand rows with a plain loop, the server builds a hundred thousand elements and the browser draws them. The user sees two dozen.

## The data source

The source takes a window and conditions and returns a portion and the total:

**Code:** [`ProductStore.cs`](code/Examples/ProductStore.cs)

```csharp
namespace Examples;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record ProductQuery(int Skip, int Take, string Search = "", string Sort = "Id", bool Descending = false);

public sealed record ProductPage(IReadOnlyList<Product> Items, int Total);

public sealed class ProductStore
{
    private readonly IReadOnlyList<Product> data =
        [.. Enumerable.Range(1, 100_000).Select(i => new Product(i, $"Product {i:000000}", i * 7 % 1000))];

    // Kept so that examples and tests can see what was really asked for.
    public List<ProductQuery> Log { get; } = [];

    public async Task<ProductPage> GetAsync(ProductQuery query, CancellationToken cancellationToken = default)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        Log.Add(query);

        var found = query.Search.Length == 0
            ? data
            : [.. data.Where(p => p.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase))];

        IEnumerable<Product> sorted = (query.Sort, query.Descending) switch
        {
            ("Name", false) => found.OrderBy(p => p.Name),
            ("Name", true) => found.OrderByDescending(p => p.Name),
            ("Price", false) => found.OrderBy(p => p.Price).ThenBy(p => p.Id),
            ("Price", true) => found.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            (_, true) => found.OrderByDescending(p => p.Id),
            _ => found
        };

        return new ProductPage([.. sorted.Skip(query.Skip).Take(query.Take)], found.Count);
    }
}
```

The `Log` is there to see what is really requested.

## The component

**Code:** [`Ex01_List.razor`](code/Examples/Ex01_List.razor)

```razor
@inject ProductStore Store

<div style="height: 400px; overflow-y: auto">
    <Virtualize ItemsProvider="LoadAsync" Context="product" ItemSize="30">
        <div style="height: 30px" @key="product.Id">@product.Name: @product.Price</div>
    </Virtualize>
</div>

@code {
    private async ValueTask<ItemsProviderResult<Product>> LoadAsync(ItemsProviderRequest request)
    {
        var page = await Store.GetAsync(
            new(request.StartIndex, request.Count), request.CancellationToken);
        return new(page.Items, page.Total);
    }
}
```

In a browser this gives such requests (`Skip/Take`):

| Action | Request |
|---|---|
| opening | `0/47` |
| scrolling to the middle | `49983/47` |

The DOM holds about fifty rows out of 100,000.

## Beginner mistakes

- A container without height and scrolling: all rows will be requested.
- An `ItemsProvider` that reads everything first and then slices.
- A CSS row height very different from `ItemSize`.

## Related materials

- [The advanced solution](advanced.en.md)

## Sources

- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
