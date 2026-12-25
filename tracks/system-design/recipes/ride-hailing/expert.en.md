---
title: "Ride hailing: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Ride hailing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Partitioning by geography

A partition is a region. A query near a border also looks into the neighbour. A driver crossing a border moves: add to the new one first, then remove from the old, so they never vanish.

## Losing the location index

An in-memory index rebuilds itself within a few update intervals, so it need not be stored durably. Rides must not be lost.

## Failures

| Failure | Response |
|---|---|
| an index node dies | another takes the region, data arrives again |
| a driver loses connection | the position expires by TTL and is excluded |
| `accept` after the time limit | refused, the order is elsewhere |
| the dispatcher restarts | ride state from the database, offers expire |

## Geohash

A geohash halves the world by longitude and latitude in turn and writes down the chosen halves as characters:

```csharp
public static class Geohash
{
    private const string Alphabet = "0123456789bcdefghjkmnpqrstuvwxyz";

    public static string Encode(double latitude, double longitude, int length)
    {
        double south = -90, north = 90, west = -180, east = 180;
        var result = new char[length];
        var longitudeTurn = true;

        for (var i = 0; i < length; i++)
        {
            var index = 0;
            for (var bit = 0; bit < 5; bit++)           // 5 bits per character
            {
                // Halve the longitude and latitude ranges in turn.
                if (longitudeTurn) index = index * 2 + Halve(longitude, ref west, ref east);
                else index = index * 2 + Halve(latitude, ref south, ref north);
                longitudeTurn = !longitudeTurn;
            }
            result[i] = Alphabet[index];
        }
        return new string(result);
    }

    private static int Halve(double value, ref double low, ref double high)
    {
        var middle = (low + high) / 2;
        if (value >= middle) { low = middle; return 1; }
        high = middle;
        return 0;
    }
}
```

[Ex03_Geohash.cs](code/Examples/Ex03_Geohash.cs)

A common beginning of the strings means a common cell, so a prefix search in an ordinary ordered index finds neighbours. The converse is false: two points 14 metres apart on opposite sides of the prime meridian share no character (there is a test). So the search covers its own cell and the eight around it.

| Scheme | Cell shape | Feature |
|---|---|---|
| geohash | rectangle | a simple string; the real width of a cell shrinks towards the poles |
| S2 | quadrilaterals on the faces of a cube | a hierarchy, cells are numbers |
| H3 | hexagons (and a few pentagons) | distances to all neighbours are almost equal — handy for demand by area |

## Straight-line distance and travel time

The nearest in a straight line may be across a river. Candidates come from the index by distance, and the choice among the best few is made by the estimated pickup time from a routing service: calling it for hundreds of drivers is expensive.

## Batched matching and surge pricing

Assigning every order at once is a greedy choice: the first rider may take the driver who is right next to the second. Collecting orders for a few seconds, the assignment problem is solved for all of them; total waiting is lower, but everyone waits a few extra seconds.

Surge pricing is computed from the ratio of demand to supply in a cell over the last minutes. The price shown to the rider is stored in the order with an expiry, not recomputed at payment.

## Interview questions

**1. Why not an ordinary index on latitude and longitude?**

<details><summary>Answer</summary>

Two separate ranges narrow poorly; spatial indexes and cells solve that. For constantly moving points cheap updates matter too.

</details>

**2. How do you pick the cell size?**

<details><summary>Answer</summary>

A trade-off: small means many cells to visit, large means many irrelevant drivers.

</details>

**3. What about an airport?**

<details><summary>Answer</summary>

A queue of drivers instead of "nearest".

</details>

**4. How do you avoid assigning a ride twice?**

<details><summary>Answer</summary>

An atomic check on accept; in a database, a conditional update on state.

</details>

**5. A driver got an offer and the app lost the network. What next?**

<details><summary>Answer</summary>

The offer expires and the order goes to the next one. A late `accept` is refused by the conditional update.

</details>

**6. Why is the position not stored in the main database?**

<details><summary>Answer</summary>

Hundreds of thousands of updates of the same rows per second, while only the current value is needed, and it restores itself within seconds.

</details>

**7. How do you keep the airport shard from being a bottleneck?**

<details><summary>Answer</summary>

Divide regions by load rather than equal area: smaller cells and separate nodes for dense places.

</details>

**8. A trick: can neighbours be found by a geohash prefix alone?**

<details><summary>Answer</summary>

No: neighbours across a cell border have a different prefix, sometimes from the first character.

</details>

**9. Two dispatchers offered one driver different rides. What then?**

<details><summary>Answer</summary>

Only one can be accepted: the unique index refuses the second. To avoid double offers, one dispatcher is responsible for a region.

</details>

**10. What should be monitored?**

<details><summary>Answer</summary>

Time from order to assignment, the share of declined and expired offers, the share of orders without a driver, the age of positions in the index — per region, not on average.

</details>

## Code review checklist

- [ ] Ride state transitions are conditional, with a "one active ride per driver" constraint.
- [ ] An offer has an expiry, and time comes from `TimeProvider`.
- [ ] The search looks at neighbouring cells and filters by real distance.
- [ ] Stale and late positions are discarded.
- [ ] Latitude and longitude are not swapped: the argument order is fixed by a type or names.
- [ ] Precise location does not reach ordinary logs.

## Related materials

- [Consistency](../../modules/07-consistency-and-cap/overview.en.md)
- [Messenger: persistent connections](../chat-messenger/overview.en.md)

## Sources

- [Geode pattern](https://learn.microsoft.com/azure/architecture/patterns/geodes)
- [H3 documentation](https://h3geo.org/docs/)
- [S2 cells](https://s2geometry.io/devguide/s2cell_hierarchy)
