---
title: "Бронирование билетов: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Бронирование билетов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  U["buyers"] --> W["waiting room"]
  W --> API["booking API"]
  API --> C[("seat map cache")]
  API --> DB[("seats, holds")]
  API --> P["payment system"]
```

Кэш отвечает на просмотр, но решение о продаже принимает только база.

## Пессимистичная или оптимистичная блокировка

Пессимистичная (`SELECT ... FOR UPDATE`) проста при высокой конкуренции за одни строки. Оптимистичная проверяет версию при записи:

```csharp
public sealed class StockStore(int initial)
{
    private Stock _stock = new(initial, 0);

    public Stock Read() => Volatile.Read(ref _stock);

    // In a database: UPDATE ... SET left = @left, version = version + 1 WHERE version = @expected
    public bool TryWrite(Stock expected, int left) =>
        ReferenceEquals(
            Interlocked.CompareExchange(ref _stock, new Stock(left, expected.Version + 1), expected),
            expected);

    public bool TryBuy(int count, int maxAttempts = 1_000)
    {
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var current = Read();
            if (current.Left < count) return false;                  // sold out
            if (TryWrite(current, current.Left - count)) return true;
        }
        return false;                                                // too much contention
    }
}
```

[Ex02_Optimistic.cs](code/Examples/Ex02_Optimistic.cs)

При сильной конкуренции повторы множатся.

## Очередь ожидания

```csharp
public sealed class WaitingRoom(int capacity)
{
    private readonly Lock _gate = new();
    private readonly HashSet<string> _inside = [];
    private readonly List<string> _queue = [];

    // Returns 0 when admitted, otherwise the position in the queue.
    public int Enter(string user)
    {
        lock (_gate)
        {
            if (_inside.Contains(user)) return 0;
            if (!_queue.Contains(user))               // refreshing the page keeps your place
            {
                if (_inside.Count < capacity && _queue.Count == 0)
                {
                    _inside.Add(user);
                    return 0;
                }
                _queue.Add(user);
            }
            return _queue.IndexOf(user) + 1;
        }
    }

    public void Leave(string user)
    {
        lock (_gate)
        {
            _queue.Remove(user);
            if (!_inside.Remove(user)) return;
            if (_queue.Count == 0) return;
            _inside.Add(_queue[0]);
            _queue.RemoveAt(0);
        }
    }
}
```

[Ex03_WaitingRoom.cs](code/Examples/Ex03_WaitingRoom.cs)

Впускают столько, сколько выдержит бронирование. Обновление страницы не меняет место в очереди. Покупателя, который ушёл молча, нужно выселять по таймауту.

## Частые ошибки

- ❌ Продавать по данным кэша.
- ❌ Брать блокировки мест в произвольном порядке: взаимная блокировка.
- ❌ Пускать всех сразу и надеяться на автомасштабирование.

## Источники

- [Explicit Locking (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
