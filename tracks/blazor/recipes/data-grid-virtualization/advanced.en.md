---
title: "A table of 100,000 rows — the production-ready solution"
lang: en
track: blazor
kind: recipe
doc: advanced
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# A table of 100,000 rows — the production-ready solution

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## A table with sorting and search

**Code:** [`Ex02_Grid.razor`](code/Examples/Ex02_Grid.razor)

```razor
@implements IDisposable
@inject ProductStore Store
@inject TimeProvider Time

<input id="search" placeholder="Search" @oninput="OnSearchAsync" />
<p id="total">Found: @total</p>

<div style="height: 400px; overflow-y: auto">
    <QuickGrid @ref="grid" ItemsProvider="provider" Virtualize="true" ItemSize="30" ItemKey="@(p => p.Id)">
        <PropertyColumn Property="@(p => p.Id)" Sortable="true" />
        <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
        <PropertyColumn Property="@(p => p.Price)" Sortable="true" />
    </QuickGrid>
</div>

@code {
    private QuickGrid<Product> grid = default!;
    private GridItemsProvider<Product> provider = default!;
    private CancellationTokenSource? typing;
    private string search = "";
    private int total;

    protected override void OnInitialized() => provider = async request =>
    {
        var sort = request.GetSortByProperties().FirstOrDefault();
        var page = await Store.GetAsync(
            new(request.StartIndex, request.Count ?? 100, search,
                sort.PropertyName ?? "Id", sort.Direction == SortDirection.Descending),
            request.CancellationToken);

        if (total != page.Total)
        {
            total = page.Total;
            StateHasChanged();
        }
        return GridItemsProviderResult.From(page.Items.ToList(), page.Total);
    };

    private async Task OnSearchAsync(ChangeEventArgs e)
    {
        typing?.Cancel();
        typing = new CancellationTokenSource();
        var token = typing.Token;
        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(300), Time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        search = e.Value?.ToString() ?? "";
        await grid.RefreshDataAsync();
    }

    public void Dispose() => typing?.Cancel();
}
```

What matters here:

- the search field waits for a 300 ms pause and cancels the previous wait;
- after the conditions change, `RefreshDataAsync` is called;
- `request.CancellationToken` is passed into the source, so stale requests are interrupted;
- `TimeProvider` is injected so that the delay can be checked by a test.

`ProductStore` and `TimeProvider.System` are registered in `Program.cs`.

## What happens in the browser

| Action | Requests to the source |
|---|---|
| typing `0009` letter by letter | one: `0/32` with the search `0009` |
| a click on the "Price" header | `0/32`, sorting by `Price`, the search kept |

The page address changes to `/grid?sort=Price&direction=asc`.

## Best practices

- Sort by a stable key: add `Id` when prices are equal.
- Check the sort name against an allow list.
- Show the total found and an empty state.

## Common mistakes

- A request on every letter.
- A cancellation token that is not passed on.
- Sorting by a non-unique field: rows "jump" between windows.

## Related materials

- [The expert solution](expert.en.md)
- [QuickGrid](../../libraries/quickgrid/advanced.en.md)

## Sources

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
