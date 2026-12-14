---
title: "Exercises: Outgoing HTTP calls"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Outgoing HTTP calls

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 A named client

**Task:** a client `time` with a base address and the header `User-Agent: shop`.

**Expected result:**

```text
shop
```

<details><summary>Hint</summary>

Set `DefaultRequestHeaders` in `AddHttpClient`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHttpClient("time", c =>
{
    c.BaseAddress = new Uri("http://127.0.0.1:5187/");
    c.DefaultRequestHeaders.UserAgent.ParseAdd("shop");
});
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");
app.MapGet("/agent", (HttpRequest r) => r.Headers.UserAgent.ToString());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var client = app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("time");
Console.WriteLine(await client.GetStringAsync("agent"));
await app.StopAsync();
```

</details>

## 2. 🟡 404 as absence

**Task:** a client method returns `null` on `404` and throws on other errors.

**Expected result:**

```text
1: tea
2: null
3: error 500
```

<details><summary>Hint</summary>

Check `response.StatusCode` before `EnsureSuccessStatusCode`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");
app.MapGet("/items/{id}", (int id) => id switch { 1 => Results.Ok("tea"), 2 => Results.NotFound(), _ => Results.StatusCode(500) });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var id in new[] { 1, 2, 3 })
{
    try { Console.WriteLine($"{id}: {await Get(id) ?? "null"}"); }
    catch (HttpRequestException e) { Console.WriteLine($"{id}: error {(int?)e.StatusCode}"); }
}
await app.StopAsync();

async Task<string?> Get(int id)
{
    using var response = await http.GetAsync($"items/{id}");
    if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadFromJsonAsync<string>();
}
```

</details>

## 3. 🟡 Simple retries

**Task:** write a `DelegatingHandler` that retries a `GET` on `503` no more than twice.

**Expected result:**

```text
200, calls=3
```

<details><summary>Hint</summary>

A loop around `base.SendAsync`; dispose the failed response.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddTransient<Retry>();
builder.Services.AddHttpClient("api", c => c.BaseAddress = new Uri("http://127.0.0.1:5187/")).AddHttpMessageHandler<Retry>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");
var calls = 0;
app.MapGet("/u", () => Interlocked.Increment(ref calls) < 3 ? Results.StatusCode(503) : Results.Ok());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("api").GetAsync("u");
Console.WriteLine($"{(int)response.StatusCode}, calls={calls}");
await app.StopAsync();

class Retry : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            var response = await base.SendAsync(request, cancellationToken);
            if (request.Method != HttpMethod.Get || (int)response.StatusCode != 503 || attempt == 2) return response;
            response.Dispose();
            await Task.Delay(10, cancellationToken);
        }
    }
}
```

This is teaching code; in an application use the standard resilience handler.

</details>
