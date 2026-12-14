---
title: "Blazor: data and HTTP"
lang: en
track: blazor
kind: module
doc: overview
slug: 10-data-and-http
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: data and HTTP

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A data screen has four states: loading, error, empty and data. The server can read the source directly, a browser client only over HTTP, and a shared interface lets a component ignore the difference.

## Key ideas

- A typed `HttpClient` behind an interface.
- `404` is an answer, not an exception.
- Cancel a request when leaving the page and on new input.
- `[StreamRendering]` shows a placeholder while data loads on the server.
- API validation errors arrive as `ValidationProblemDetails`.

## Minimal example

```razor
@inject IProductSource Source

@code {
    private Product[]? products;

    protected override async Task OnInitializedAsync() =>
        products = await Source.ListAsync("", CancellationToken.None);
}
```

## When to use and when not

- ✅ A data source interface if a component lives both on the server and in the browser.
- ✅ Direct data access on the server without extra HTTP.
- ❌ A connection string in WebAssembly.
- ❌ `new HttpClient()` in a component.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the client, four states |
| [2. Advanced](advanced.en.md) | search with cancellation, streaming rendering |
| [3. Expert](expert.en.md) | server and browser, EF Core, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, a server and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 10 level 6` |

## Related materials

- Prerequisites: [09 · DI and state](../09-dependency-injection-and-state/overview.en.md)
- Next: [11 · JavaScript interop](../11-js-interop/overview.en.md)
- [HTTP client resilience](../../../csharp/recipes/http-client-resilience/overview.en.md), [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- [TanStack Query](../../../react/overview.en.md)
