---
title: "Упражнения: производительность рендеринга"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: производительность рендеринга

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Цена без лишних рендеров

**Задача:** компонент показывает число с одним знаком после запятой и не рендерится, пока видимый текст не изменился.

**Ожидаемый результат:** переход 1.01 → 1.02 не вызывает рендер, 1.02 → 1.2 вызывает.

<details><summary>Подсказка</summary>

Сравнивайте отформатированные строки в `OnParametersSet`.

</details>

<details><summary>Решение</summary>

```razor
<span>@shown</span>

@code {
    [Parameter] public decimal Value { get; set; }

    private string shown = "";
    private bool changed;

    protected override void OnParametersSet()
    {
        var text = Value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        changed = text != shown;
        shown = text;
    }

    protected override bool ShouldRender() => changed;
}
```

Файл: [`S01_Price.razor`](code/Solutions/S01_Price.razor).

</details>

## 2. 🟡 Поставщик для виртуализации

**Задача:** превратите постраничный метод `(skip, take)` в `ItemsProviderDelegate<T>`.

**Ожидаемый результат:** запрос с `StartIndex` 10 и `Count` 3 возвращает элементы 10, 11, 12 и общее число.

<details><summary>Подсказка</summary>

`ItemsProviderRequest` содержит `StartIndex`, `Count` и `CancellationToken`.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace Solutions;

public static class S02_Pages
{
    public delegate Task<(IReadOnlyList<T> Items, int Total)> PageLoader<T>(
        int skip, int take, CancellationToken cancellationToken);

    public static ItemsProviderDelegate<T> From<T>(PageLoader<T> load) => async request =>
    {
        var (items, total) = await load(request.StartIndex, request.Count, request.CancellationToken);
        return new ItemsProviderResult<T>(items, total);
    };
}
```

Файл: [`S02_Pages.cs`](code/Solutions/S02_Pages.cs).

</details>

## 3. 🔴 Прогресс без тысяч рендеров

**Задача:** цикл из 10 000 шагов обновляет индикатор, но рендерит только при смене процента.

**Ожидаемый результат:** около ста рендеров вместо десяти тысяч.

<details><summary>Подсказка</summary>

Сравнивайте новый процент с прежним и после `StateHasChanged` делайте `await Task.Yield()`.

</details>

<details><summary>Решение</summary>

```razor
<button @onclick="RunAsync">run</button>
<progress max="100" value="@percent"></progress>

@code {
    [Parameter] public int Items { get; set; } = 10_000;

    private int percent;

    private async Task RunAsync()
    {
        for (var i = 1; i <= Items; i++)
        {
            var next = i * 100 / Items;
            if (next == percent)
            {
                continue;
            }
            percent = next;
            StateHasChanged();
            // Give the renderer a chance to send the update.
            await Task.Yield();
        }
    }
}
```

Файл: [`S03_Progress.razor`](code/Solutions/S03_Progress.razor).

</details>
