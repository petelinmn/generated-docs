---
title: "Blazor: JavaScript interop"
lang: en
track: blazor
kind: module
doc: overview
slug: 11-js-interop
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor does not replace the whole browser API, so C# can call JavaScript and JavaScript can call C#. The calls are asynchronous and available only after the component is rendered in the browser.

## Key ideas

- `IJSRuntime.InvokeVoidAsync` / `InvokeAsync<T>`.
- .NET 10+: `GetValueAsync`, `SetValueAsync`.
- A module next to the component: `Name.razor.js` and `import`.
- `ElementReference` passes an element to JavaScript.
- `DotNetObjectReference` and `[JSInvokable]` for callbacks.
- Everything obtained from JavaScript is released in `DisposeAsync`.

## Minimal example

```razor
@inject IJSRuntime JS

<button @onclick='() => JS.InvokeVoidAsync("alert", "Hi")'>alert</button>
```

## When to use and when not

- ✅ The clipboard, storage, observers, third-party libraries.
- ✅ Frequent DOM events handled in JavaScript.
- ❌ Changing DOM that Blazor manages.
- ❌ Calling JavaScript during static rendering.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | calls, modules, `ElementReference` |
| [2. Advanced](advanced.en.md) | calls from JavaScript, disposal |
| [3. Expert](expert.en.md) | errors, modes, reference, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, modules and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 11 level 6` |

## Related materials

- Prerequisites: [05 · Lifecycle](../05-lifecycle/overview.en.md)
- Next: [12 · Authentication and authorization](../12-authentication/overview.en.md)
- [JavaScript](../../../javascript/overview.en.md)
- [14 · Testing Blazor components](../14-testing-bunit/overview.en.md)
- [16 · Blazor WebAssembly in depth](../16-webassembly-in-depth/overview.en.md)
- [03 · wasm-bindgen (Rust Wasm)](../../../rust-wasm/modules/03-wasm-bindgen/overview.en.md)
