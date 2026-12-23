---
title: "Reliability patterns: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 09-reliability-patterns
part: 2
tags: [reliability, timeout, retry, circuit-breaker, bulkhead, rate-limiting, load-shedding, polly]
versions: ".NET 11, C# 15; Polly.Core 8.9.1; System.Threading.RateLimiting 11.0.0 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Reliability patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Messaging and events](../08-messaging-and-events/basics.en.md), async/await, `CancellationToken` · **Time:** ~2 h

## What this module is about

The messages from [module 08](../08-messaging-and-events/basics.en.md) remove some synchronous calls, but many remain: the orders service calls the prices service, which calls a database. What happens if a dependency did not fail completely but merely **slowed down**? Callers wait and accumulate threads, connections and memory; soon the whole system stops responding although one component broke. This is a **cascading failure**, and it is more dangerous than a complete crash because it looks like "everything works, only slowly".

The module answers these questions:

1. **How to limit waiting and repeat a temporary failure**: timeouts, retries, backoff and jitter.
2. **How to stop hammering a failed dependency**: the circuit breaker.
3. **How to protect yourself from overload**: rate limiting, bulkhead and load shedding.

After the module you will be able to configure a timeout and retries for a call, explain which errors must not be retried, and calculate how retries at several layers multiply into an avalanche. The next step is [distributed transactions](../10-distributed-transactions/basics.en.md): how to finish an operation that touches several services.

## Cascading failure and protective mechanisms

An analogy: an electrical panel. An overloaded socket must not burn down the whole house: a breaker disconnects the circuit and the rest keep working. Reliability patterns are the same kind of "breakers" for calls between services.

```mermaid
flowchart LR
    C[Caller] --> T[Timeout]
    T --> R[Retry with backoff]
    R --> B[Circuit breaker]
    B --> BH[Bulkhead]
    BH --> D[(Dependency)]
```

| Pattern | What it protects from |
|---|---|
| Timeout | endless waiting |
| Retry | a temporary failure |
| Circuit breaker | useless calls to a failed dependency |
| Rate limiting | overload from too frequent requests |
| Bulkhead | one slow dependency occupying all resources |
| Load shedding | losing the whole service at a peak: better to serve part |

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project and add the libraries: **Polly** is the standard resilience library for .NET, while `System.Threading.RateLimiting` is part of the platform and implements limiters.

```bash
dotnet new console -o reliability
cd reliability
dotnet add package Polly.Core --version 8.9.1
dotnet add package System.Threading.RateLimiting
```

Place the files `Ex01_Pipelines.cs`, `Ex02_Limits.cs` and `Ex03_Amplification.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts; the examples use real short delays, and the last breaker experiment takes about five seconds. More about the library is in [Polly](../../../csharp/libraries/polly/overview.en.md).

## Timeouts

Without a timeout, waiting can last forever: a hung service holds a thread and connection of the caller until resources run out. A timeout cuts the wait via a `CancellationToken`: the calling code must accept the token and honour cancellation, otherwise the timeout does not really work.

The file `Ex01_Pipelines.cs` builds three Polly **resilience pipelines**, sequences of strategies that wrap a call:

```csharp
// Example: Polly pipelines: retry, timeout and circuit breaker.
// Module: system-design/09-reliability-patterns (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Pipeline"
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace Reliability.Examples;

// A failure that is worth repeating. Everything else is a bug or a permanent error.
public sealed class TransientException : Exception;

public static class Pipelines
{
    public static ResiliencePipeline Retry(int maxRetries, TimeSpan delay, TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<TransientException>(),
                MaxRetryAttempts = maxRetries, // retries, not counting the first call
                Delay = delay,
                BackoffType = DelayBackoffType.Exponential,
            })
            .Build();

    public static ResiliencePipeline Timeout(TimeSpan timeout, TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddTimeout(new TimeoutStrategyOptions { Timeout = timeout })
            .Build();

    public static ResiliencePipeline Breaker(TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<TransientException>(),
                FailureRatio = 0.5,
                MinimumThroughput = 4, // do not judge by one or two calls
                SamplingDuration = TimeSpan.FromSeconds(10),
                BreakDuration = TimeSpan.FromSeconds(5),
            })
            .Build();
}
```

The start of `Program.cs` (the timeout experiment, 200 ms):

```csharp
using System.Diagnostics;
using Polly.CircuitBreaker;
using Polly.Timeout;
using Reliability.Examples;

var ct = CancellationToken.None;
var sw = new Stopwatch();
int calls = 0;

