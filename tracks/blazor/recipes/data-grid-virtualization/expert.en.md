---
title: "A table of 100,000 rows — scale and edge cases"
lang: en
track: blazor
kind: recipe
doc: expert
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# A table of 100,000 rows — scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

`Virtualize` keeps empty spacers above and below the visible rows, whose height it computes from the total count. When a spacer comes into view, the component requests a new window. Hence two needs: fast access to an arbitrary offset and the total count.

## The database

- `OFFSET n` makes the database walk through and throw away `n` rows: the further you scroll, the slower.
- Seek (keyset) pagination starts after the last seen key and does not slow down, but cannot jump to an arbitrary number, which a scrollbar does. It suits "load more" ([exercise 1](exercises.en.md)).
- `COUNT(*)` on a big table is expensive: cache it for a short time:

**Code:** [`Ex03_CountCache.cs`](code/Examples/Ex03_CountCache.cs)

```csharp
namespace Examples;

public sealed class Ex03_CountCache(TimeProvider time, TimeSpan lifetime)
{
    private readonly Dictionary<string, (int Total, DateTimeOffset At)> cache = [];

    public async ValueTask<int> GetAsync(string search, Func<string, Task<int>> count)
    {
        if (cache.TryGetValue(search, out var hit) && time.GetUtcNow() - hit.At < lifetime)
        {
            return hit.Total;
        }
        var total = await count(search);
        cache[search] = (total, time.GetUtcNow());
        return total;
    }
}
```

This cache is not thread-safe and has no size limit: for shared use take `HybridCache`.

## Reference table

| Solution | Where |
|---|---|
| only the visible window | `Virtualize`, `ItemsProvider` |
| a stable row key | `@key`, `ItemKey` |
| cancelling the stale | `CancellationToken` |
| a typing pause | debounce with `TimeProvider` |
| reread the data | `RefreshDataAsync` |
| an empty result | `EmptyContent` |
| asynchronous Entity Framework | the QuickGrid adapter, `IDbContextFactory` |

## Gotchas

### Gotcha: the data changes while scrolling

Inserting rows above the window shifts the offsets: the user sees repeats or gaps.

### Gotcha: `ItemKey` by index

On a change of sorting the rows get someone else's components.

### Gotcha: a huge `ToList` in sorting

A source that sorts everything in memory on every request, like the teaching `ProductStore`, does not suit real volumes: move the work into the database.

### Gotcha: scroll is not reset after a search

The scroll position belongs to the container. If a new search should show the start of the list, scroll it explicitly.

## Trade-offs and alternatives

- **Scrolling or pages.** Pages are simpler, give links to a place and are cheaper for the database.
- **"Load more".** Combines well with seek pagination.
- **Load everything into the browser.** For a few thousand light rows in WebAssembly this is acceptable and responds faster.

## Interview questions

**1. What does virtualization solve?**

<details><summary>Answer</summary>

The number of DOM elements and the amount of rendering.

</details>

**2. Why is virtualization without server loading not enough?**

<details><summary>Answer</summary>

All the data is still read and kept in memory.

</details>

**3. What is wrong with a large `OFFSET`?**

<details><summary>Answer</summary>

The database walks through all the skipped rows.

</details>

**4. What is seek pagination?**

<details><summary>Answer</summary>

Selecting after the last seen key.

</details>

**5. Why debounce?**

<details><summary>Answer</summary>

To avoid a request on every letter.

</details>

**6. What do you do with a stale request?**

<details><summary>Answer</summary>

Cancel it with a token.

</details>

**7. Why must sorting be stable?**

<details><summary>Answer</summary>

Otherwise rows repeat or get lost between windows.

</details>

**8. Why is the total count needed?**

<details><summary>Answer</summary>

For the height of the spacers and the scrollbar.

</details>

**9. How do you update the table after the data changes?**

<details><summary>Answer</summary>

`RefreshDataAsync`.

</details>

**10. When are pages better?**

<details><summary>Answer</summary>

When you need links to a place, printing, or the offset is very expensive.

</details>

## Related materials

- [15 · Rendering performance](../../modules/15-rendering-performance/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
- [Pagination in EF Core](https://learn.microsoft.com/ef/core/querying/pagination)
