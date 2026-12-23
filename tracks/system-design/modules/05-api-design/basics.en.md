---
title: "API design: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 05-api-design
part: 1
tags: [api-design, rest, grpc, idempotency, pagination, etag, problem-details]
versions: ".NET 11, C# 15, ASP.NET Core 11 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# API design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Data storage](../04-data-storage/basics.en.md), HTTP, Minimal API · **Time:** ~2 h

## What this module is about

The messenger's data from [module 04](../04-data-storage/basics.en.md) is stored reliably, but clients and other services will use it through an **API**: a programming interface, a set of operations a service promises to perform. Client applications cannot be updated at the same moment as the server: old versions of a mobile app will keep working for years. So everything you have published has to be supported, and everything you did not think through (repeated requests, huge lists) will surface under load.

The module answers these questions:

1. **In what style to build an API** and how to name resources, methods and response codes.
2. **How to make a repeated request safe** (idempotency) and how not to lose someone else's change (ETag).
3. **How to return large lists** and report errors uniformly.

After the module you will be able to design and run a small orders API that withstands repeated requests, edit conflicts and growing lists. The next step is [replication and partitioning](../06-replication-and-partitioning/basics.en.md): how to scale the storage itself.

## API styles

An analogy: an API is a restaurant menu. The customer orders by the name of a dish and does not know how the kitchen works; and the restaurant cannot suddenly rename dishes without confusing regulars. A good menu is clear, stable and honestly says what to do if a dish is unavailable.

| | REST over HTTP | gRPC |
|---|---|---|
| Contract | OpenAPI (optional) | a `.proto` file (mandatory) |
| Format | usually JSON, human-readable | Protocol Buffers, compact binary |
| Streams | limited | client, server and bidirectional |
| From a browser | directly | needs gRPC-Web or a gateway |
| Usually | public APIs, mobile clients | calls between one's own services |

In REST (representational state transfer) data are **resources**, each with its own address; the operation is set by the HTTP method. gRPC details are in a [separate track](../../../grpc-and-protobuf/overview.en.md); REST is covered here because idempotency, pagination and response codes come up with it.

## Resources, methods and codes

Resources are named with plural nouns (`/orders/1`, `/chats/7/messages`), and the action is set by the method:

| Method | Meaning | Safe | Idempotent |
|---|---|---|---|
| GET | read | yes | yes |
| PUT | replace entirely | no | yes |
| DELETE | delete | no | yes |
| POST | create or perform an action | no | no |
| PATCH | change partially | no | no |

A **safe** method does not change server state; an **idempotent** one can be repeated: the result is the same as after a single call. Per RFC 9110, GET, HEAD, OPTIONS and TRACE are safe; they are also idempotent, as are PUT and DELETE. POST and PATCH are not declared so. That is exactly why repeating a POST "just in case" is dangerous.

| Code | When |
|---|---|
| 200 / 201 | success / a resource was created (its address is in the `Location` header) |
| 202 | accepted but not yet executed |
| 400 | invalid request |
| 404 | no such resource |
| 409 | conflict with the current state |
| 412 / 428 | precondition failed / precondition required |
| 422 | the request is understood but cannot be processed |
| 429 | too many requests |

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project and add ASP.NET Core:

```bash
dotnet new console -o api
cd api
```

In `api.csproj` add inside `<Project>`:

```xml
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

Place the files `Ex01_Idempotency.cs`, `Ex02_Pagination.cs` and `Ex03_OrdersApi.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts; the function `Show` that prints responses is given at its start.

## Idempotency

A client sent a POST "create an order" and the response got lost on the way (a mobile network break). What to do? Not repeating: perhaps the order does not exist. Repeating: perhaps there will be a second one. The solution: the client sends a unique key in the `Idempotency-Key` header; the server remembers the result by this key and on a repeat **returns the same response** without performing the action again.

The file `Ex01_Idempotency.cs`:

