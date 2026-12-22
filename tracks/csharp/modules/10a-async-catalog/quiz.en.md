---
title: "Quiz: .NET async catalog"
lang: en
track: csharp
kind: module
doc: quiz
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, configureawait, timers, periodic-timer, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: .NET async catalog

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 You need to load three independent resources as fast as possible. What do you choose?

- A. three `await`s in a row
- B. start three tasks and `await Task.WhenAll(...)`
- C. `Task.WaitAll(...)`
- D. `Parallel.For` with `.Result` inside

<details><summary>Answer</summary>

**B.** The three operations run at the same time, and the total time is that of the slowest. A runs them one after another, C and D block threads. → [Basics](basics.en.md#waiting-for-several-tasks)

</details>

## 2. 🟢 Which timer do you choose to run an async cleanup method once a minute?

- A. `System.Threading.Timer` with an async lambda
- B. `System.Timers.Timer`
- C. `PeriodicTimer` in a loop with `await timer.WaitForNextTickAsync(ct)`
- D. `while (true) { Thread.Sleep(60000); Cleanup().Wait(); }`

<details><summary>Answer</summary>

**C.** The body runs in an ordinary async loop: it does not overlap itself, exceptions are visible, stopping is by token cancellation. A is `async void` with overlapping calls, B swallows exceptions, D blocks a thread. → [Basics](basics.en.md#timers)

</details>

## 3. 🟢 What does the code print?

```csharp
static async IAsyncEnumerable<int> Pages()
{
    for (int i = 1; i <= 100; i++) { Console.Write($"fetch{i} "); await Task.Yield(); yield return i; }
}
await foreach (int p in Pages()) if (p == 2) break;
```

<details><summary>Answer</summary>

**`fetch1 fetch2 `.** An async stream is lazy: the next element is computed only when it is requested. `break` stops the enumeration and disposes the enumerator, and the third page is not loaded. → [Basics](basics.en.md#async-streams)

</details>

## 4. 🟢 Find the bug

```csharp
public async void SaveAsync(Order order)
{
    await _db.SaveAsync(order);
}
```

<details><summary>Answer</summary>

`async void`: the caller cannot wait for completion and cannot catch the exception. A save error is thrown to the thread pool and terminates the process. It should be `async Task SaveAsync(...)`, and the caller should `await` it. `async void` is acceptable only for event handlers. → [Basics](basics.en.md#beginner-mistakes)

</details>

## 5. 🟢 You need to process 10,000 URLs, with at most 8 requests at a time. What do you choose?

- A. `Task.WhenAll(urls.Select(FetchAsync))`
- B. `Parallel.ForEachAsync(urls, new ParallelOptions { MaxDegreeOfParallelism = 8 }, …)`
- C. `foreach` with `await`, one at a time
- D. `Parallel.ForEach` with `.Result`

<details><summary>Answer</summary>

**B.** Eight worker tasks take URLs from the collection in turn. A starts all 10,000 requests at once, C goes one at a time, D blocks pool threads. → [Basics](basics.en.md#bounding-parallelism)

</details>

## 6. 🟡 What is wrong with this code?

```csharp
await Task.Factory.StartNew(async () =>
{
    await Task.Delay(1000);
    Console.WriteLine("done");
});
Console.WriteLine("after");
```

<details><summary>Answer</summary>

`StartNew` with an async lambda returns `Task<Task>`. The outer task completes at the first `await` inside the lambda, so `"after"` is printed right away and `"done"` a second later if the process is still running (in a console program where this is the last line, `"done"` is not printed: the process exits first). Use `Task.Run(async () => …)` or `.Unwrap()`. → [Advanced](advanced.en.md#taskfactorystartnew-and-longrunning)

</details>

## 7. 🟡 Which statements about `ValueTask` are true? (several answers)

- A. it can be awaited any number of times
- B. on synchronous completion it does not allocate memory
- C. `GetAwaiter().GetResult()` before completion can throw `InvalidOperationException`
- D. it is always faster than `Task`

<details><summary>Answer</summary>

**B, C.** On a cache hit `ValueTask` allocated 0 bytes, and `Task.FromResult` 72. A pooled `ValueTask` throws `InvalidOperationException` both on a second `await` and on a blocking wait before completion — so A is false. D is false: on the asynchronous path there is no gain, and the rules are stricter. → [Advanced](advanced.en.md#valuetask-when-and-by-which-rules)

</details>

## 8. 🟡 A library method is called from WPF via `.Result`. Why is there no deadlock with `ConfigureAwait(false)` inside the library?

<details><summary>Answer</summary>

`.Result` blocks the only UI thread. Without `ConfigureAwait(false)` the library's continuation must run in the UI context, that is, on the blocked thread — both wait for each other. With `ConfigureAwait(false)` the continuation goes to the pool, the task completes, and `.Result` returns. The right fix is still `await` instead of `.Result`. → [Advanced](advanced.en.md#the-sync-over-async-deadlock)

</details>

## 9. 🟡 What does `await work.WaitAsync(TimeSpan.FromSeconds(1))` return if `work` takes 10 seconds, and what happens to `work`?

<details><summary>Answer</summary>

After a second `WaitAsync` throws `TimeoutException`, and `work` **keeps running** to the end: `WaitAsync` stops only the waiting. To stop the operation itself you need a token with a timeout passed into it. → [Advanced](advanced.en.md#waitasync-bound-the-waiting)

</details>

## 10. 🟡 How do you check in a test that code retries a request after 1, 2 and 4 seconds without waiting 7 seconds?

<details><summary>Answer</summary>

Pass a `TimeProvider` to the code and use `Task.Delay(delay, time)`. In the test use `FakeTimeProvider`: `Advance` moves time and runs timers. The module's test `Retry_backs_off_exponentially` checks the attempt moments `0, 1, 3` seconds in milliseconds. → [Advanced](advanced.en.md#timers-and-timeprovider)

</details>

## 11. 🔴 What does the code print in a Release build?

```csharp
int ticks = 0;
void Start() { new Timer(_ => Interlocked.Increment(ref ticks), null, 0, 10); }
Start();
await Task.Delay(100);
int before = ticks;
GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
await Task.Delay(300);
Console.WriteLine(ticks - before);
```

<details><summary>Answer</summary>

**`0`.** There are no references to the timer, the garbage collector collects it, and the finalizer stops the internal timer. The timer must be kept in a field. → [Expert](expert.en.md#a-timer-with-no-reference-stops)

</details>

## 12. 🔴 How many objects does an async method with three `await`s allocate if all three operations completed asynchronously?

- A. none
- B. one — the state machine box, which is also the returned task
- C. three — one per `await`
- D. four — the state machine and three tasks

<details><summary>Answer</summary>

**B.** At the first real wait the builder boxes the state machine struct into an `AsyncStateMachineBox`, which is the `Task`, and then uses it for all `await`s. For `TwoAwaits` the measurement shows 96 bytes per call. The awaited operations themselves may allocate their own objects. → [Expert](expert.en.md#builder-and-box)

</details>

## 13. 🔴 What is needed to be able to write `await TimeSpan.FromSeconds(1)`?

<details><summary>Answer</summary>

An extension method `GetAwaiter(this TimeSpan)` that returns an awaiter with `IsCompleted`, `GetResult()` and `OnCompleted` — for example `Task.Delay(delay).GetAwaiter()`. `await` is compiled by pattern, not by interface. → [Expert](expert.en.md#the-awaiter-pattern)

</details>
