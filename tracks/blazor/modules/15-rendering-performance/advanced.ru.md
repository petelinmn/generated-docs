---
title: "Blazor: производительность — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: производительность — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## ShouldRender

`ShouldRender` вызывается перед каждым рендером, кроме первого. Чтобы решить, нужно ли рисовать, удобны неизменяемые данные: новая ссылка означает новое значение.

**Код:** [`Ex02_Product.cs`](code/Examples/Ex02_Product.cs), [`Ex02_Row.razor`](code/Examples/Ex02_Row.razor)

```csharp
namespace Examples;

public sealed record Ex02_Product(int Id, string Name, decimal Price);
```

```razor
<li>@Item.Name: @Item.Price (renders: @(++renders))</li>

@code {
    [Parameter, EditorRequired] public Ex02_Product Item { get; set; } = default!;

    private Ex02_Product? shown;
    private bool changed;
    private int renders;

    // A record is immutable here, so a new reference means new data.
    protected override void OnParametersSet()
    {
        changed = !ReferenceEquals(shown, Item);
        shown = Item;
    }

    protected override bool ShouldRender() => changed;
}
```

## Ключи в списках

Без `@key` Blazor сопоставляет элементы списка по позиции, и после перестановки компоненты получают чужие данные. С `@key` экземпляр переезжает вместе со своими данными:

**Код:** [`Ex02_List.razor`](code/Examples/Ex02_List.razor)

```razor
<button id="reverse" @onclick="() => items.Reverse()">reverse</button>
<button id="raise" @onclick="Raise">raise the first price</button>

<ul>
    @foreach (var item in items)
    {
        <Ex02_Row @key="item.Id" Item="item" />
    }
</ul>

@code {
    private readonly List<Ex02_Product> items = [new(1, "Tea", 3), new(2, "Coffee", 5)];

    private void Raise() => items[0] = items[0] with { Price = items[0].Price + 1 };
}
```

Кнопка «reverse» меняет порядок строк, но ни одна не рендерится заново: экземпляры и ссылки на данные те же. Ключ должен быть устойчивым и уникальным среди соседей — идентификатор из базы, а не индекс.

## Виртуализация

`Virtualize` держит в DOM только видимые строки и небольшой запас. Данные можно отдать целиком (`Items`) или подгружать порциями (`ItemsProvider`):

**Код:** [`Ex03_Virtualized.razor`](code/Examples/Ex03_Virtualized.razor)

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize ItemsProvider="Load" Context="number" ItemSize="32">
        <ItemContent>
            <div class="row" @key="number">Row @number</div>
        </ItemContent>
        <Placeholder>
            <div class="row">…</div>
        </Placeholder>
    </Virtualize>
</div>

@code {
    private const int Total = 100_000;

    private ValueTask<ItemsProviderResult<int>> Load(ItemsProviderRequest request)
    {
        var count = Math.Min(request.Count, Total - request.StartIndex);
        var items = Enumerable.Range(request.StartIndex, count);
        return ValueTask.FromResult(new ItemsProviderResult<int>(items, Total));
    }
}
```

- Родителю нужна ограниченная высота и прокрутка, иначе «видимыми» окажутся все строки.
- `ItemSize` — ожидаемая высота строки в пикселях (по умолчанию 50). В .NET 11 компонент измеряет строки и не требует одинаковой высоты.
- `OverscanCount` — запас строк за краями; в .NET 11 по умолчанию 15.

## Меньше работы на строку

- Один компонент на строку удобен, но каждый компонент стоит памяти и вызовов; в очень больших таблицах используйте `RenderFragment` без своего экземпляра.
- Не создавайте в строке новые объекты и делегаты без необходимости.
- Для общих неизменных значений используйте каскад с `IsFixed="true"`.

## Лучшие практики

- Сначала найдите, что рендерится лишний раз.
- Делайте параметры простыми или неизменяемыми.
- Подгружайте данные порциями и на сервере.

## Частые ошибки

- `@key="index"`.
- `ShouldRender`, который забывает про одно из изменяющихся полей.
- `Virtualize` внутри контейнера без высоты.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Шаблонные компоненты](../04-component-composition/advanced.ru.md)

## Источники

- [Performance: rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
- [`@key`](https://learn.microsoft.com/aspnet/core/blazor/components/element-component-model-relationships?view=aspnetcore-11.0)
