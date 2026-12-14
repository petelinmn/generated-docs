---
title: "Упражнения: большая таблица"
lang: ru
track: blazor
kind: recipe
doc: exercises
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Упражнения: большая таблица

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟡 Seek-пагинация

**Задача:** верните следующую порцию после пары «цена, идентификатор» без `Skip`.

**Ожидаемый результат:** порции идут подряд без повторов.

<details><summary>Подсказка</summary>

Условие: цена больше, или равна и `Id` больше.

</details>

<details><summary>Решение</summary>

```csharp
using Examples;

namespace Solutions;

public static class S01_Keyset
{
    // The next page starts after the last seen (Price, Id) pair; nothing is skipped by counting.
    public static IQueryable<Product> After(
        IQueryable<Product> products, decimal price, int id, int take) =>
        products
            .Where(p => p.Price > price || (p.Price == price && p.Id > id))
            .OrderBy(p => p.Price).ThenBy(p => p.Id)
            .Take(take);
}
```

Файл: [`S01_Keyset.cs`](code/Solutions/S01_Keyset.cs).

</details>

## 2. 🟡 Debounce как класс

**Задача:** вынесите задержку из компонента в переиспользуемый класс.

**Ожидаемый результат:** из нескольких быстрых вызовов выполняется последний.

<details><summary>Подсказка</summary>

`CancellationTokenSource` на каждый вызов и `Task.Delay` с `TimeProvider`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed class S02_Debouncer(TimeProvider time, TimeSpan delay) : IDisposable
{
    private CancellationTokenSource? pending;

    public async Task RunAsync(Func<Task> action)
    {
        pending?.Cancel();
        pending = new CancellationTokenSource();
        var token = pending.Token;
        try
        {
            await Task.Delay(delay, time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        await action();
    }

    public void Dispose() => pending?.Cancel();
}
```

Файл: [`S02_Debouncer.cs`](code/Solutions/S02_Debouncer.cs).

</details>

## 3. 🟢 Пустое состояние

**Задача:** покажите «Nothing found», когда список пуст.

**Ожидаемый результат:** сообщение вместо пустой области.

<details><summary>Подсказка</summary>

`EmptyContent` у `Virtualize`.

</details>

<details><summary>Решение</summary>

```razor
<div style="height: 200px; overflow-y: auto">
    <Virtualize Items="Items" Context="item">
        <ItemContent><div @key="item">@item</div></ItemContent>
        <EmptyContent><p id="empty">Nothing found</p></EmptyContent>
    </Virtualize>
</div>

@code {
    [Parameter, EditorRequired] public ICollection<string> Items { get; set; } = [];
}
```

Файл: [`S03_EmptyList.razor`](code/Solutions/S03_EmptyList.razor).

</details>
