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
updated: 2026-12-25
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

## The hold in SQL

In a database "check and take" is one `UPDATE` with a condition. The number of changed rows tells whether all the seats were obtained:

```sql
UPDATE seats SET state = 'held', holder = 'ann', hold_expires_at = now() + interval '10 minutes'
WHERE event_id = 1 AND seat_id IN ('A1', 'A2')
  AND (state = 'free' OR (state = 'held' AND hold_expires_at <= now()));
-- UPDATE 2 -> commit; fewer rows than requested -> rollback
```

If a second buyer then asks for `A2` and `A3`, the command changes one row instead of two and the transaction is rolled back — `A3` stays free. With simultaneous requests at `READ COMMITTED` the second `UPDATE` waits for the first to commit and re-checks `WHERE` against the new row version, so one seat never goes to two people. Two requests for overlapping sets of seats can deadlock: PostgreSQL aborts one transaction with an error, and it is retried or reported as "seat taken".

`now()` here is the database clock, the same for all service instances.

## People who left the queue

A page in the queue sends a periodic signal (heartbeat). Whoever is silent longer than the threshold gives up the place:

```csharp
public sealed class ExpiringWaitingRoom(TimeProvider clock, int capacity, TimeSpan silence)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, DateTimeOffset> _inside = [];
    private readonly List<(string User, DateTimeOffset Seen)> _queue = [];

    // The page calls this periodically. Returns 0 when admitted, otherwise the position.
    public int Heartbeat(string user)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            foreach (var gone in _inside.Where(p => now - p.Value >= silence).Select(p => p.Key).ToList())
                _inside.Remove(gone);
            _queue.RemoveAll(q => now - q.Seen >= silence);

            var position = _queue.FindIndex(q => q.User == user);
            if (_inside.ContainsKey(user)) _inside[user] = now;
            else if (position >= 0) _queue[position] = (user, now);
            else _queue.Add((user, now));

            while (_inside.Count < capacity && _queue.Count > 0)
            {
                _inside[_queue[0].User] = _queue[0].Seen;
                _queue.RemoveAt(0);
            }

            return _inside.ContainsKey(user) ? 0 : _queue.FindIndex(q => q.User == user) + 1;
        }
    }
}
```

[Ex04_ExpiringWaitingRoom.cs](code/Examples/Ex04_ExpiringWaitingRoom.cs)

The threshold is several signal intervals: browsers slow down timers in background tabs, and too strict a threshold throws out someone who merely switched to their mail.

## A pass after the queue

If an admitted buyer only gets "go ahead", a script will call the booking API directly. The queue issues a signed pass with the user, the event and an expiry time, and `POST /holds` checks it. Sign it like the [payment system's notifications](../payment-system/advanced.en.md), or use a ready JWT.

## Common mistakes

- ❌ Selling from cached data.
- ❌ Locking seats in arbitrary order: deadlock.
- ❌ Letting everyone in and hoping autoscaling saves you.

## Sources

- [Explicit Locking (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
- [Transaction Isolation: Read Committed (PostgreSQL)](https://www.postgresql.org/docs/17/transaction-iso.html)
- [Deadlocks (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html#LOCKING-DEADLOCKS)
