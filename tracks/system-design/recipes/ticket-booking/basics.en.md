---
title: "Ticket booking: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Ticket booking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [consistency](../../modules/07-consistency-and-cap/basics.en.md), [design process](../../modules/01-design-process/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** view the seat map; choose seats; hold them during payment; receive a ticket.

**Non-functional:** **a seat is never sold twice**; survive the spike when sales open; a fair queue.

**Out of scope:** resale and dynamic pricing.

## 2. Estimates

Assumptions: 50 000 seats, 1 000 000 people in the first minutes. If each refreshes the map every 5 seconds, that is 200 000 read requests per second, while at most 50 000 people can buy. Hence two decisions: cache the map and admit buyers in portions.

## 3. API

| Request | Response |
|---|---|
| `GET /events/{id}/seats` | the map (may lag by seconds) |
| `POST /events/{id}/holds` `{ seats }` | `201` with an expiry, or `409` |
| `POST /holds/{id}/confirm` | the ticket after payment |

## 4. Data

`seats(event_id, seat_id, state, holder, hold_expires_at, version)` keyed by `(event_id, seat_id)`.

## 5. Hold and confirm

```csharp
public sealed class SeatMap(TimeProvider clock, TimeSpan holdTime)
{
    private sealed record Seat(string User, DateTimeOffset? Expires);   // Expires == null: sold

    private readonly Lock _gate = new();
    private readonly Dictionary<string, Seat> _taken = [];

    // All the requested seats or none of them.
    public bool TryHold(string user, params string[] seats)
    {
        lock (_gate)
        {
            if (seats.Any(s => !IsFree(s, user))) return false;
            var expires = clock.GetUtcNow() + holdTime;
            foreach (var seat in seats) _taken[seat] = new Seat(user, expires);
            return true;
        }
    }

    // Called after a successful payment. The hold may have expired meanwhile.
    public bool TryConfirm(string user, params string[] seats)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            if (!seats.All(s => _taken.TryGetValue(s, out var t) && t.User == user && t.Expires > now))
                return false;
            foreach (var seat in seats) _taken[seat] = new Seat(user, null);
            return true;
        }
    }

    // Expired holds are simply treated as free: no cleanup job is needed for correctness.
    private bool IsFree(string seat, string user) =>
        !_taken.TryGetValue(seat, out var taken)
        || (taken.Expires is { } expires && (expires <= clock.GetUtcNow() || taken.User == user));
}
```

[Ex01_Hold.cs](code/Examples/Ex01_Hold.cs)

- Check and write are **one atomic operation**.
- Several seats are taken together or not at all.
- An expired hold counts as a free seat without a cleanup job.
- Confirming after expiry is refused: then the payment is refunded.

## Beginner mistakes

- ❌ "Read that it is free, then write".
- ❌ Holding a database transaction open while the person types a card.
- ❌ A hold with no expiry.

## Related materials

- [Consistency and CAP](../../modules/07-consistency-and-cap/overview.en.md)

## Sources

- [Transaction Isolation (PostgreSQL)](https://www.postgresql.org/docs/17/transaction-iso.html)
