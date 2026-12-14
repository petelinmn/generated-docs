---
title: "Blazor: the first app and render modes"
lang: en
track: blazor
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: the first app and render modes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor is the UI framework that ships with ASP.NET Core: the interface is described with Razor components (HTML and C#) instead of JavaScript. The same component can be rendered on the server to plain HTML, run on the server with updates over SignalR, or run in the browser on WebAssembly. Where it runs is set by its render mode.

## Key ideas

- A component is a `.razor` file: markup plus a `@code` block with state, parameters and methods.
- After an event handler Blazor re-renders the component by itself and changes only the differences in the DOM.
- Without a render mode a page is static (Static SSR): there is HTML, but `@onclick` handlers do not work.
- `@rendermode` makes a component interactive: `InteractiveServer`, `InteractiveWebAssembly` or `InteractiveAuto`.
- Interactive components are prerendered on the server first by default, so they are initialized twice.
- Components are tested without a browser with the bUnit library.

## Minimal example

```razor
<h1>Hello, @Name!</h1>
<p>Clicked @count times</p>
<button @onclick="Increment">Click me</button>

@code {
    [Parameter]
    public string Name { get; set; } = "Blazor";

    private int count;

    private void Increment() => count++;
}
```

## When to use and when not

- ✅ The team writes C#, needs an interactive web UI and shares types and validation with the server.
- ✅ Internal applications, admin panels, forms on top of an existing ASP.NET Core app.
- ❌ You need the rich ecosystem of JavaScript libraries — [React](../../../react/overview.en.md) or [Angular](../../../angular/overview.en.md) is simpler.
- ❌ A public site where the first load must be tiny and there is almost no interactivity: Static SSR or plain HTML is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | creating a project, its structure, the first component, render modes |
| [2. Advanced](advanced.en.md) | what the server sends to the browser, prerendering, choosing a mode, `HtmlRenderer` |
| [3. Expert](expert.en.md) | how it works, template and API reference, gotchas, interview questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and a host, plus [exercise solutions](code/Solutions/) |
| [6. Tests](code/Tests/) | `dotnet test` in the `code/` folder |

## Related materials

- Prerequisites: [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md), [C#: DI and configuration](../../../csharp/modules/13-di-config-logging/overview.en.md)
- Next: [02 · Components and Razor](../02-components-and-razor/overview.en.md)
- The same idea in other tracks: [React](../../../react/overview.en.md), [Angular](../../../angular/overview.en.md)