// 1. Timeout: a call that never finishes is cancelled after 200 ms.
var timeout = Pipelines.Timeout(TimeSpan.FromMilliseconds(200), TimeProvider.System);
sw.Restart();
try { await timeout.ExecuteAsync(async token => await Task.Delay(Timeout.InfiniteTimeSpan, token), ct); }
catch (TimeoutRejectedException) { Console.WriteLine($"timeout: TimeoutRejectedException, took at least 200 ms: {sw.ElapsedMilliseconds >= 200}"); }
```

```text
timeout: TimeoutRejectedException, took at least 200 ms: True
```

The call `Task.Delay(Timeout.InfiniteTimeSpan, token)` would never complete; after 200 ms Polly cancelled the token and threw `TimeoutRejectedException`. The caller received a fast error instead of an eternal wait and can answer the user or try a fallback.

## Retries

Many failures are temporary: a connection dropped, a service is restarting. A retry often solves the problem. The retry strategy in `Pipelines.Retry` handles only `TransientException` (a temporary error); `MaxRetryAttempts = 3` means three **retries**, so four calls in total; the delay grows exponentially (`DelayBackoffType.Exponential`): 100 ms, then 200 ms. Extend `Program.cs`:

```csharp
// 2. Retry: a flaky call fails twice and succeeds on the third attempt.
var retry = Pipelines.Retry(maxRetries: 3, delay: TimeSpan.FromMilliseconds(100), TimeProvider.System);
sw.Restart();
string result = await retry.ExecuteAsync(_ =>
{
    calls++;
    if (calls < 3) throw new TransientException();
    return ValueTask.FromResult("ok");
}, ct);
Console.WriteLine($"flaky call: {result} after {calls} calls, waited at least 300 ms: {sw.ElapsedMilliseconds >= 300}");

// 3. All retries exhausted: 1 call + 3 retries. A non-transient error is not retried at all.
calls = 0;
try { await retry.ExecuteAsync(_ => { calls++; throw new TransientException(); }, ct); }
catch (TransientException) { Console.WriteLine($"always failing: {calls} calls, then the exception"); }
calls = 0;
try { await retry.ExecuteAsync(_ => { calls++; throw new ArgumentException(); }, ct); }
catch (ArgumentException) { Console.WriteLine($"non-transient:   {calls} call"); }
```

```text
flaky call: ok after 3 calls, waited at least 300 ms: True
always failing: 4 calls, then the exception
non-transient:   1 call
```

Walk-through:

- The flaky call failed twice and succeeded on the third attempt; the pause was 100 + 200 = 300 ms: the caller got a result without noticing the failure.
- The permanently failing call was executed four times (one ordinary and three retries), after which the exception reached the caller.
- `ArgumentException` is not listed in `ShouldHandle`, so there are no retries: a programmer or data error does not vanish with a repeat.

| Retry | Do not retry |
|---|---|
| a dropped connection, a timeout | a data validation error |
| responses 408, 429, 5xx | most other 4xx |
| idempotent operations | a POST without an idempotency key ([module 05](../05-api-design/basics.en.md)) |

Only operations safe to repeat may be retried: repeating a non-idempotent POST can create a second order. The delay is made growing to give the dependency time to recover, and **jitter**, a random spread (in Polly the `UseJitter` option of the retry strategy), is added so that thousands of clients do not repeat a request at the same moment and knock the service down again.

## Circuit breaker

If a dependency is down, retries only add load to it. A **circuit breaker** watches the failure ratio and when a threshold is exceeded **opens the circuit**: calls are rejected at once without reaching the dependency; after a while it lets a probe call through and, if that succeeds, closes the circuit again.

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Open: failure ratio above the threshold
    Open --> HalfOpen: BreakDuration has passed
    HalfOpen --> Closed: the probe call succeeded
    HalfOpen --> Open: the probe call failed
```

In `Pipelines.Breaker` the threshold is 50% failures with at least 4 calls over 10 seconds, the pause is 5 seconds. The continuation of `Program.cs`:

```csharp
// 4. Circuit breaker: after repeated failures calls are rejected without touching the dependency.
var breaker = Pipelines.Breaker(TimeProvider.System);
int dependencyCalls = 0;
for (int i = 0; i < 4; i++)
{
    try { await breaker.ExecuteAsync(_ => { dependencyCalls++; throw new TransientException(); }, ct); }
    catch (TransientException) { }
}
try { await breaker.ExecuteAsync(_ => { dependencyCalls++; throw new TransientException(); }, ct); }
catch (BrokenCircuitException) { Console.WriteLine($"breaker open: call rejected, dependency was called {dependencyCalls} times"); }
await Task.Delay(TimeSpan.FromSeconds(5.2));
await breaker.ExecuteAsync(_ => ValueTask.CompletedTask, ct); // half-open: one probe call
Console.WriteLine("after 5 s the probe call succeeded: the circuit is closed again");
```