```csharp
// Example: idempotency keys: execute once, replay the stored result.
// Module: system-design/05-api-design (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Idempotency"
using System.Collections.Concurrent;

namespace ApiDesign.Examples;

public enum IdempotencyOutcome { Executed, Replayed, InProgress, KeyReused }

// Per process and without expiry. In production the record lives in the database,
// is written in the same transaction as the effect and is removed after a retention period.
public sealed class IdempotencyStore<TResult>
{
    private sealed record Entry(string Fingerprint, bool Done, TResult? Result);

    private readonly ConcurrentDictionary<string, Entry> _entries = new();

    public async Task<(IdempotencyOutcome Outcome, TResult? Result)> RunAsync(
        string key, string fingerprint, Func<Task<TResult>> action)
    {
        var pending = new Entry(fingerprint, Done: false, default);

        // TryAdd is the atomic claim: only one caller gets to run the action.
        while (!_entries.TryAdd(key, pending))
        {
            if (!_entries.TryGetValue(key, out Entry? existing)) continue;
            if (existing.Fingerprint != fingerprint) return (IdempotencyOutcome.KeyReused, default);
            return existing.Done
                ? (IdempotencyOutcome.Replayed, existing.Result)
                : (IdempotencyOutcome.InProgress, default);
        }

        try
        {
            TResult result = await action();
            _entries[key] = pending with { Done = true, Result = result };
            return (IdempotencyOutcome.Executed, result);
        }
        catch
        {
            _entries.TryRemove(key, out _); // let the client retry a failed attempt
            throw;
        }
    }
}
```

`RunAsync` takes the key, a request "fingerprint" (used to recognise the same key arriving with a different body) and the action itself. The first call with a new key atomically records an "in progress" mark (`TryAdd`) and runs the action. A repeat after completion receives the stored result (`Replayed`); a repeat during execution gets `InProgress`; the same key with another body gets `KeyReused`. If the action failed, the key is released so that the client can repeat. In production the record is kept in the database in the same transaction as the action itself; here, for clarity, it is an in-memory dictionary.

The file `Ex03_OrdersApi.cs` builds this into an orders API and adds protection against lost updates:

```csharp
// Example: a Minimal API with Idempotency-Key, ETag, If-Match and problem details.
// Module: system-design/05-api-design (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~OrdersApi"
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ApiDesign.Examples;

public sealed record NewOrder(string Item, int Quantity);
public sealed record OrderDto(int Id, string Item, int Quantity, int Version);

public static class OrdersApi
{
    private static string ETag(OrderDto order) => $"\"{order.Version}\"";

    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0"); // port 0: the OS picks a free port
        var app = builder.Build();

        var orders = new ConcurrentDictionary<int, OrderDto>();
        var idempotency = new IdempotencyStore<OrderDto>();
        int lastId = 0;

        app.MapPost("/orders", async (NewOrder body, HttpContext http) =>
        {
            string? key = http.Request.Headers["Idempotency-Key"];
            if (string.IsNullOrEmpty(key))
                return Results.Problem("Idempotency-Key header is required.", statusCode: 400);

            // A record's ToString covers every property, which is enough as a fingerprint here.
            var (outcome, order) = await idempotency.RunAsync(key, body.ToString(), () =>
            {
                int id = Interlocked.Increment(ref lastId);
                var created = new OrderDto(id, body.Item, body.Quantity, Version: 1);
                orders[id] = created;
                return Task.FromResult(created);
            });

            return outcome switch
            {
                IdempotencyOutcome.KeyReused => Results.Problem("The key was used with another payload.", statusCode: 422),
                IdempotencyOutcome.InProgress => Results.Problem("The original request is still running.", statusCode: 409),
                _ => Results.Created($"/orders/{order!.Id}", order),
            };
        });

        app.MapGet("/orders/{id:int}", (int id, HttpContext http) =>
        {
            if (!orders.TryGetValue(id, out OrderDto? order)) return Results.NotFound();
            http.Response.Headers.ETag = ETag(order);
            return Results.Ok(order);
        });

        app.MapPut("/orders/{id:int}", (int id, NewOrder body, HttpContext http) =>
        {
            if (!orders.TryGetValue(id, out OrderDto? current)) return Results.NotFound();

            string? ifMatch = http.Request.Headers.IfMatch;
            if (string.IsNullOrEmpty(ifMatch)) return Results.Problem("If-Match is required.", statusCode: 428);

            var updated = new OrderDto(id, body.Item, body.Quantity, current.Version + 1);

            // TryUpdate makes check-and-write one atomic step.
            if (ifMatch != ETag(current) || !orders.TryUpdate(id, updated, current))
                return Results.Problem("The order has changed.", statusCode: 412);

            http.Response.Headers.ETag = ETag(updated);
            return Results.Ok(updated);
        });

        await app.StartAsync();
        string address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

The start of `Program.cs`:

```csharp
using System.Net.Http.Json;
using ApiDesign.Examples;

