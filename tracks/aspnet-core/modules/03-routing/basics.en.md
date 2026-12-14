---
title: "Routing: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, [middleware](../02-middleware/basics.en.md) · **Time:** ~1 h

## Why it matters

The server receives a method and a path. It has to decide which code handles them and pull values out of the path.

## Templates

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/users", () => "list");
app.MapGet("/users/{id}", (string id) => $"user {id}");
app.MapGet("/users/me", () => "me");
app.MapGet("/posts/{year}/{month?}", (int year, int? month) => $"{year}-{month?.ToString() ?? "all"}");
app.MapGet("/files/{**path}", (string path) => $"file {path}");
app.MapPost("/users", () => Results.StatusCode(201));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/users", "/users/7", "/users/me", "/posts/2026", "/posts/2026/12", "/files/a/b.txt" })
    Console.WriteLine($"{path} -> {await http.GetStringAsync(path)}");
Console.WriteLine((int)(await http.DeleteAsync("/users")).StatusCode);
Console.WriteLine((int)(await http.GetAsync("/nope")).StatusCode);
await app.StopAsync();
```

```text
/users -> list
/users/7 -> user 7
/users/me -> me
/posts/2026 -> 2026-all
/posts/2026/12 -> 2026-12
/files/a/b.txt -> file a/b.txt
405
404
```

- `{id}` is a parameter, `{month?}` an optional one, `{**path}` the whole remainder including slashes.
- `/users/me` beats `/users/{id}`: a literal is more specific.
- The path exists but not the method — `405`; no such path — `404`.

## Groups

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var api = app.MapGroup("/api/v1");
var orders = api.MapGroup("/orders");
orders.MapGet("/", () => "all orders");
orders.MapGet("/{id:int}", (int id) => $"order {id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/api/v1/orders"));
Console.WriteLine(await http.GetStringAsync("/api/v1/orders/5"));
await app.StopAsync();
```

```text
all orders
order 5
```

Common requirements hang on a group: authorization, filters, metadata.

## Beginner mistakes

- ❌ Verbs in the address (`/getUser`) → ✅ an HTTP method and a noun.
- ❌ Concatenating addresses from strings → ✅ link generation.
- ❌ Two identical templates → ✅ one; otherwise an error at request time.

## Related materials

- [REST and resource design](../../../software-design/modules/15-rest-architecture/overview.en.md)

## Sources

- [ASP.NET Core: Routing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0)
