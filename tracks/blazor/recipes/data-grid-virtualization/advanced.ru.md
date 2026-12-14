---
title: "Таблица на 100 000 строк — готовое к работе решение"
lang: ru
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

# Таблица на 100 000 строк — готовое к работе решение

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Таблица с сортировкой и поиском

**Код:** [`Ex02_Grid.razor`](code/Examples/Ex02_Grid.razor)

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

Что здесь важно:

- поле поиска ждёт паузы 300 мс и отменяет предыдущее ожидание;
- после изменения условий вызывается `RefreshDataAsync`;
- `request.CancellationToken` передаётся в источник — устаревшие запросы прерываются;
- `TimeProvider` внедрён, чтобы задержку можно было проверить тестом.

`ProductStore` и `TimeProvider.System` регистрируют в `Program.cs`.

## Что происходит в браузере

| Действие | Запросы к источнику |
|---|---|
| набор `0009` по буквам | один: `0/32` с поиском `0009` |
| клик по заголовку «Price» | `0/32`, сортировка `Price`, поиск сохранён |

Адрес страницы меняется на `/grid?sort=Price&direction=asc`.

## Лучшие практики

- Сортируйте по устойчивому ключу: при равных ценах добавьте `Id`.
- Имя сортировки сверяйте со списком разрешённых.
- Показывайте общее число найденного и пустое состояние.

## Частые ошибки

- Запрос на каждую букву.
- Не переданный токен отмены.
- Сортировка по неуникальному полю: строки «прыгают» между окнами.

## Связанные материалы

- [Экспертное решение](expert.ru.md)
- [QuickGrid](../../libraries/quickgrid/advanced.ru.md)

## Источники

- [QuickGrid](https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0)
- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
