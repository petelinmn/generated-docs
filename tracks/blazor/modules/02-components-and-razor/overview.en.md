---
title: "Blazor: components and Razor"
lang: en
track: blazor
kind: module
doc: overview
slug: 02-components-and-razor
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: components and Razor

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A component is a piece of UI with its own markup and behaviour. Razor is a syntax that puts C# into HTML through the `@` character. Components receive data through parameters and accept nested markup from their parent.

## Key ideas

- `@` switches from HTML to C#: expressions, `@if`, `@foreach`, the `@code` block.
- A public property with `[Parameter]` is an input of the component; `[EditorRequired]` reminds you to set it.
- Nested markup arrives in the `ChildContent` parameter of type `RenderFragment`.
- Extra attributes can be captured (`CaptureUnmatchedValues`) and passed to an element with `@attributes`.
- Values are HTML-encoded; only `MarkupString` inserts raw HTML.
- Do not change your own parameters: the parent overwrites them.

## Minimal example

```razor
<div class="alert">
    <strong>@Title</strong>
    @ChildContent
</div>

@code {
    [Parameter, EditorRequired]
    public string Title { get; set; } = "";

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

## When to use and when not

- ✅ Move repeated markup and self-contained parts of a screen into components.
- ✅ Make components with parameters instead of copying pages.
- ❌ Do not turn every `<div>` into a component: each one has a rendering cost and an API to maintain.
- ❌ Do not use `MarkupString` for data from users.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Razor syntax, parameters, `ChildContent` |
| [2. Advanced](advanced.en.md) | splatting, `MarkupString`, partial classes, CSS isolation |
| [3. Expert](expert.en.md) | how Razor compiles, directive reference, gotchas, interview questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and [exercise solutions](code/Solutions/) |
| [6. Tests](code/Tests/) | `dotnet test` in the `code/` folder |

## Related materials

- Prerequisites: [01 · The first app](../01-first-app/overview.en.md)
- Next: [03 · Data binding and events](../03-data-binding-and-events/overview.en.md)
- The same idea in other tracks: [React](../../../react/overview.en.md), [Angular](../../../angular/overview.en.md)
