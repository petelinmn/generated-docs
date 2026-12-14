---
title: "08 · Sending notifications with retries"
lang: en
track: csharp
kind: code-review
doc: task
slug: 08-notification-retry
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 08 · Sending notifications with retries 🟡

🌐 [Русский](08-notification-retry.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds sending of notifications to an external service: `POST notifications`.

- No more than **3 attempts** in total, with pauses of 1 and 2 seconds between them.
- Retry only on temporary failures: a network error, a timeout, statuses 408, 429 and 5xx.
- On any other 4xx return `false` at once.
- If all attempts fail, return `false`.
- Programming and configuration errors must not be presented as a failed delivery.
- Cancellation by the caller results in `OperationCanceledException`.
- The service recognizes repeats by an identifier in the text, duplicates are not a problem. The `HttpClient` is configured at startup.

## Code

`Notifier.cs`:

```csharp
using System.Net.Http.Json;

namespace Shop.Notifications;

public sealed record Notification(string UserId, string Text);

public sealed class Notifier(HttpClient http, TimeProvider time)
{
    private const int MaxAttempts = 3;

    public async Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "notifications")
        {
            Content = JsonContent.Create(notification),
        };

        for (var attempt = 0; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                var response = await http.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(attempt), time, ct);
        }

        return false;
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 1 blocker and 4 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · blocker · one `HttpRequestMessage` for all attempts**

A request object can be sent only once. The second attempt throws `InvalidOperationException`, the empty `catch` hides it, and no retry ever reaches the service.

Fix: create a new request inside the loop (or use `PostAsJsonAsync`).

**PR comment:** "Blocker: sending the same `HttpRequestMessage` again always fails, retries do not work."

</details>

<details><summary>Problem 2</summary>

**Line 18 · important · four attempts instead of three**

`attempt = 0; attempt <= MaxAttempts` runs for 0, 1, 2 and 3.

Fix: `attempt < MaxAttempts`, or number from 1 and keep `<=`.

**PR comment:** "The loop makes 4 attempts with `MaxAttempts = 3`."

</details>

<details><summary>Problem 3</summary>

**Lines 22–27 · important · permanent errors are retried too**

Any non-success status leads to a retry. A `400` or `401` will not be cured by repeating: extra load and delay for the caller.

Fix: retry only 408, 429 and 5xx, return `false` for the rest.

**PR comment:** "We retry even 400 and 401. Check whether the failure is temporary."

</details>

<details><summary>Problem 4</summary>

**Lines 29–31 · important · an empty `catch (Exception)`**

It hides everything: a wrong `BaseAddress`, a serialization error, sending a request twice. The method returns `false` and nothing is left in the logs. This is why the blocker above would stay unnoticed.

Fix: catch `HttpRequestException` and a timeout (`OperationCanceledException` when `ct` is not cancelled), let the rest go up; log what you catch.

**PR comment:** "The empty `catch` hides configuration and code errors. Catch only network failures and log them."

</details>

<details><summary>Problem 5</summary>

**Line 33 · important · wrong pauses**

The first pause is `TimeSpan.FromSeconds(0)`, so the first retry is immediate. And after the last failed attempt the method waits a few more seconds for nothing.

Fix: pauses of 1 and 2 seconds only **between** attempts.

**PR comment:** "The first retry has no pause, and there is a useless wait after the last attempt."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 24.** Checking `IsSuccessStatusCode` instead of `EnsureSuccessStatusCode` is right: a non-success status is an expected outcome here, not an exception.
- **Line 33.** `Task.Delay` with a `TimeProvider` is not decoration: in tests the pauses pass instantly.

</details>

<details><summary>Remarks that do not count</summary>

The responses and the request are not disposed (`using`). `429` and `503` may carry a `Retry-After` header worth honoring. A hand-written retry loop is better replaced with a ready handler: `Microsoft.Extensions.Http.Resilience` or Polly, with jitter in the pauses.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/Notifier.cs](code/Fixed/Notifier.cs), [code/Tests/NotifierTests.cs](code/Tests/NotifierTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~NotifierTests"
```

</details>

<details><summary>Related materials</summary>

- [Resilient HttpClient](../recipes/http-client-resilience/overview.en.md)
- [Polly](../libraries/polly/overview.en.md)
- [08 · Exceptions](../modules/08-exceptions/overview.en.md)
- [10 · Async/await](../modules/10-async-await/overview.en.md)

</details>

<details><summary>Sources</summary>

- [HttpRequestMessage](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestmessage)
- [HttpClient.SendAsync](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.sendasync)
- [Build resilient HTTP apps](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)

</details>
