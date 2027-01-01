---
title: "Exercises: 08 · How async works"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · How async works

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. An error now or later

**Task:** make a wrong order number throw at the call and a network error at `await`.

<details>
<summary>Hint</summary>


Split the method into an ordinary one and an `async` one.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
Task<int> lazy = Fail();
Console.WriteLine($"the call did not throw, status {lazy.Status}");
try { await lazy; } catch (InvalidOperationException error) { Console.WriteLine($"await: {error.Message}"); }
try { _ = FailAtOnce(0); } catch (ArgumentOutOfRangeException) { Console.WriteLine("the check ran at the call"); }

static async Task<int> Fail() { await Task.CompletedTask; throw new InvalidOperationException("no price"); }

static Task<int> FailAtOnce(int id)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
    return Core(id);
    static async Task<int> Core(int id) { await Task.Delay(1); return id; }
}
```

```text
the call did not throw, status Faulted
await: no price
the check ran at the call
```

The outer method without `async` checks the arguments at once, the inner one returns a task. If the whole method were `async`, the check would get into the task too.


</details>

## 2. A second wait in the machine

**Task:** extend the machine from the [basic part](basics.en.md) with a second step: after the pause wait for a `Task<int>` with a price and return `Order + price`. Describe the fields and the branches of `MoveNext`.

<details>
<summary>Hint</summary>


Every stop is a new step number and its own field for the awaiter.


</details>

<details>
<summary>Solution</summary>

Fields: `_step`, `_awaiter` (`TaskAwaiter`), `_price` (`TaskAwaiter<int>`).

1. Step 0: start the pause, `_step = 1`, if it is not ready, subscribe and leave.
2. Step 1: `_awaiter.GetResult()`; get `_price`, `_step = 2`, if it is not ready, subscribe and leave.
3. Step 2: `Builder.SetResult(Order + _price.GetResult())`.

The branches have to "fall through" from step to step when there is nothing to wait for. The compiler builds exactly this.

</details>

## 3. A cache without allocations

**Task:** `Task<Price> GetAsync(int id)` answers from a cache in 98% of cases and is called 50,000 times a second. How much memory a second goes to tasks? Suggest two ways to remove it and name their limits.

<details>
<summary>Hint</summary>


In the example a task took 72 bytes.


</details>

<details>
<summary>Solution</summary>

50,000 × 72 ≈ 3.6 MB/s: not much, but it is superfluous work for generation 0.

1. `ValueTask<Price>`: zero on a hit. Callers have to wait once; for `WhenAll` use `AsTask()`.
2. Keep the `Task<Price>` itself in the cache: one task per key, given to everybody. Besides, two simultaneous misses wait for one loading. A failed task has to be removed from the cache.

The second way is often better: it removes both allocations and repeated requests.

</details>
