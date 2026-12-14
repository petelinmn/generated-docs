---
title: "Outgoing HTTP calls: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Outgoing HTTP calls: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The factory creates a new lightweight `HttpClient` but reuses the handler chain with its connection pool. A chain lives for 2 minutes (`SetHandlerLifetime`) and is then replaced, which picks up DNS changes. Handlers are created in their own scope, not in the request scope.

```mermaid
flowchart LR
    C[HttpClient] --> D1[DelegatingHandler] --> D2[Resilience] --> P[SocketsHttpHandler: pool]
```

## Reference

| Setting | Default |
|---|---|
| `HttpClient.Timeout` | 100 seconds |
| `HandlerLifetime` | 2 minutes |
| `PooledConnectionLifetime` | unlimited |
| attempt timeout in the standard handler | 10 seconds |
| total timeout | 30 seconds |
| retries | 3, exponential delay with jitter |

An alternative to the factory: one `HttpClient` with `SocketsHttpHandler { PooledConnectionLifetime = … }` as a singleton.

## Gotchas

### The handler scope is not the request scope

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Marker>();
builder.Services.AddTransient<MarkerHandler>();
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/")).AddHttpMessageHandler<MarkerHandler>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

app.MapGet("/echo", (HttpRequest r) => r.Headers["X-Marker"].ToString());
app.MapGet("/run", async (Marker marker, IHttpClientFactory factory) =>
    $"request={marker.Id} handler={await factory.CreateClient("api").GetStringAsync("echo")}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/run"));
Console.WriteLine(await http.GetStringAsync("/run"));
await app.StopAsync();

class Marker { private static int next; public int Id { get; } = Interlocked.Increment(ref next); }

class MarkerHandler(Marker marker) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-Marker", marker.Id.ToString());
        return base.SendAsync(request, cancellationToken);
    }
}
```

```text
request=1 handler=2
request=3 handler=2
```

The handler holds its own `Marker`, shared by all requests. You cannot pass data of a particular request this way: use `IHttpContextAccessor` inside `SendAsync` or `HttpRequestMessage.Options`.

### A timeout looks like a cancellation

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");
app.MapGet("/slow", async (CancellationToken ct) => { await Task.Delay(5000, ct); return "done"; });

await app.StartAsync();
using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()), Timeout = TimeSpan.FromMilliseconds(200) };
try { await client.GetStringAsync("slow"); }
catch (TaskCanceledException e) { Console.WriteLine($"{e.GetType().Name}, inner: {e.InnerException?.GetType().Name}"); }
await app.StopAsync();
```

```text
TaskCanceledException, inner: TimeoutException
```

You can tell a timeout from a cancellation by the inner `TimeoutException`.

## Trade-offs and alternatives

- A hand-written client gives control, [Refit](../../../csharp/libraries/refit/overview.en.md) and generation from OpenAPI save code.
- Retries raise reliability and load at the same time.
- For frequent internal calls you can choose [gRPC](../18-realtime-and-grpc/overview.en.md).

## Interview questions

**1. Why is `new HttpClient()` per request bad?**

<details><summary>Answer</summary>

Socket exhaustion because of connections in TIME_WAIT.

</details>

**2. What is wrong with one eternal client?**

<details><summary>Answer</summary>

It may not notice DNS changes without `PooledConnectionLifetime`.

</details>

**3. What is a `DelegatingHandler`?**

<details><summary>Answer</summary>

A link in the pipeline of outgoing requests.

</details>

**4. What is a circuit breaker?**

<details><summary>Answer</summary>

A fuse: after a series of failures it temporarily does not call the service.

</details>

**5. When may you not retry?**

<details><summary>Answer</summary>

When the operation is not idempotent.

</details>

**6. Why add jitter to the delay?**

<details><summary>Answer</summary>

So that clients do not retry at the same moment.

</details>

**7. Does `GetAsync` throw on `500`?**

<details><summary>Answer</summary>

No; `GetStringAsync`, `GetFromJsonAsync` and `EnsureSuccessStatusCode` do.

</details>

**8. What is the default timeout?**

<details><summary>Answer</summary>

100 seconds.

</details>

**9. A typed client in a singleton?**

<details><summary>Answer</summary>

It captures one handler forever.

</details>

**10. How do you tell a timeout from a cancellation?**

<details><summary>Answer</summary>

By an `InnerException` of type `TimeoutException` or the token state.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a service client | `AddHttpClient<T>` |
| a common header | `DelegatingHandler` |
| resilience | `AddStandardResilienceHandler` |
| a large response | `ResponseHeadersRead` |

## Related materials

- [19 · Observability](../19-deployment-and-observability/overview.en.md)

## Sources

- [.NET: IHttpClientFactory troubleshooting](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory-troubleshooting)
- [.NET: HTTP resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
