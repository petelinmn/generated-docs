---
title: "Упражнения: QuickGrid"
lang: ru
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

# Упражнения: QuickGrid

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Поиск с возвратом на первую страницу

**Задача:** поле поиска фильтрует таблицу по имени.

**Ожидаемый результат:** после ввода `02` показана первая страница с найденными.

<details><summary>Подсказка</summary>

`pagination.SetCurrentPageIndexAsync(0)`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S01_Search.razor`](code/Solutions/S01_Search.razor).

</details>

## 2. 🟢 Выбор строки

**Задача:** в каждой строке кнопка «select», под таблицей — имя выбранного.

**Ожидаемый результат:** клик во второй строке показывает `Person 002`.

<details><summary>Подсказка</summary>

`TemplateColumn` с `Context`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S02_Select.razor`](code/Solutions/S02_Select.razor).

</details>

## 3. 🟡 Безопасная сортировка

**Задача:** примените запрошенную сортировку к запросу, пропуская только известные имена.

**Ожидаемый результат:** неизвестное имя сортирует по `Id`.

<details><summary>Подсказка</summary>

`switch` по имени свойства.

</details>

<details><summary>Решение</summary>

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

Файл: [`S03_Sorting.cs`](code/Solutions/S03_Sorting.cs).

</details>
