---
title: "QuickGrid — expert"
lang: en
track: blazor
kind: library
doc: expert
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Columns are child components that register themselves in the table; it collects them and draws the header and rows. For an `IQueryable<T>` the table adds sorting, `Skip` and `Take` to the query.

## Sorting and pages in the URL

In .NET 11 the headers of sortable columns and the paginator buttons are links. The application from the examples gives such addresses in a browser:

```text
/ssr?sort=Salary&direction=asc
/ssr?sort=Salary&direction=asc&page=2
```

So `Ex01_Basic` sorts and pages even on a static SSR page, without a circuit, and the state can be bookmarked. The parameter names are changed by `QueryParameterNameOptions`, which is needed when a page has two tables. The previous behaviour is brought back by the `AppContext` switch `Microsoft.AspNetCore.Components.QuickGrid.EnableUrlBasedQuickGridNavigationAndSorting`.

## Virtualization

**Code:** [`Ex04_Virtualized.razor`](code/Examples/Ex04_Virtualized.razor)

```razor
<div style="height: 300px; overflow-y: auto">
    <QuickGrid Items="people" Virtualize="true" ItemSize="40" ItemKey="@(p => p.Id)">
        <PropertyColumn Property="@(p => p.Name)" />
        <PropertyColumn Property="@(p => p.City)" />
    </QuickGrid>
</div>

@code {
    private readonly IQueryable<Person> people = People.Make(10_000).AsQueryable();
}
```

Of 10,000 rows a few dozen end up in the DOM. `ItemKey` gives a stable key of a row, `ItemSize` the expected height.

## Reference table

| `QuickGrid` parameter | Purpose |
|---|---|
| `Items`, `ItemsProvider` | data source (one of the two) |
| `Pagination` | paging state |
| `Virtualize`, `ItemSize`, `OverscanCount` | virtualization |
| `InitialItemIndex`, `AnchorMode` | scroll position |
| `ItemKey`, `ItemComparer` | matching rows |
| `OnRowClick`, `RowClass` | row click and style |
| `QueryParameterNameOptions` | URL parameter names |
| `Theme`, `Class` | appearance |

| Column | Parameters |
|---|---|
| `PropertyColumn` | `Property`, `Format`, `Title`, `Sortable`, `Align` |
| `TemplateColumn` | `ChildContent`, `SortBy`, `Title`, `Sortable` |

## Gotchas

### Gotcha: there are empty rows in `tbody`

With paging, on the last or incomplete page the table pads rows to the page size. A test counting `tbody tr` gets 10 with seven found records.

### Gotcha: `ColumnOptions` are not rendered

The content appears only after the panel is opened. In bUnit click the `.col-options-button` button first.

### Gotcha: the page after a filter

If there are fewer pages after filtering, return the paginator to the first one (`SetCurrentPageIndexAsync(0)`), see [exercise 1](exercises.en.md).

### Gotcha: your own `page` or `sort` parameter

The table uses these names in the URL; rename the conflicting parameters of your application.

## Trade-offs and alternatives

- **Your own table.** Full control, but sorting and virtualization are on you.
- **MudBlazor, Radzen and commercial grids.** More features, heavier and with their own look.
- **`Virtualize` without a table** for lists of cards.

## Interview questions

**1. How does `Items` differ from `ItemsProvider`?**

<details><summary>Answer</summary>

`Items` is a query that the table extends itself; `ItemsProvider` is your method that receives the range and sorting.

</details>

**2. How do you make a template column sortable?**

<details><summary>Answer</summary>

Set `SortBy` of type `GridSort<T>`.

</details>

**3. Is there built-in filtering?**

<details><summary>Answer</summary>

No: there is a place for filter elements (`ColumnOptions`), and you change the query.

</details>

**4. What changed in .NET 11 with navigation?**

<details><summary>Answer</summary>

Sorting and pages go through the URL by default and work in static SSR.

</details>

**5. How do two tables on a page not disturb each other?**

<details><summary>Answer</summary>

With different parameter names through `QueryParameterNameOptions`.

</details>

**6. Why does a `DbSet` need an adapter?**

<details><summary>Answer</summary>

So that queries run asynchronously with Entity Framework's means.

</details>

**7. What does `ItemKey` give?**

<details><summary>Answer</summary>

Stable matching of rows with data.

</details>

**8. When do you enable `Virtualize`?**

<details><summary>Answer</summary>

When there are many rows and scrolling is wanted instead of pages.

</details>

**9. How do you check that sorting happens on the server?**

<details><summary>Answer</summary>

Look at the requests: order and range must arrive at the provider and in SQL.

</details>

**10. How do you react to a row click?**

<details><summary>Answer</summary>

`OnRowClick` or a button in a template column.

</details>

## Related materials

- [15 · Rendering performance](../../modules/15-rendering-performance/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
