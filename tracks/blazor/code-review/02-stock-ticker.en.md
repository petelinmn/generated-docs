---
title: "02 · A price ticker"
lang: en
track: blazor
kind: code-review
doc: task
slug: 02-stock-ticker
part: 2
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 02 · A price ticker 🟡

🌐 [Русский](02-stock-ticker.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A component shows the current price from a quotes service. The service (unchanged) raises the event **from its own thread**:

```csharp
public sealed class StockFeed
{
    public decimal Current { get; private set; }
    public event Action<decimal>? PriceChanged;
    public int Subscribers => PriceChanged?.GetInvocationList().Length ?? 0;
    public void Publish(decimal price) { Current = price; PriceChanged?.Invoke(price); }
}
```

Requirements:

- Right after appearing it shows the current price, then every new one.
- The price is shown with two decimals and a **dot**, as in the quotes feed, whatever the regional settings.
- When the component is removed from the page it does not react to events, and the service does not keep it in memory.

## Code

`StockTicker.razor`:

```razor
@inject StockFeed Feed

<p class="price">@_price.ToString("0.00")</p>

@code {
    private decimal _price;

    protected override void OnInitialized()
    {
        Feed.PriceChanged += OnPriceChanged;
    }

    private void OnPriceChanged(decimal price)
    {
        _price = price;
        StateHasChanged();
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 3 · minor · the format depends on the regional settings**

With a Russian culture this gives `5,00` while the feed uses a dot. For data that is not localized pass `CultureInfo.InvariantCulture`.

**PR comment:** "`InvariantCulture` for the price format"

</details>

<details><summary>Problem 2</summary>

**Line 8 · important · the current price is not shown**

The component waits for the next event and until then shows `0.00` although the service already knows the price. Read `Feed.Current` in `OnInitialized`.

**PR comment:** "Read `Feed.Current` on creation"

</details>

<details><summary>Problem 3</summary>

**Line 10 · blocker · the event subscription is never removed**

The service outlives the page (a singleton). Its event holds a reference to every component ever created: a memory leak, and removed components keep receiving events. Implement `IDisposable` and unsubscribe in `Dispose`.

**PR comment:** "Blocker: a leak, implement `IDisposable`"

</details>

<details><summary>Problem 4</summary>

**Line 16 · blocker · `StateHasChanged` is called from a foreign thread**

The event arrives on the service's thread while the Blazor renderer works in its own synchronization context. Calling `StateHasChanged` directly throws `InvalidOperationException` ("The current thread is not associated with the Dispatcher"). Switch with `InvokeAsync(...)`.

**PR comment:** "Blocker: use `InvokeAsync`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 6.** A `decimal` field without a lock is read and written only in the renderer's context (in the fixed version inside `InvokeAsync`), so there is no need to guard it with a `lock`.

</details>

<details><summary>Comments that do not count</summary>

An `Action<decimal>` event does not check that the component is still alive; after `Dispose` the call to `InvokeAsync` can throw `ObjectDisposedException` if unsubscribing races. For services with a stream of updates an `IObservable` or a channel is often used.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/StockTicker.razor](code/Fixed/StockTicker.razor), [code/Tests/StockTickerTests.cs](code/Tests/StockTickerTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~StockTickerTests"
```

</details>

<details><summary>Related materials</summary>

- [Blazor: component lifecycle](../modules/05-lifecycle/overview.en.md)
- [Blazor: DI and state](../modules/09-dependency-injection-and-state/overview.en.md)
- [Blazor: rendering performance](../modules/15-rendering-performance/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Component disposal with IDisposable](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle#component-disposal-with-idisposable-and-iasyncdisposable)
- [Invoke component methods externally to update state](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle#invoke-component-methods-externally-to-update-state)
- [Standard numeric format strings](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings)

</details>