var (app, address) = await OrdersApi.StartAsync();
await using var server = app;
using var client = new HttpClient { BaseAddress = address };

static async Task Show(string label, HttpResponseMessage r)
{
    string body = await r.Content.ReadAsStringAsync();
    Console.WriteLine($"{label}: {(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType} etag={r.Headers.ETag} {body}");
}

HttpRequestMessage Post(NewOrder order, string? key)
{
    var request = new HttpRequestMessage(HttpMethod.Post, "/orders") { Content = JsonContent.Create(order) };
    if (key is not null) request.Headers.Add("Idempotency-Key", key);
    return request;
}

// 1. Idempotent creation: a retry with the same key returns the same order.
await Show("POST key=k1", await client.SendAsync(Post(new("book", 2), "k1")));
await Show("POST key=k1 (retry)", await client.SendAsync(Post(new("book", 2), "k1")));
await Show("POST key=k1 other body", await client.SendAsync(Post(new("pen", 9), "k1")));
await Show("POST without key", await client.SendAsync(Post(new("book", 2), null)));
```

```text
POST key=k1: 201 application/json etag= {"id":1,"item":"book","quantity":2,"version":1}
POST key=k1 (retry): 201 application/json etag= {"id":1,"item":"book","quantity":2,"version":1}
POST key=k1 other body: 422 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"Unprocessable Entity","status":422,"detail":"The key was used with another payload."}
POST without key: 400 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Bad Request","status":400,"detail":"Idempotency-Key header is required."}
```

Walk-through:

- The first and second requests with the key `k1` returned **the same** order with `id` 1: the repeat did not create a second order.
- The same key with another body (`pen` instead of `book`) gives `422`: a key may not be reused for a different request.
- Without a key: `400`: the server requires the header so that a client cannot accidentally "forget" the protection.
- The errors arrived as `application/problem+json` with the fields `title`, `status`, `detail`: this is the RFC 9457 format (see the errors section below).

The codes `409` and `422` for the key follow the IETF draft for the `Idempotency-Key` header; it is a draft, not an RFC, and details may change.

## Optimistic concurrency: ETag and If-Match

Two clients opened an order, both edit it and save. Without protection the last one to write silently overwrites the first one's changes (a "lost update"). A solution without locks: the server returns a version label with the resource, an **ETag**, and when changing it the client sends the label in the `If-Match` header; if the server's version is already different, the change is rejected with code `412`.

The continuation of `Program.cs`:

```csharp
// 2. Optimistic concurrency with ETag and If-Match.
await Show("GET /orders/1", await client.GetAsync("/orders/1"));
HttpRequestMessage Put(string? ifMatch)
{
    var request = new HttpRequestMessage(HttpMethod.Put, "/orders/1") { Content = JsonContent.Create(new NewOrder("book", 5)) };
    if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
    return request;
}
await Show("PUT without If-Match", await client.SendAsync(Put(null)));
await Show("PUT If-Match \"1\"", await client.SendAsync(Put("\"1\"")));
await Show("PUT If-Match \"1\" again", await client.SendAsync(Put("\"1\"")));
await Show("GET missing", await client.GetAsync("/orders/99"));
```

```text
GET /orders/1: 200 application/json etag="1" {"id":1,"item":"book","quantity":2,"version":1}
PUT without If-Match: 428 application/problem+json etag= {"title":"Precondition Required","status":428,"detail":"If-Match is required."}
PUT If-Match "1": 200 application/json etag="2" {"id":1,"item":"book","quantity":5,"version":2}
PUT If-Match "1" again: 412 application/problem+json etag= {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.13","title":"Precondition Failed","status":412,"detail":"The order has changed."}
GET missing: 404  etag= 
```

Walk-through:

- `GET` returned the order and `etag="1"`, the version the client will remember.
- `PUT` without `If-Match` gives `428` (precondition required): the server does not allow changing blindly.
- `PUT` with `"1"` succeeded, the version became `"2"`, and the new ETag came back in the response.
- A repeated `PUT` with the old version `"1"` gives `412`: the order has already changed, and the client must reread it and decide how to merge the edits.
- The check and the write happen in one atomic step (`TryUpdate`): without it two simultaneous requests could both pass the check.

## Pagination

A chat's message list cannot be returned whole: the client needs a page. The first idea is an offset: "skip 2, take 2". But if a record is added at the head of the list between page requests, the offset "slides" and the same row lands on two pages. A cursor (keyset) is more reliable: "take 2 records older than the last one seen".

The file `Ex02_Pagination.cs`:

```csharp
// Example: offset pagination drifts under inserts, keyset pagination does not.
// Module: system-design/05-api-design (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Pagination"
using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace ApiDesign.Examples;

public sealed record Post(long Id, string Title);

public static class Pagination
{
    // Newest first.
    public static IReadOnlyList<Post> ByOffset(IEnumerable<Post> posts, int offset, int size) =>
        [.. posts.OrderByDescending(p => p.Id).Skip(offset).Take(size)];

    public static (IReadOnlyList<Post> Items, string? NextCursor) AfterCursor(
        IEnumerable<Post> posts, string? cursor, int size)
    {
        long before = cursor is null ? long.MaxValue : Decode(cursor);

        // One extra row tells whether there is a next page without a COUNT.
        List<Post> page = [.. posts.Where(p => p.Id < before).OrderByDescending(p => p.Id).Take(size + 1)];

        bool hasMore = page.Count > size;
        if (hasMore) page.RemoveAt(size);
        return (page, hasMore ? Encode(page[^1].Id) : null);
    }

    // Opaque to clients, so the server can change what it holds. Not signed: validate it.
    public static string Encode(long id) =>
        Base64Url.EncodeToString(Encoding.UTF8.GetBytes(id.ToString(CultureInfo.InvariantCulture)));

    public static long Decode(string cursor) =>
        long.Parse(Encoding.UTF8.GetString(Base64Url.DecodeFromChars(cursor)), CultureInfo.InvariantCulture);
}
```

`AfterCursor` reads one record more than the page size: the presence of the extra record says a next page exists, and a separate count of all rows is not needed. The cursor is the encoded id of the last record; it is opaque to the client, so the server may change its content later. The end of `Program.cs`:

```csharp
// 3. Pagination: offset repeats a row after an insert, keyset does not.
List<Post> posts = [.. Enumerable.Range(1, 4).Select(i => new Post(i, $"#{i}"))];
var first = Pagination.ByOffset(posts, 0, 2);
posts.Add(new Post(5, "new"));
var second = Pagination.ByOffset(posts, 2, 2);
Console.WriteLine("offset page 1: " + string.Join(",", first.Select(p => p.Id)));
Console.WriteLine("offset page 2: " + string.Join(",", second.Select(p => p.Id)) + "  (3 again)");

posts = [.. Enumerable.Range(1, 4).Select(i => new Post(i, $"#{i}"))];
var (k1, cursor) = Pagination.AfterCursor(posts, null, 2);
posts.Add(new Post(5, "new"));
var (k2, next) = Pagination.AfterCursor(posts, cursor, 2);
Console.WriteLine("keyset page 1: " + string.Join(",", k1.Select(p => p.Id)) + $" cursor={cursor}");
Console.WriteLine("keyset page 2: " + string.Join(",", k2.Select(p => p.Id)) + $" next={next ?? "null"}");
```

```text
offset page 1: 4,3
offset page 2: 3,2  (3 again)
keyset page 1: 4,3 cursor=Mw
keyset page 2: 2,1 next=null
```

Walk-through: while the client was reading the first page (messages 4 and 3), a new message 5 arrived. With an offset the second page shifted and showed 3 again. With the cursor `Mw` (the encoded id 3) the second page continued exactly from 2 and ended: `next=null` means there are no more pages. A cursor is also faster on large tables because it relies on an index ([module 04](../04-data-storage/basics.en.md)) rather than skipping rows.

## Errors

A uniform error format is **problem details** (RFC 9457): a response of type `application/problem+json` with the fields `type`, `title`, `status`, `detail`, `instance`. In ASP.NET Core `Results.Problem` returns it, as the outputs above show. A client parses errors the same way instead of guessing from message text. An error is returned with a suitable status code, not `200` with an `error` field in the body: otherwise proxies, caches and monitoring cannot tell success from failure.

## When to use

| Situation | What to choose |
|---|---|
| A public API for third-party developers and browsers | REST + JSON, contract in OpenAPI |
| Calls between one's own services, high load | gRPC |
| A mobile client that needs different sets of fields | REST with field selection, or GraphQL |
| An operation creates an order, a payment, an email | POST with `Idempotency-Key` |
| Several clients edit one resource | ETag + `If-Match` |
| A list grows or changes while being read | cursor pagination |

| Criterion | REST/JSON | gRPC | GraphQL |
|---|---|---|---|
| Ease of entry | high | medium | medium |
| Efficiency | medium | high | depends on the query |
| HTTP-level caching | yes, by default | no | hard |
| Strict contract | optional | mandatory | schema is mandatory |
| Client query flexibility | fixed resources | fixed methods | the client chooses fields |

## Try it yourself

<details>
<summary>1. Call <code>IdempotencyStore.RunAsync</code> twice at once with one key and a slow action. What does the second call get?</summary>

The second call gets the outcome `InProgress`, which the API turns into `409` with the text "The original request is still running": the key is already taken by a running request. After the first one finishes, a repeat gets the stored result (`Replayed`). This is how the protection works against a race of two repeats.

</details>

<details>
<summary>2. What happens if the server generates the ETag not from the version but from the current time?</summary>

The label would change on every read, and `If-Match` would almost never match: clients would get `412` for no reason. An ETag must change only when the resource itself changes.

</details>

<details>
<summary>3. Why is the cursor in the example encoded rather than returned as a bare number?</summary>

A client must not parse the cursor or rely on its structure: an opaque string lets the server change the content later (for example, add a sort key) without breaking clients. But encoding is not protection: the cursor must be validated on the server like any input.

</details>

## Beginner mistakes

- ❌ `200` with `{"error": ...}` → ✅ a suitable status code and problem details.
- ❌ A GET that changes data → ✅ GET only reads: browsers, caches and proxies repeat it.
- ❌ A list without a size limit → ✅ pagination with a maximum page size.
- ❌ Returning database entities as they are → ✅ separate DTOs: the table schema must not become the contract.
- ❌ A POST without repeat protection for a payment or an order → ✅ `Idempotency-Key`.
- ❌ Changing published behaviour "quietly" → ✅ versioning and compatibility ([advanced theory](advanced.en.md#versioning-and-compatibility)).

## Summary

- An API is a promise to clients: what is published must be supported, so it is designed with room for repeats, conflicts and growth.
- Resources are named with nouns, the action is set by the HTTP method; safe and idempotent methods may be repeated, POST and PATCH may not.
- `Idempotency-Key` makes a POST repeat safe: the server returns the stored result instead of a second action.
- ETag and `If-Match` protect against lost updates: an outdated change gets `412`.
- Cursor pagination neither duplicates nor loses records under inserts; errors are returned in the uniform problem details format with a real status code.

**Next:** the API gets more requests, and one database is no longer enough: data must be copied and split across servers. How this is done and what it costs is in [module 06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — an idempotency key store, versioning, compatibility
- Before: [04 · Data storage](../04-data-storage/basics.en.md)
- Next module: [06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md)
- Analogue: [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md), [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [IETF draft: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
