---
title: "Exercises: QuickGrid"
lang: en
track: blazor
kind: library
doc: exercises
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Exercises: QuickGrid

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A search with a return to the first page

**Task:** a search field filters the table by name.

**Expected result:** after typing `02` the first page with the matches is shown.

<details><summary>Hint</summary>

`pagination.SetCurrentPageIndexAsync(0)`.

</details>

<details><summary>Solution</summary>

```razor
<input id="search" value="@search" @oninput="SearchAsync" />

<QuickGrid Items="Filtered" Pagination="pagination">
    <PropertyColumn Property="@(p => p.Name)" />
    <PropertyColumn Property="@(p => p.City)" />
</QuickGrid>

<Paginator State="pagination" />

@code {
    private readonly IQueryable<Examples.Person> people = Examples.People.Make(25).AsQueryable();
    private readonly PaginationState pagination = new() { ItemsPerPage = 10 };
    private string search = "";

    private IQueryable<Examples.Person> Filtered =>
        people.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

    private async Task SearchAsync(ChangeEventArgs e)
    {
        search = e.Value?.ToString() ?? "";
        await pagination.SetCurrentPageIndexAsync(0);
    }
}
```

File: [`S01_Search.razor`](code/Solutions/S01_Search.razor).

</details>

## 2. 🟢 Selecting a row

**Task:** a "select" button in each row, the name of the selected one under the table.

**Expected result:** a click in the second row shows `Person 002`.

<details><summary>Hint</summary>

`TemplateColumn` with `Context`.

</details>

<details><summary>Solution</summary>

```razor
<QuickGrid Items="people">
    <PropertyColumn Property="@(p => p.Name)" />
    <TemplateColumn Context="person">
        <button id="pick-@person.Id" @onclick="() => selected = person">select</button>
    </TemplateColumn>
</QuickGrid>

<p id="selected">@(selected?.Name ?? "nobody")</p>

@code {
    private readonly IQueryable<Examples.Person> people = Examples.People.Make(3).AsQueryable();
    private Examples.Person? selected;
}
```

File: [`S02_Select.razor`](code/Solutions/S02_Select.razor).

</details>

## 3. 🟡 Safe sorting

**Task:** apply the requested sorting to a query, letting only known names through.

**Expected result:** an unknown name sorts by `Id`.

<details><summary>Hint</summary>

A `switch` on the property name.

</details>

<details><summary>Solution</summary>

```csharp
using Examples;

namespace Solutions;

public static class S03_Sorting
{
    public static IQueryable<Person> Apply(IQueryable<Person> query, string? property, bool descending) =>
        property switch
        {
            "Name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "Salary" => descending ? query.OrderByDescending(p => p.Salary) : query.OrderBy(p => p.Salary),
            // Unknown names never reach the database.
            _ => query.OrderBy(p => p.Id)
        };
}
```

File: [`S03_Sorting.cs`](code/Solutions/S03_Sorting.cs).

</details>
