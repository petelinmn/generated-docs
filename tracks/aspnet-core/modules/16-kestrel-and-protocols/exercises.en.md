---
title: "Exercises: Kestrel and protocols"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Kestrel and protocols

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 Your own limit on an endpoint

**Task:** a global limit of 10 bytes, and 1000 on `/upload`.

**Expected result:**

```text
413
100
```

<details><summary>Hint</summary>

The `[RequestSizeLimit]` attribute from `Microsoft.AspNetCore.Mvc`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 10);
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/small", async (HttpRequest r) => { using var s = new StreamReader(r.Body); return (await s.ReadToEndAsync()).Length; });
app.MapPost("/upload", [RequestSizeLimit(1000)] async (HttpRequest r) => { using var s = new StreamReader(r.Body); return (await s.ReadToEndAsync()).Length; });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var body = new string('x', 100);
Console.WriteLine((int)(await http.PostAsync("/small", new StringContent(body))).StatusCode);
Console.WriteLine(await (await http.PostAsync("/upload", new StringContent(body))).Content.ReadAsStringAsync());
await app.StopAsync();
```

</details>

## 2. 🟡 A path prefix from a proxy

**Task:** the application is published behind a proxy under `/shop`; links must take it into account.

**Expected result:**

```text
/shop /shop/items
```

<details><summary>Hint</summary>

`UsePathBase`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UsePathBase("/shop");
app.UseRouting();

app.MapGet("/items", (HttpContext c, LinkGenerator links) => $"{c.Request.PathBase} {links.GetPathByName(c, "items")}").WithName("items");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/shop/items"));
await app.StopAsync();
```

If the proxy passes the prefix in a header, enable `ForwardedHeaders.XForwardedPrefix`.

</details>

## 3. 🟡 Learning about the protocol and connection

**Task:** two requests in a row from one client must go over one connection.

**Expected result:**

```text
same client: True
other client: False
```

<details><summary>Hint</summary>

Compare `HttpContext.Connection.Id`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/connection", (HttpContext c) => c.Connection.Id);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = await http.GetStringAsync("/connection");
var second = await http.GetStringAsync("/connection");
using var other = new HttpClient { BaseAddress = http.BaseAddress };
Console.WriteLine($"same client: {first == second}");
Console.WriteLine($"other client: {first == await other.GetStringAsync("/connection")}");
await app.StopAsync();
```

</details>
