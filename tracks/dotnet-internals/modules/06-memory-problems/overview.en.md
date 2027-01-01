---
title: "06 · Memory problems"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 06-memory-problems
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Memory problems

🌐 [Русский](overview.ru.md) · **English**

> A leak in .NET is not a forgotten object but a forgotten reference. The collector honestly keeps everything that can be reached, even if nobody needs it.

## In brief

The module is about why memory grows while the collector works, how to find who holds objects and why finalizers are dangerous.

## Key ideas

- Three frequent reasons: a subscription to an event, a cache without a limit, a registration that was not closed.
- The question is always the same: **which chain of references** leads from a root to the object.
- A heap snapshot (`dotnet-gcdump`) and a dump (`dotnet-dump`, `gcroot`) give the answer.
- A finalizer prolongs the life of an object and may queue behind others.
- The memory of a process is larger than the heap: there is native memory.

## Minimal example

`app.cs`:

```csharp
var prices = new PriceList();
Console.WriteLine($"start: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) new Page(prices).Show();
Console.WriteLine($"1000 closed pages: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) { using var page = new GoodPage(prices); page.Show(); }
Console.WriteLine($"1000 more with Dispose: {Megabytes()} MB");
Console.WriteLine($"the event remembers {prices.Listeners} pages");

static long Megabytes() => GC.GetTotalMemory(forceFullCollection: true) / 1024 / 1024;

class PriceList
{
    public event Action? Changed;
    public int Listeners => Changed?.GetInvocationList().Length ?? 0;
}
class Page
{
    private readonly byte[] _picture = new byte[50_000];
    public Page(PriceList prices) => prices.Changed += Refresh;
    public void Show() { }
    private void Refresh() => _picture[0]++;
}
sealed class GoodPage : IDisposable
{
    private readonly byte[] _picture = new byte[50_000];
    private readonly PriceList _prices;
    public GoodPage(PriceList prices) { _prices = prices; prices.Changed += Refresh; }
    public void Show() { }
    private void Refresh() => _picture[0]++;
    public void Dispose() => _prices.Changed -= Refresh;
}
```

```text
start: 0 MB
1000 closed pages: 47 MB
1000 more with Dispose: 47 MB
the event remembers 1000 pages
```

The pages are closed, but the event remembers each of them. The second thousand unsubscribed and disappeared.

## When to use it and when not

| Sign | What to do |
|---|---|
| the heap after a full collection grows for hours | look for a leak |
| the heap grows and falls like a saw | normal |
| the process grows, the heap does not | native memory |
| a single jump | a big request and not a leak |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a leak in managed code, events, caches, finding the culprit |
| [2. Advanced](advanced.en.md) | finalizers, the array pool, holes in the large object heap |
| [3. Expert](expert.en.md) | memory outside the heap, weak tables, the order of analysis, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 06-memory-problems level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 06-memory-problems level 6` |

## Related materials

- [The garbage collector](../05-gc/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [Observability](../../../observability/overview.en.md)
