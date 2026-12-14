---
title: "QuickGrid — advanced"
lang: en
track: blazor
kind: library
doc: advanced
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Template columns and a filter

**Code:** [`Ex02_Template.razor`](code/Examples/Ex02_Template.razor)

```razor
<QuickGrid Items="Filtered">
    <TemplateColumn Title="Person" SortBy="byCityThenName">
        <ChildContent Context="person">
            <strong>@person.Name</strong> (@person.City)
        </ChildContent>
    </TemplateColumn>
    <PropertyColumn Property="@(p => p.Salary)">
        <ColumnOptions>
            <input id="city" @bind="city" @bind:event="oninput" placeholder="city" />
        </ColumnOptions>
    </PropertyColumn>
</QuickGrid>

@code {
    private readonly IQueryable<Person> people = People.Make(9).AsQueryable();
    private string city = "";

    private IQueryable<Person> Filtered =>
        people.Where(p => p.City.StartsWith(city, StringComparison.OrdinalIgnoreCase));

    private readonly GridSort<Person> byCityThenName =
        GridSort<Person>.ByAscending(p => p.City).ThenAscending(p => p.Name);
}
```

- `TemplateColumn` draws anything; for such a column to sort, set `SortBy` (`GridSort<T>`).
- `ColumnOptions` is a popup panel of a column, opened with a button in the header. QuickGrid does not filter by itself: you change the `Items` query.

## Data from a server

`ItemsProvider` receives what exactly is needed and returns a portion and the total:

**Code:** [`Ex03_Api.cs`](code/Examples/Ex03_Api.cs), [`Ex03_Provider.razor`](code/Examples/Ex03_Provider.razor)

```csharp
namespace Examples;

public sealed record Page<T>(IReadOnlyList<T> Items, int Total);

public sealed class PeopleApi
{
    private readonly IReadOnlyList<Person> data = People.Make(1000);

    public List<string> Requests { get; } = [];

    public Task<Page<Person>> GetAsync(
        int skip, int take, string? sortBy, bool descending, CancellationToken cancellationToken = default)
    {
        Requests.Add($"skip={skip} take={take} sort={sortBy ?? "-"} desc={descending}");

        IEnumerable<Person> query = sortBy switch
        {
            "Name" => descending ? data.OrderByDescending(p => p.Name) : data.OrderBy(p => p.Name),
            "Salary" => descending ? data.OrderByDescending(p => p.Salary) : data.OrderBy(p => p.Salary),
            _ => data
        };
        return Task.FromResult(new Page<Person>([.. query.Skip(skip).Take(take)], data.Count));
    }
}
```

```razor
@inject PeopleApi Api

<QuickGrid ItemsProvider="provider" Pagination="pagination">
    <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
    <PropertyColumn Property="@(p => p.Salary)" Sortable="true" />
</QuickGrid>

<Paginator State="pagination" />

@code {
    private readonly PaginationState pagination = new() { ItemsPerPage = 5 };
    private GridItemsProvider<Person> provider = default!;

    protected override void OnInitialized() => provider = async request =>
    {
        var sort = request.GetSortByProperties().FirstOrDefault();
        var page = await Api.GetAsync(
            request.StartIndex,
            request.Count ?? pagination.ItemsPerPage,
            sort.PropertyName,
            sort.Direction == SortDirection.Descending,
            request.CancellationToken);

        return GridItemsProviderResult.From(page.Items.ToList(), page.Total);
    };
}
```

The first request of the example is `skip=0 take=5 sort=- desc=False`.

## Entity Framework Core

For a `DbSet` add the `Microsoft.AspNetCore.Components.QuickGrid.EntityFrameworkAdapter` package and `AddQuickGridEntityFrameworkAdapter()`: then queries run asynchronously. Take the `DbContext` from a factory ([DI and state](../../modules/09-dependency-injection-and-state/advanced.en.md)).

## Best practices

- Filter and sort on the database side, not in memory.
- Pass the request's `CancellationToken` on.
- Check the sort column name against an allow list.

## Common mistakes

- `ToList()` of the whole table before `Items`.
- One `DbContext` for concurrent queries.
- Ignoring `request.Count`.

## Related materials

- [Expert](expert.en.md)
- [A virtualized table](../../recipes/data-grid-virtualization/advanced.en.md)

## Sources

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
