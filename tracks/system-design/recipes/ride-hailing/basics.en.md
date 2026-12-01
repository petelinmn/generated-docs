---
title: "Ride hailing: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Ride hailing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [design process](../../modules/01-design-process/basics.en.md), [partitioning](../../modules/06-replication-and-partitioning/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** drivers report their position; a rider orders a ride; the system offers it to the nearest free driver; both see the ride progress.

**Non-functional:** matching within seconds; a ride is never assigned to two drivers and a driver does not get two offers at once; positions may lag a few seconds.

**Out of scope:** routing and maps: use an existing service.

## 2. Estimates

Assumptions: 1 million online drivers reporting every 4 seconds → 250 000 updates per second. Orders are orders of magnitude fewer. So the main load is the **stream of position writes**, and storing it row by row in a relational database makes no sense: keep the current value in memory and history separately.

## 3. API

| Request | Purpose |
|---|---|
| `location(driverId, lat, lon)` stream | position updates |
| `POST /rides` `{ from, to }` | order |
| `POST /rides/{id}/accept` | the driver accepts |
| ride event stream | status to both sides |

## 4. Data

Current positions in memory, partitioned by geography. Rides: `rides(id, rider_id, driver_id, state, ...)` in a transactional database.

## 5. Searching nearby

Scanning a million drivers per order is impossible. Split the plane into cells and look only at neighbours:

```csharp
public sealed class DriverGrid(double cellKm)
{
    private readonly Dictionary<(int, int), HashSet<string>> _cells = [];
    private readonly Dictionary<string, Point> _drivers = [];

    // How many drivers the last search had to look at.
    public int Examined { get; private set; }

    public void Update(string driver, Point position)
    {
        Remove(driver);
        _drivers[driver] = position;
        var cell = CellOf(position);
        if (!_cells.TryGetValue(cell, out var set)) _cells[cell] = set = [];
        set.Add(driver);
    }

    public void Remove(string driver)
    {
        if (_drivers.Remove(driver, out var old)) _cells[CellOf(old)].Remove(driver);
    }

    public IReadOnlyList<string> Nearby(Point at, double radiusKm)
    {
        var reach = (int)Math.Ceiling(radiusKm / cellKm);
        var (cx, cy) = CellOf(at);
        var candidates = new List<string>();
        // Neighbouring cells too: a driver just across a border is still close.
        for (var x = cx - reach; x <= cx + reach; x++)
            for (var y = cy - reach; y <= cy + reach; y++)
                if (_cells.TryGetValue((x, y), out var set)) candidates.AddRange(set);

        Examined = candidates.Count;
        return candidates
            .Where(d => _drivers[d].DistanceTo(at) <= radiusKm)
            .OrderBy(d => _drivers[d].DistanceTo(at))
            .ThenBy(d => d, StringComparer.Ordinal)
            .ToList();
    }

    private (int, int) CellOf(Point p) => ((int)Math.Floor(p.X / cellKm), (int)Math.Floor(p.Y / cellKm));
}
```

[Ex01_Grid.cs](code/Examples/Ex01_Grid.cs)

On a sphere use ready schemes instead of squares: geohash, S2, H3. The idea is the same.

## Beginner mistakes

- ❌ Computing the distance to every driver.
- ❌ Looking at your own cell only: a neighbour across the border may be closer.
- ❌ Writing every position update to the main database.

## Related materials

- [Design cases: geo search](../../modules/17-design-case-studies/overview.en.md)

## Sources

- [Sharding pattern](https://learn.microsoft.com/azure/architecture/patterns/sharding)
