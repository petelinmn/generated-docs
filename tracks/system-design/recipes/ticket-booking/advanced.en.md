---
title: "Ticket booking: advanced"
lang: en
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

# Ticket booking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  U["buyers"] --> W["waiting room"]
  W --> API["booking API"]
  API --> C[("seat map cache")]
  API --> DB[("seats, holds")]
  API --> P["payment system"]
```

The cache serves viewing, but only the database decides a sale.

## Pessimistic or optimistic locking

Pessimistic (`SELECT ... FOR UPDATE`) is simple under heavy contention for the same rows. Optimistic checks a version on write:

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

Under heavy contention retries multiply.

## A waiting room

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

Admit as many as booking can take. Refreshing the page keeps the place. A buyer who leaves silently must be evicted by a timeout.

## Common mistakes

- ❌ Selling from cached data.
- ❌ Locking seats in arbitrary order: deadlock.
- ❌ Letting everyone in and hoping autoscaling saves you.

## Sources

- [Explicit Locking (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
