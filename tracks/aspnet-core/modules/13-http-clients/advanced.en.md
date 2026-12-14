---
title: "Outgoing HTTP calls: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Outgoing HTTP calls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## DelegatingHandler

A handler wraps every outgoing call: add a header, record a metric, pass a correlation identifier.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddTransient<ApiKeyHandler>();
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/")).AddHttpMessageHandler<ApiKeyHandler>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

app.MapGet("/echo", (HttpRequest r) => r.Headers["X-Api-Key"].ToString());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var api = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("api");
Console.WriteLine(await api.GetStringAsync("echo"));
await app.StopAsync();

class ApiKeyHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-Api-Key", "demo-key");
        return base.SendAsync(request, cancellationToken);
    }
}
```

```text
demo-key
```

## Resilience

The `Microsoft.Extensions.Http.Resilience` package adds a standard set: a total timeout, retries, a circuit breaker, a per-attempt timeout and a rate limiter.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.Extensions.Http.Resilience@11.1.0

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHttpClient("flaky", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/"))
    .AddStandardResilienceHandler(o => o.Retry.Delay = TimeSpan.FromMilliseconds(10));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

var attempts = 0;
app.MapGet("/unstable", () => Interlocked.Increment(ref attempts) < 3 ? Results.StatusCode(503) : Results.Ok("ok"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var client = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("flaky");
var response = await client.GetAsync("unstable");
Console.WriteLine($"{(int)response.StatusCode} after {attempts} attempts");
await app.StopAsync();
```

```text
200 after 3 attempts
```

## What may be retried

Retrying a `POST` can create a duplicate. Turn retries off for unsafe methods (`o.Retry.DisableForUnsafeHttpMethods()`) or use an idempotency key.

## Best practices

- Pass the request's `CancellationToken` to the outgoing call.
- For large responses use `HttpCompletionOption.ResponseHeadersRead`.
- Check an address that came from a user against [SSRF](../../../application-security/modules/06-ssrf/overview.en.md).

## Common mistakes

- ❌ A typed client inside a singleton: its handler is never renewed.
- ❌ Retries at all levels at once: requests multiply.

## Related materials

- [Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [.NET: Build resilient HTTP apps](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- [ASP.NET Core: Outgoing request middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-11.0#outgoing-request-middleware)
