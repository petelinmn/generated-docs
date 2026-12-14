---
title: "Упражнения: панель реального времени"
lang: ru
track: blazor
kind: recipe
doc: exercises
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: панель реального времени

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟡 Троттлинг

**Задача:** пропускайте действие не чаще раза в интервал.

**Ожидаемый результат:** первый вызов проходит, следующий — только через интервал.

<details><summary>Подсказка</summary>

`TimeProvider.GetTimestamp` и `GetElapsedTime`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed class S01_Throttle(TimeProvider time, TimeSpan interval)
{
    private long? last;

    public bool TryEnter()
    {
        var now = time.GetTimestamp();
        if (last is { } previous && time.GetElapsedTime(previous, now) < interval)
        {
            return false;
        }

        last = now;
        return true;
    }
}
```

Файл: [`S01_Throttle.cs`](code/Solutions/S01_Throttle.cs).

</details>

## 2. 🟡 История значений

**Задача:** храните последние N значений, чтобы новая вкладка сразу видела график.

**Ожидаемый результат:** после пяти добавлений в историю на 3 остаются 3, 4, 5.

<details><summary>Подсказка</summary>

`Queue<T>`, `Lock` и копия на чтение.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed class S02_History<T>(int capacity)
{
    private readonly Queue<T> items = new(capacity);
    private readonly Lock gate = new();

    public void Add(T item)
    {
        lock (gate)
        {
            if (items.Count == capacity)
            {
                items.Dequeue();
            }

            items.Enqueue(item);
        }
    }

    // A copy: the caller can enumerate it while new items arrive.
    public T[] Snapshot()
    {
        lock (gate)
        {
            return [.. items];
        }
    }
}
```

Файл: [`S02_History.cs`](code/Solutions/S02_History.cs).

</details>

## 3. 🟢 Тревога без мигания

**Задача:** показывайте предупреждение от 80 и убирайте ниже 70.

**Ожидаемый результат:** для 85, 75, 69, 75 — есть, есть, нет, нет.

<details><summary>Подсказка</summary>

Запомните состояние и меняйте его в `OnParametersSet`.

</details>

<details><summary>Решение</summary>

```razor
@namespace Solutions

@if (active)
{
    <p role="alert">Value is too high: @Value</p>
}

@code {
    private bool active;

    [Parameter]
    public double Value { get; set; }

    [Parameter]
    public double High { get; set; } = 80;

    [Parameter]
    public double Low { get; set; } = 70;

    protected override void OnParametersSet()
    {
        if (Value >= High)
        {
            active = true;
        }
        else if (Value < Low)
        {
            active = false;
        }
    }
}
```

Файл: [`S03_Alert.razor`](code/Solutions/S03_Alert.razor).

</details>
