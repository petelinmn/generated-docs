---
title: "QuickGrid — basics"
lang: en
track: blazor
kind: library
doc: basics
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [components](../../modules/02-components-and-razor/basics.en.md), [LINQ](../../../csharp/modules/07-linq/basics.en.md).

## Why it matters

A table is easy to write by hand, but sorting, pages and long lists take time. QuickGrid gives that out of the box.

## Installation

```bash
dotnet add package Microsoft.AspNetCore.Components.QuickGrid
```

```razor
@using Microsoft.AspNetCore.Components.QuickGrid
```

## Columns, sorting, pages

**Code:** [`Person.cs`](code/Examples/Person.cs), [`Ex01_Basic.razor`](code/Examples/Ex01_Basic.razor)

```csharp
namespace Examples;

public sealed record Person(int Id, string Name, string City, DateOnly Joined, decimal Salary);

public static class People
{
    public static IReadOnlyList<Person> Make(int count) =>
    [
        .. Enumerable.Range(1, count).Select(i => new Person(
            i,
            $"Person {i:000}",
            i % 3 == 0 ? "Riga" : i % 3 == 1 ? "Tallinn" : "Vilnius",
            new DateOnly(2020, 1, 1).AddDays(i),
            1000 + i * 37 % 900))
    ];
}
```

```razor
<QuickGrid Items="people" Pagination="pagination">
    <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
    <PropertyColumn Property="@(p => p.City)" Sortable="true" />
    <PropertyColumn Property="@(p => p.Joined)" Format="yyyy-MM-dd" Sortable="true" />
    <PropertyColumn Property="@(p => p.Salary)" Align="Align.End" Sortable="true" />
</QuickGrid>

<Paginator State="pagination" />

@code {
    private readonly IQueryable<Person> people = People.Make(25).AsQueryable();
    private readonly PaginationState pagination = new() { ItemsPerPage = 10 };
}
```

- `PropertyColumn` takes the value by an expression; the header is the property name by default.
- `Format` sets the value format, `Align` the alignment.
- `PaginationState` holds the page number and size, `Paginator` draws the switcher.

This example has 25 rows, 10 per page: the paginator shows "Page 1 of 3".

## Beginner mistakes

- Forgetting `Sortable="true"` on a column.
- Expecting `Items` to take a `List<T>`: it needs an `IQueryable<T>` (`AsQueryable()`).
- Looking for cell editing: there is none.

## Related materials

- [Advanced](advanced.en.md)

## Sources

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
