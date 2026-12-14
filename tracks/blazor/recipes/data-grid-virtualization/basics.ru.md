---
title: "Таблица на 100 000 строк — минимальное решение"
lang: ru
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

# Таблица на 100 000 строк — минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [производительность рендеринга](../../modules/15-rendering-performance/basics.ru.md).

## Зачем это нужно

Если вывести сто тысяч строк обычным циклом, сервер построит сто тысяч элементов, а браузер будет их рисовать. Пользователь же видит два десятка.

## Источник данных

Источник принимает окно и условия и возвращает порцию и общее число:

**Код:** [`ProductStore.cs`](code/Examples/ProductStore.cs)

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

Журнал `Log` нужен, чтобы видеть, что на самом деле запрашивается.

## Компонент

**Код:** [`Ex01_List.razor`](code/Examples/Ex01_List.razor)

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

В браузере это даёт такие запросы (`Skip/Take`):

| Действие | Запрос |
|---|---|
| открытие | `0/47` |
| прокрутка в середину | `49983/47` |

В DOM при этом около пятидесяти строк из 100 000.

## Ошибки новичка

- Контейнер без высоты и прокрутки: будут запрошены все строки.
- `ItemsProvider`, который сначала читает всё, а потом режет.
- Высота строки в CSS сильно отличается от `ItemSize`.

## Связанные материалы

- [Продвинутое решение](advanced.ru.md)

## Источники

- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
