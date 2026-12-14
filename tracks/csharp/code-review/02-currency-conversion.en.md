---
title: "02 · Converting payments by exchange rate"
lang: en
track: csharp
kind: code-review
doc: task
slug: 02-currency-conversion
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 02 · Converting payments by exchange rate 🟡

🌐 [Русский](02-currency-conversion.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Reporting has to convert payments into one currency. The PR adds a rate service.

- The rate comes from an external HTTP API: `GET rates/{from}/{to}` answers `{"rate": 1.08}`.
- The rate is cached for 10 minutes.
- The service is registered as a **singleton** and is used by parallel requests.
- `ConvertAllAsync` returns amounts in the same order as the payments.
- An API error must reach the caller and must not get into the cache.
- Cancellation through `CancellationToken` stops the waiting.
- The `HttpClient` lives as long as the application and is configured at startup (`PooledConnectionLifetime`, `BaseAddress`). Currency codes are three ISO 4217 letters, the caller validates them.

## Code

`RateService.cs`:

```csharp
using System.Net.Http.Json;

namespace Shop.Billing;

public sealed record Payment(string Currency, decimal Amount);

public sealed record RateResponse(decimal Rate);

public sealed class RateService(HttpClient http, TimeProvider time)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly Dictionary<string, (decimal Rate, DateTimeOffset LoadedAt)> _cache = new();

    public async Task<decimal> GetRateAsync(string from, string to, CancellationToken ct = default)
    {
        var key = from + to;

        if (_cache.TryGetValue(key, out var cached) && time.GetUtcNow() - cached.LoadedAt < Lifetime)
        {
            return cached.Rate;
        }

        var response = await http.GetAsync($"rates/{from}/{to}");
        var body = await response.Content.ReadFromJsonAsync<RateResponse>(ct);

        _cache[key] = (body!.Rate, time.GetUtcNow());
        return body.Rate;
    }

    public async Task<IReadOnlyList<decimal>> ConvertAllAsync(
        IEnumerable<Payment> payments, string to, CancellationToken ct = default)
    {
        var results = new List<decimal>();

        payments.ToList().ForEach(async payment =>
        {
            var rate = await GetRateAsync(payment.Currency, to, ct);
            results.Add(payment.Amount * rate);
        });

        return results;
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that. You can also do it in the chat with `/review-me csharp 02`: Claude compares your comments with the walkthrough.

## Walkthrough

<details><summary>How many problems are here</summary>

**4 problems:** 3 blockers and 1 important one. There are also three places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · blocker · a `Dictionary` in a singleton service**

`Dictionary<TKey,TValue>` does not support writes from several threads at once. Under load .NET may detect this and throw `InvalidOperationException: Operations that change non-concurrent collections must have exclusive access…` — that is the exception you get with 500 parallel requests for different rates. It may also silently return wrong data.

The race cannot be reproduced reliably, so there is no test for this item.

Fix: `ConcurrentDictionary<TKey,TValue>`.

**PR comment:** "The service is a singleton, but the cache is a plain `Dictionary`. We need a `ConcurrentDictionary`."

</details>

<details><summary>Problem 2</summary>

**Line 24 · important · the token is not passed to the request**

`ct` is passed to reading the body but not to `GetAsync`. Until the server answers, cancellation has no effect: the caller waits for the response or for `HttpClient.Timeout` (100 seconds by default).

Fix: pass `ct` to the request.

**PR comment:** "`GetAsync` is called without `ct`: cancellation will not stop the wait for the response."

</details>

<details><summary>Problem 3</summary>

**Lines 24–27 · blocker · an API error becomes a rate of 0 and is cached**

The response status is not checked. A 503 with the body `{"error":"unavailable"}` is parsed without errors: there is no `rate` field, so the record parameter gets the default value, 0. This zero is cached for 10 minutes, and every amount for this pair becomes zero.

Fix: `GetFromJsonAsync` (throws `HttpRequestException` for a non-success status) or `response.EnsureSuccessStatusCode()`. To be stricter, also check that the rate is positive.

**PR comment:** "Blocker: on a 503 we get `Rate = 0` and cache it. The status has to be checked."

</details>

<details><summary>Problem 4</summary>

**Lines 36–40 · blocker · an `async` lambda in `ForEach`**

`List<T>.ForEach` takes an `Action<T>`, so the lambda becomes `async void`. Nobody awaits it: the method returns the list before the rates arrive, empty or partly filled. The order is not kept, `results.Add` may be called from several threads, and the caller cannot catch an exception from `async void`: unhandled, it terminates the process.

Fix: `await Task.WhenAll(payments.Select(async p => …))` — the results come in the order of the source sequence. For large batches limit the number of parallel requests (`Parallel.ForEachAsync` or `SemaphoreSlim`).

**PR comment:** "Blocker: `ForEach` does not await an async lambda, the method returns an incomplete list. We need `Task.WhenAll`."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 9.** The `HttpClient` comes from outside and the service does not dispose it. That is right: the service does not own it.
- **Line 17.** The key `from + to` has no separator. Codes always have three letters and are validated by the caller, so two different pairs cannot give one key.
- **No `ConfigureAwait(false)`.** Application code without a synchronization context (ASP.NET Core) does not need it. In a general-purpose library the remark would be fair.

</details>

<details><summary>Remarks that do not count</summary>

The cache does not protect against simultaneous misses: a hundred payments in one currency with an empty cache send a hundred identical requests. After moving to `Task.WhenAll` this becomes visible. The requirements do not forbid it, but it is worth a comment; the solution is to cache a `Lazy<Task<decimal>>` or use `HybridCache`. Also, the `HttpResponseMessage` from line 24 is not disposed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/RateService.cs](code/Fixed/RateService.cs), [code/Tests/RateTests.cs](code/Tests/RateTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~RateTests"
```

</details>

<details><summary>Related materials</summary>

- [10 · Async/await](../modules/10-async-await/overview.en.md)
- [Caching](../recipes/caching/overview.en.md)
- [Resilient HttpClient](../recipes/http-client-resilience/overview.en.md)

</details>

<details><summary>Sources</summary>

- [`Dictionary<TKey,TValue>: Thread Safety`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)
- [HttpClient.Timeout](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout)
- [async](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/async)
- [System.Text.Json: required properties](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/required-properties)

</details>
