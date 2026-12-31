---
title: "Outgoing HTTP calls"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 13-http-clients
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Outgoing HTTP calls

🌐 [Русский](overview.ru.md) · **English**

## In short

Web applications often call other services. An `HttpClient` in .NET has to be created and reused correctly: `IHttpClientFactory` manages handlers and connections, and the standard resilience handler adds timeouts, retries and a circuit breaker.

## Key ideas

- Do not create `new HttpClient()` for every request.
- A typed client hides addresses and formats behind a method interface.
- A `DelegatingHandler` is middleware for outgoing calls.
- Only what is safe to repeat may be retried.
- Every call has a timeout and a cancellation token.

## Minimal example

```csharp
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https://catalog.example.com/"));
```

## When to use it and when not

- ✅ The factory in any server application with DI.
- ❌ In a short console utility one `HttpClient` for its whole run is enough.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | IHttpClientFactory, typed clients |
| [2. Advanced theory](advanced.en.md) | handlers, resilience, cancellation |
| [3. Expert theory](expert.en.md) | the connection pool, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 13-http-clients level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 13-http-clients level 6` |

## Related materials

- Prerequisites: [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md), [07 · DI](../07-configuration-and-di/overview.en.md)
- Recipe: [resilient HTTP client](../../../csharp/recipes/http-client-resilience/overview.en.md)
- Libraries: [Polly](../../../csharp/libraries/polly/overview.en.md), [Refit](../../../csharp/libraries/refit/overview.en.md)
- Security: [SSRF](../../../application-security/modules/06-ssrf/overview.en.md)
- Next step: [14 · Background services](../14-background-services/overview.en.md)
- [08 · HTTP client (Rust web)](../../../rust-web/modules/08-http-client/overview.en.md)
