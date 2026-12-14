---
title: "Blazor: render modes"
lang: en
track: blazor
kind: module
doc: overview
slug: 08-render-modes
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: render modes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A render mode decides where a component runs and whether it can react to actions. One page can mix static HTML and interactive "islands".

## Key ideas

- Static SSR is HTML only, without handlers.
- Interactive Server, WebAssembly and Auto are the interactive modes.
- Prerendering renders a component on the server before it becomes interactive.
- `RendererInfo` and `AssignedRenderMode` tell a component where it is.
- Only serializable parameters cross a render mode boundary.

## Minimal example

```razor
<Ex02_Counter Start="5" @rendermode="InteractiveServer" />
```

## When to use and when not

- ✅ Static by default, interactivity where needed.
- ✅ Disabled controls while the component is not interactive.
- ❌ Delegates and non-serializable objects as parameters across a boundary.
- ❌ A WebAssembly component inside a server one and vice versa.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | four modes, `@rendermode`, prerendering |
| [2. Advanced](advanced.en.md) | islands, switching prerendering off, what arrives in HTML |
| [3. Expert](expert.en.md) | boundaries, serialization, gotchas, interview questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, a server and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 08 level 6` |

## Related materials

- Prerequisites: [01 · The first app](../01-first-app/overview.en.md), [05 · Lifecycle](../05-lifecycle/overview.en.md)
- Next: [09 · DI and state](../09-dependency-injection-and-state/overview.en.md)
- [React: server rendering](../../../react/overview.en.md), [Angular: SSR and hydration](../../../angular/overview.en.md)
- [17 · Interactive Server in depth](../17-interactive-server-in-depth/overview.en.md)
- [MudBlazor](../../libraries/mudblazor/overview.en.md)
