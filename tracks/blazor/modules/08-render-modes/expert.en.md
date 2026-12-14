---
title: "Blazor: render modes — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: render modes — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

An interactive component on a static page becomes a **root** of its interactive renderer. The server writes its type and serialized parameters into the HTML (protected against tampering for Interactive Server), and the script creates a new instance from these markers. That is why only what can be serialized to JSON crosses the boundary.

## What crosses the boundary

| What | Crosses |
|---|---|
| Numbers, strings, serializable objects | yes |
| `Action`, `Func`, `EventCallback` | no |
| `RenderFragment` | other than `ChildContent` — no |
| `ChildContent` (.NET 11) | yes, but stays static |
| Cascading values | no |

## Gotchas

### Gotcha: a delegate across the boundary

**Code:** [`Ex04_BadBoundary.razor`](code/Examples/Ex04_BadBoundary.razor), [`Ex04_Callback.razor`](code/Examples/Ex04_Callback.razor)

```razor
@page "/bad-boundary"

<Ex04_Callback OnDone="Done" @rendermode="InteractiveServer" />

@code {
    private void Done() { }
}
```

```razor
<button @onclick="() => OnDone?.Invoke()">done</button>

@code {
    [Parameter] public Action? OnDone { get; set; }
}
```

The request `/bad-boundary` ends with a 500 response: a delegate cannot be serialized. The fix is to make a wrapper interactive, then the delegate does not leave the boundary:

**Code:** [`Ex05_Wrapper.razor`](code/Examples/Ex05_Wrapper.razor), [`Ex05_GoodBoundary.razor`](code/Examples/Ex05_GoodBoundary.razor)

```razor
<p id="done">done: @done</p>
<Ex04_Callback OnDone="() => done++" />

@code {
    private int done;
}
```

```razor
@page "/good-boundary"

<Ex05_Wrapper @rendermode="InteractiveServer" />
```

### Gotcha: mixing interactive modes

An `InteractiveWebAssembly` component inside an `InteractiveServer` tree (or vice versa) throws `NotSupportedException`: a descendant's mode cannot differ from the mode of its interactive ancestor.

### Gotcha: `ChildContent` does not come alive

A button passed through `ChildContent` from a static page into an interactive component is shown, but its handler does not work: the markup was rendered once on the server.

### Gotcha: Auto means two environments

The same component runs on the server on the first visit and in the browser on later ones. A dependency on a server service shows up late: register implementations in both projects behind a common interface.

## Reference

| Tool | Purpose |
|---|---|
| `@rendermode` (directive and attribute) | set a mode |
| `InteractiveServer`, `InteractiveWebAssembly`, `InteractiveAuto` | ready values (`@using static …RenderMode`) |
| `new InteractiveServerRenderMode(prerender: false)` | without prerendering |
| `RendererInfo.Name`, `IsInteractive` | where it runs now |
| `AssignedRenderMode` | the assigned mode or `null` |
| `[ExcludeFromInteractiveRouting]` | keep a page static with global interactivity |

## Trade-offs and alternatives

- **Global or per page.** A global mode is simpler for state and transitions; per page is cheaper and better for content.
- **Server or WebAssembly.** Server gives a fast start and keeps secrets on the server but costs memory and latency; WebAssembly is the opposite.

## Interview questions

**1. What is a render mode?**

<details><summary>Answer</summary>

Where and how a component runs: statically, interactively on the server, in the browser or Auto.

</details>

**2. How do you know prerendering is going on?**

<details><summary>Answer</summary>

`RendererInfo.IsInteractive` is `false` and `AssignedRenderMode` is not `null`.

</details>

**3. Why does `OnInitialized` run twice?**

<details><summary>Answer</summary>

Prerendering and interactive rendering create different instances.

</details>

**4. What cannot be passed across a boundary?**

<details><summary>Answer</summary>

Delegates, templates (except a static `ChildContent`), cascading values, non-serializable objects.

</details>

**5. How does Auto work?**

<details><summary>Answer</summary>

Interactive Server first while WebAssembly downloads; on later visits the component runs in the browser.

</details>

**6. Can WebAssembly be nested in Server?**

<details><summary>Answer</summary>

No.

</details>

**7. Where is `HttpContext` available?**

<details><summary>Answer</summary>

During static rendering on the server.

</details>

**8. What does the server return without prerendering?**

<details><summary>Answer</summary>

Only the component marker; the content appears after connecting.

</details>

**9. Why disable buttons during prerendering?**

<details><summary>Answer</summary>

Clicks before interactivity are lost.

</details>

**10. What do you choose for a public site with a few interactive blocks?**

<details><summary>Answer</summary>

Static SSR with islands.

</details>

## Related materials

- Next: [09 · DI and state](../09-dependency-injection-and-state/expert.en.md)
- [Angular: SSR](../../../angular/overview.en.md)

## Sources

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
