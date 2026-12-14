---
title: "Blazor: data and HTTP — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: data and HTTP — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood: two different `HttpClient`s

On the server `HttpClient` is the ordinary .NET client. In WebAssembly the browser performs requests through `fetch`: CORS and browser cookies apply, and handler settings such as a proxy or your own certificates do not work.

## Where to get data

| Mode | How | Note |
|---|---|---|
| Static SSR, Interactive Server | straight from services and the database | no extra HTTP |
| WebAssembly | HTTP or gRPC-Web to an API | no secrets in the client |
| Auto | an interface, two implementations | registered in both projects |

## EF Core in Blazor Server

`DbContext` is not thread-safe, and a circuit lives long. Register `AddDbContextFactory<T>()` and create a context per operation: `await using var db = await factory.CreateDbContextAsync(token);`.

## Gotchas

### Gotcha: parallel operations on one context

Two handlers interleaving at `await` use one `DbContext` — the exception "A second operation was started…".

### Gotcha: calling your own API over HTTP from the server

A server component that calls its own API over HTTP does not pass the user's cookies automatically and makes an extra network round trip. Call the service directly.

### Gotcha: streaming rendering and headers

After a streaming response has started, the status and headers cannot change: redirects and `NotFound` are then done by the script. Make decisions that affect the response before the first `await`.

### Gotcha: prerendering requests twice

See `[PersistentState]` in [module 09](../09-dependency-injection-and-state/advanced.en.md).

## Reference

| Tool | Purpose |
|---|---|
| `AddHttpClient<TClient>` | a typed client |
| `GetFromJsonAsync`, `PostAsJsonAsync` | JSON requests |
| `HttpValidationProblemDetails` | validation errors from an API |
| `[StreamRendering]` | a staged static response |
| `CancellationTokenSource` | cancellation |
| `IDbContextFactory<T>` | a context per operation |

## Trade-offs and alternatives

- **Direct access or an API.** An API is needed if there are other clients or WebAssembly; otherwise it is an extra layer.
- **REST or gRPC-Web.** gRPC-Web gives a contract and compactness, REST is easier to debug.

## Interview questions

**1. How is `HttpClient` different in WebAssembly?**

<details><summary>Answer</summary>

It uses the browser's `fetch` with all its limits.

</details>

**2. How do you avoid keeping a connection string in the client?**

<details><summary>Answer</summary>

The client talks only to an API.

</details>

**3. What does `[StreamRendering]` do?**

<details><summary>Answer</summary>

It sends a placeholder at once and the finished markup later in the same response.

</details>

**4. Why cancel requests?**

<details><summary>Answer</summary>

To free resources and not receive a stale answer.

</details>

**5. What is debounce?**

<details><summary>Answer</summary>

Waiting for a pause before acting.

</details>

**6. How do you work with EF Core in Interactive Server?**

<details><summary>Answer</summary>

A context factory.

</details>

**7. How do you show API validation errors?**

<details><summary>Answer</summary>

Read `ValidationProblemDetails`.

</details>

**8. Does a server component need HTTP?**

<details><summary>Answer</summary>

No.

</details>

**9. What of a WebAssembly app is visible in the browser?**

<details><summary>Answer</summary>

All the code and configuration of the client.

</details>

**10. Which states should a screen have?**

<details><summary>Answer</summary>

Loading, error, empty, data.

</details>

## Related materials

- Next: 11 · JavaScript interop — see the [roadmap](../../overview.en.md)
- [gRPC service](../../../csharp/recipes/grpc-service/overview.en.md)

## Sources

- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
- [Blazor with EF Core](https://learn.microsoft.com/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-11.0)
