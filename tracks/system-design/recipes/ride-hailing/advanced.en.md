---
title: "Ride hailing: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Ride hailing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  D["drivers"] --> G["gateway"]
  G --> L[("location index by region")]
  R["rider"] --> API["ride API"]
  API --> M["dispatcher"]
  M --> L
  M --> DB[("rides")]
  M --> D
  G --> H["history stream"]
```

## Offering a ride

Offer to one driver for a limited time; no answer, then the next:

```csharp
public sealed class Dispatcher(TimeProvider clock, TimeSpan offerTime)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, (string Ride, DateTimeOffset Expires)> _offers = [];
    private readonly Dictionary<string, string> _assigned = [];   // ride -> driver

    // Returns the driver who now holds the offer, or null when nobody is free.
    public string? Offer(string ride, IEnumerable<string> candidatesByDistance)
    {
        lock (_gate)
        {
            if (_assigned.ContainsKey(ride)) return null;
            foreach (var driver in candidatesByDistance)
            {
                if (IsBusy(driver)) continue;
                _offers[driver] = (ride, clock.GetUtcNow() + offerTime);
                return driver;
            }
            return null;
        }
    }

    public bool Accept(string driver, string ride)
    {
        lock (_gate)
        {
            if (!_offers.TryGetValue(driver, out var offer) || offer.Ride != ride
                || offer.Expires <= clock.GetUtcNow() || _assigned.ContainsKey(ride))
                return false;
            _assigned[ride] = driver;
            _offers.Remove(driver);
            return true;
        }
    }

    private bool IsBusy(string driver) =>
        _assigned.ContainsValue(driver)
        || (_offers.TryGetValue(driver, out var offer) && offer.Expires > clock.GetUtcNow());
}
```

[Ex02_Dispatch.cs](code/Examples/Ex02_Dispatch.cs)

It is the same [expiring hold](../ticket-booking/overview.en.md) as in booking.

## Hot areas

An airport or stadium packs many drivers into one cell: make cells smaller where it is dense and spread a region over several nodes.

## The life cycle of a ride

```mermaid
stateDiagram-v2
  [*] --> searching
  searching --> assigned : accept
  searching --> cancelled : cancel or timeout
  assigned --> searching : driver cancels
  assigned --> cancelled : rider cancels
  assigned --> started : pickup
  started --> completed : dropoff
```

Every transition is a conditional update: it applies only from the expected state. A partial unique index forbids two active rides for one driver even with several dispatchers:

```sql
CREATE UNIQUE INDEX one_active_ride_per_driver ON rides (driver_id)
  WHERE state IN ('assigned', 'started');

UPDATE rides SET state = 'assigned', driver_id = 'ann' WHERE id = 1 AND state = 'searching';  -- UPDATE 1
UPDATE rides SET state = 'assigned', driver_id = 'bob' WHERE id = 1 AND state = 'searching';  -- UPDATE 0
UPDATE rides SET state = 'assigned', driver_id = 'ann' WHERE id = 2 AND state = 'searching';
-- ERROR:  duplicate key value violates unique constraint "one_active_ride_per_driver"
```

`UPDATE 0` means "the ride was already taken or cancelled", and the uniqueness error means "the driver is busy". Both are normal.

## The location stream

- A driver's connection is persistent (WebSocket, gRPC or MQTT): reopening it every 4 seconds is expensive.
- An update carries the device time or a number: a late one must not move the car back.
- A record with a TTL of several intervals: a vanished driver drops out of the search on its own.
- The rider is sent only their own driver's position.
- History is written in batches to a separate stream; precise location is personal data with a retention period and restricted access.

## Common mistakes

- ❌ Sending an order to everyone at once: races and annoyance.
- ❌ Assigning without an atomic check.
- ❌ Partitioning by `driver_id`: a nearby search then hits every partition.

## Sources

- [Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
- [Partial indexes (PostgreSQL)](https://www.postgresql.org/docs/17/indexes-partial.html)
