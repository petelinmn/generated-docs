---
title: "QuickGrid — базовая теория"
lang: ru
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

# QuickGrid — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [компоненты](../../modules/02-components-and-razor/basics.ru.md), [LINQ](../../../csharp/modules/07-linq/basics.ru.md).

## Зачем это нужно

Таблицу легко написать вручную, а вот сортировка, страницы и длинные списки занимают время. QuickGrid даёт это из коробки.

## Установка

```bash
dotnet add package Microsoft.AspNetCore.Components.QuickGrid
```

```razor
@using Microsoft.AspNetCore.Components.QuickGrid
```

## Колонки, сортировка, страницы

**Код:** [`Person.cs`](code/Examples/Person.cs), [`Ex01_Basic.razor`](code/Examples/Ex01_Basic.razor)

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

- `PropertyColumn` берёт значение по выражению; заголовок по умолчанию — имя свойства.
- `Format` задаёт формат значения, `Align` — выравнивание.
- `PaginationState` хранит номер и размер страницы, `Paginator` рисует переключатель.

В этом примере 25 строк по 10 на странице: пагинатор показывает «Page 1 of 3».

## Ошибки новичка

- Забыть `Sortable="true"` у колонки.
- Ждать, что `Items` примет `List<T>`: нужен `IQueryable<T>` (`AsQueryable()`).
- Искать редактирование ячеек: его нет.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
