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
updated: 2026-12-01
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

## Common mistakes

- ❌ Sending an order to everyone at once: races and annoyance.
- ❌ Assigning without an atomic check.
- ❌ Partitioning by `driver_id`: a nearby search then hits every partition.

## Sources

- [Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
