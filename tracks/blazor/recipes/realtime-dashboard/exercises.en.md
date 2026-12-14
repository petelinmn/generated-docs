---
title: "Exercises: a real-time dashboard"
lang: en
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

# Exercises: a real-time dashboard

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟡 Throttling

**Task:** let an action through at most once per interval.

**Expected result:** the first call passes, the next one only after the interval.

<details><summary>Hint</summary>

`TimeProvider.GetTimestamp` and `GetElapsedTime`.

</details>

<details><summary>Solution</summary>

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

File: [`S01_Throttle.cs`](code/Solutions/S01_Throttle.cs).

</details>

## 2. 🟡 A history of values

**Task:** keep the last N values so that a new tab sees the chart at once.

**Expected result:** after five additions to a history of 3, the values 3, 4, 5 remain.

<details><summary>Hint</summary>

`Queue<T>`, `Lock` and a copy for reading.

</details>

<details><summary>Solution</summary>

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

File: [`S02_History.cs`](code/Solutions/S02_History.cs).

</details>

## 3. 🟢 An alert without flickering

**Task:** show a warning from 80 and remove it below 70.

**Expected result:** for 85, 75, 69, 75 it is shown, shown, absent, absent.

<details><summary>Hint</summary>

Remember the state and change it in `OnParametersSet`.

</details>

<details><summary>Solution</summary>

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

File: [`S03_Alert.razor`](code/Solutions/S03_Alert.razor).

</details>
