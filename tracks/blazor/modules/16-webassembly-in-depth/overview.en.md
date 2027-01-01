---
title: "Blazor: WebAssembly in depth"
lang: en
track: blazor
kind: module
doc: overview
slug: 16-webassembly-in-depth
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly in depth

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor WebAssembly runs .NET right in the browser. The application can be just a set of static files, but everything in it is visible to the user, and the first load requires downloading the runtime and the assemblies.

## Key ideas

- Code runs in the browser sandbox, on one thread by default.
- `HttpClient` is a wrapper over `fetch`: CORS rules apply.
- `[JSImport]` and `[JSExport]` connect C# and JavaScript without `IJSRuntime`.
- Lazy loading postpones assemblies until the first navigation.
- Trimming reduces size, AOT speeds up computation at the price of size.
- There are no secrets in a client.

## Minimal example

```razor
<p>IsBrowser: @OperatingSystem.IsBrowser()</p>
<p>Renderer: @RendererInfo.Name</p>
```

In WebAssembly these are `True` and `WebAssembly`.

## When to use it, and when not

- ✅ Interactive applications that must work without a permanent connection.
- ✅ Static file hosting and a public API.
- ❌ Pages where an instant first load on a weak network matters.
- ❌ Logic the user must not see or change.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a standalone application, `HttpClient`, settings |
| [2. Advanced](advanced.en.md) | interop, lazy loading |
| [3. Expert](expert.en.md) | size, AOT, threads, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | an application (`dotnet run --project Examples`) and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 16 level 6` |

## Related materials

- Prerequisites: [08 · Render modes](../08-render-modes/overview.en.md), [11 · JavaScript interop](../11-js-interop/overview.en.md)
- Next: [17 · Interactive Server in depth](../17-interactive-server-in-depth/overview.en.md)
- [JavaScript: modules](../../../javascript/overview.en.md)
- [01 · The WebAssembly model (Rust Wasm)](../../../rust-wasm/modules/01-wasm-model/overview.en.md)
