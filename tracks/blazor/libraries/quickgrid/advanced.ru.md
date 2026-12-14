---
title: "QuickGrid — продвинутая теория"
lang: ru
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

# QuickGrid — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Шаблонные колонки и фильтр

**Код:** [`Ex02_Template.razor`](code/Examples/Ex02_Template.razor)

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

- `TemplateColumn` рисует что угодно; чтобы такая колонка сортировалась, задайте `SortBy` (`GridSort<T>`).
- `ColumnOptions` — всплывающая панель колонки, открывается кнопкой в заголовке. Фильтрацию QuickGrid не делает сам: вы меняете запрос `Items`.

## Данные с сервера

`ItemsProvider` получает, что именно нужно, и возвращает порцию и общее число:

**Код:** [`Ex03_Api.cs`](code/Examples/Ex03_Api.cs), [`Ex03_Provider.razor`](code/Examples/Ex03_Provider.razor)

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

Первый запрос примера — `skip=0 take=5 sort=- desc=False`.

## Entity Framework Core

Для `DbSet` подключают пакет `Microsoft.AspNetCore.Components.QuickGrid.EntityFrameworkAdapter` и `AddQuickGridEntityFrameworkAdapter()`: тогда запросы выполняются асинхронно. `DbContext` берите из фабрики ([DI и состояние](../../modules/09-dependency-injection-and-state/advanced.ru.md)).

## Лучшие практики

- Фильтруйте и сортируйте на стороне базы, а не в памяти.
- Передавайте `CancellationToken` из запроса дальше.
- Имя колонки сортировки сверяйте со списком разрешённых.

## Частые ошибки

- `ToList()` всей таблицы перед `Items`.
- Один и тот же `DbContext` на параллельные запросы.
- Игнорирование `request.Count`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Таблица с виртуализацией](../../recipes/data-grid-virtualization/advanced.ru.md)

## Источники

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