```text
breaker open: call rejected, dependency was called 4 times
after 5 s the probe call succeeded: the circuit is closed again
```

Walk-through: four failed calls in a row opened the circuit; the fifth call was rejected with `BrokenCircuitException`, and the `dependencyCalls` counter stayed at 4: the dependency was not touched. After 5 seconds the probe call went through and the circuit closed. This gives the dependency time to recover and the caller a fast refusal instead of waiting.

## Rate limiting, bulkhead and load shedding

The file `Ex02_Limits.cs` uses limiters from `System.Threading.RateLimiting`:

```csharp
// Example: rate limiting, bulkhead and load shedding with System.Threading.RateLimiting.
// Module: system-design/09-reliability-patterns (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Limits"
using System.Threading.RateLimiting;

namespace Reliability.Examples;

public static class Limits
{
    // Manual replenishment keeps the example independent of the wall clock.
    public static TokenBucketRateLimiter TokenBucket(int burst, int perPeriod) => new(new TokenBucketRateLimiterOptions
    {
        TokenLimit = burst,
        TokensPerPeriod = perPeriod,
        ReplenishmentPeriod = TimeSpan.FromMilliseconds(1),
        QueueLimit = 0, // reject at once instead of queueing
        AutoReplenishment = false,
    });

    // A bulkhead: one slow dependency can occupy only its own slots.
    public static ConcurrencyLimiter Bulkhead(int slots) =>
        new(new ConcurrencyLimiterOptions { PermitLimit = slots, QueueLimit = 0 });

    public static async Task<(bool Accepted, T? Result)> RunOrShedAsync<T>(RateLimiter limiter, Func<Task<T>> action)
    {
        using RateLimitLease lease = limiter.AttemptAcquire();
        if (!lease.IsAcquired) return (false, default);

        return (true, await action()); // disposing the lease returns the slot
    }
}
```

- A **token bucket** allows a burst of up to `burst` requests and then lets requests through at a constant rate: tokens are replenished over time. This is how a client's call rate to an API is limited.
- A **bulkhead** limits the number of simultaneous calls to one dependency: if it "hangs", it occupies only its own slots and not all of the application's threads.
- `RunOrShedAsync` is **load shedding**: if there is no slot, the request is rejected at once instead of joining an endless queue. It is better to quickly answer "busy" to some clients than to answer everyone slowly.

The continuation of `Program.cs`:

```csharp
// 5. Rate limiting: a burst of 3, then rejections until tokens are replenished.
using var bucket = Limits.TokenBucket(burst: 3, perPeriod: 1);
int accepted = Enumerable.Range(0, 10).Count(_ => bucket.AttemptAcquire().IsAcquired);
Console.WriteLine($"token bucket: {accepted} of 10 accepted");
bucket.TryReplenish();
Console.WriteLine($"after one replenishment: next request accepted = {bucket.AttemptAcquire().IsAcquired}");

// 6. Bulkhead: two slots; the third concurrent call is shed.
using var bulkhead = Limits.Bulkhead(slots: 2);
var gate = new TaskCompletionSource<int>();
var first = Limits.RunOrShedAsync(bulkhead, () => gate.Task);
var second = Limits.RunOrShedAsync(bulkhead, () => gate.Task);
var third = await Limits.RunOrShedAsync(bulkhead, () => Task.FromResult(3));
Console.WriteLine($"bulkhead: third call accepted = {third.Accepted}");
gate.SetResult(1);
await Task.WhenAll(first, second);
Console.WriteLine($"after the slots are released: accepted = {(await Limits.RunOrShedAsync(bulkhead, () => Task.FromResult(4))).Accepted}");
```

```text
token bucket: 3 of 10 accepted
after one replenishment: next request accepted = True
bulkhead: third call accepted = False
after the slots are released: accepted = True
```

Walk-through:

- Ten requests in a row: three passed (the burst), seven were rejected. After replenishing one token the next request passes again. In the example replenishment is manual so that the output does not depend on the clock.
- The bulkhead has two slots, both occupied by hung calls (`gate` is not completed): the third call is rejected instantly. When the calls finished, the slots were freed, and a new request was accepted.

## Retries multiply

Retries at several layers multiply, and this is a frequent cause of disasters. Suppose three layers of services call each other, with four attempts at each (as in the `Pipelines.Retry` strategy: one call and three retries). If the lowest service is unavailable, one user request produces up to 4 × 4 × 4 calls. The last experiment of `Program.cs`:

```csharp
// 7. Retries at several layers multiply.
Console.WriteLine($"4 attempts per layer, 3 layers: {Amplification.CallsAtTheBottom(4, 3)} calls to the dependency per user request");
```

The method is in the file `Ex03_Amplification.cs`:

```csharp
// Example: retries at several layers multiply.
// Module: system-design/09-reliability-patterns (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Amplification"
namespace Reliability.Examples;

public static class Amplification
{
    // Calls that reach the failing dependency for one user request.
    public static int CallsAtTheBottom(int attemptsPerLayer, int layers) =>
        Enumerable.Repeat(attemptsPerLayer, layers).Aggregate(1, (total, n) => total * n);
}
```

```text
4 attempts per layer, 3 layers: 64 calls to the dependency per user request
```

64 calls instead of one: a dependency that is already in trouble receives 64 times more load and cannot recover. That is why retries are done at one layer (usually the one nearest the dependency), their total number is limited and they are combined with a circuit breaker. More in the [advanced theory](advanced.en.md).

## When to use

| Situation | What to apply |
|---|---|
| Any network call | a timeout always |
| Rare temporary failures (network, restart) | retry with backoff and jitter, only for idempotent operations |
| A dependency fails regularly | a circuit breaker together with a timeout |
| One slow service can occupy all threads | a bulkhead |
| A public API, clients may send a lot | rate limiting |
| The peak exceeds capacity | load shedding: refuse part of the requests instead of crashing entirely |

| Approach | Pros | Cons |
|---|---|---|
| Polly in code | flexible configuration, clear to developers | must be configured in every service |
| `Microsoft.Extensions.Http.Resilience` (built on Polly) | ready standard settings for `HttpClient` | less flexible |
| Service mesh (Istio, Envoy) | uniform for all services without code changes | extra infrastructure ([Kubernetes](../../../kubernetes/overview.en.md)) |
| A message queue instead of a call | decoupling in time ([module 08](../08-messaging-and-events/basics.en.md)) | latency, eventual consistency |

## Try it yourself

<details>
<summary>1. What happens if the timeout is removed and a dependency that hung forever is called from 100 parallel requests?</summary>

Every request occupies a thread (or task) and a connection forever; after a while resources run out, and the service stops responding even to requests unrelated to the dependency. A timeout limits the loss: the resource is freed after a set time.

</details>

<details>
<summary>2. Set <code>MinimumThroughput = 100</code> in the breaker. What changes in the experiment?</summary>

Four failed calls no longer open the circuit: the threshold is not reached, and the fifth call reaches the dependency again (`dependencyCalls` becomes 5). A minimum number of calls protects against deciding on one or two random failures, but with too large a value the breaker opens late.

</details>

<details>
<summary>3. Why must retries be done only for idempotent operations?</summary>

If a request was executed but the response got lost (a timeout), a retry executes it a second time: two orders, two charges. Idempotency (a key, a check by id) makes a retry safe ([module 05](../05-api-design/basics.en.md), [module 08](../08-messaging-and-events/basics.en.md)).

</details>

## Beginner mistakes

- ❌ No timeout → ✅ set one for every network call.
- ❌ Retrying everything → ✅ only temporary errors and idempotent operations.
- ❌ Instant retries without a pause → ✅ exponential backoff with jitter.
- ❌ Retries at every layer of a chain → ✅ at one layer, otherwise they multiply.
- ❌ Ignoring `CancellationToken` → ✅ pass the token to calls down the stack.
- ❌ An unbounded queue → ✅ limit its length and reject the excess.

## Summary

- A cascading failure starts with one slow dependency; protection is a set of strategies around a call.
- A timeout cuts the wait; a retry heals temporary failures but only for idempotent operations, with backoff and jitter.
- A circuit breaker stops calling a failed dependency and checks its recovery with a probe call.
- Rate limiting, bulkhead and load shedding limit load and isolate failure.
- Retries at several layers multiply: 4 attempts at 3 layers give 64 calls.

**Next:** individual calls are now reliable, but an operation that changes data in several services at once can still get stuck halfway. How to finish it or roll it back is in [module 10 · Distributed transactions](../10-distributed-transactions/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — circuit breaker, bulkhead, rate limiting, order of strategies
- Before: [08 · Messaging and events](../08-messaging-and-events/basics.en.md)
- Next module: [10 · Distributed transactions](../10-distributed-transactions/basics.en.md)
- Analogue: [Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [Polly: retry](https://www.pollydocs.org/strategies/retry.html)
- [Polly: timeout](https://www.pollydocs.org/strategies/timeout.html)
- [Polly: circuit breaker](https://www.pollydocs.org/strategies/circuit-breaker.html)
