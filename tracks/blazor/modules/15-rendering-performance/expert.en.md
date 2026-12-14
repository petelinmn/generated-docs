---
title: "Blazor: performance — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: performance — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Razor compiles to a `BuildRenderTree` method that writes frames (open element, attribute, text, component) into a `RenderTreeBuilder`. The sequence numbers in these frames are fixed at compile time and let Blazor find in linear time what was inserted and what was removed. The result of the comparison is a batch of changes (`RenderBatch`) applied to the DOM: locally in WebAssembly, or over SignalR in Interactive Server.

## A handler without a re-render

After any handler `ComponentBase` calls `StateHasChanged`. If the handler changes nothing on screen, this can be turned off by implementing `IHandleEvent`:

**Code:** [`Ex04_Silent.razor`](code/Examples/Ex04_Silent.razor)

```razor
@implements IHandleEvent

<button id="track" @onclick="Track">track</button>
<p>renders: @(++renders)</p>

@code {
    [Parameter] public EventCallback<int> Tracked { get; set; }

    private int renders;
    private int count;

    private Task Track() => Tracked.InvokeAsync(++count);

    // Replaces the default "handle, then StateHasChanged" behaviour.
    Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg) =>
        callback.InvokeAsync(arg);
}
```

After two clicks the component has rendered once, and the parent has received the value 2. The price: this component will not redraw after any of its events without an explicit `StateHasChanged`.

## Frequent events

`@onmousemove`, `@onscroll` and `@oninput` in Interactive Server mean a message to the server on every firing. The remedies: limit the rate in JavaScript, wait for a pause (debounce) on the server, or move the interaction into the browser.

A long loop with `StateHasChanged` is worth rendering only on a visible change: see [exercise 3](exercises.en.md).

## Reference table

| Tool | Purpose |
|---|---|
| `ShouldRender` | skip a render |
| `@key` | stable matching of elements |
| `Virtualize`: `Items`, `ItemsProvider`, `ItemSize`, `OverscanCount`, `MaxItemCount`, `SpacerElement`, `Placeholder`, `EmptyContent`, `AnchorMode` | virtualization |
| `IHandleEvent` | your own reaction to an event |
| `CascadingValue IsFixed` | no subscription to changes |
| `[StreamRendering]` | show the page before the data arrives |
| `@bind:event`, `@bind:after` | control of the update moment |

`Virtualize` defaults in .NET 11: `ItemSize` 50, `OverscanCount` 15, `MaxItemCount` 100, `SpacerElement` `div`, `AnchorMode` `Start` (the other values are `None` and `End`).

## Gotchas

### Gotcha: lambdas and objects "update" the child

A delegate or object parameter makes the child receive parameters on every render of the parent, even when nothing changed.

### Gotcha: `ShouldRender` has no effect the first time

The first render always happens.

### Gotcha: `Virtualize` in a table

Inside `<tbody>` the default spacers are `div`, which makes invalid markup. Set `SpacerElement="tr"`.

### Gotcha: prerendering and loading twice

A prerendered page runs initialization twice; a heavy query is worth keeping with `[PersistentState]` ([DI and state](../09-dependency-injection-and-state/expert.en.md)).

## Trade-offs and alternatives

- **Components or `RenderFragment`.** A component isolates rendering, a fragment is cheaper but updates with its owner.
- **Virtualization or paging.** Virtualization is convenient for scrolling, but the browser's page search sees only what is rendered.
- **QuickGrid or your own table.** The ready-made table already does virtualization and paging.

## Interview questions

**1. What causes a component to render?**

<details><summary>Answer</summary>

First appearance, new parameters from the parent, its own event handler, `StateHasChanged`, a change of a cascading value.

</details>

**2. Why is a child with an object parameter always updated?**

<details><summary>Answer</summary>

Blazor cannot know whether the object changed inside.

</details>

**3. What is `@key` for?**

<details><summary>Answer</summary>

So that instances and DOM follow the data on insertions and reorders.

</details>

**4. What is wrong with an index as a key?**

<details><summary>Answer</summary>

It changes with the position and does not describe the item.

</details>

**5. When is `ShouldRender` not called?**

<details><summary>Answer</summary>

Before the first render.

</details>

**6. What does `Virtualize` do?**

<details><summary>Answer</summary>

It draws only the visible rows and a reserve, replacing the rest with spacers.

</details>

**7. How do you remove the re-render after an event?**

<details><summary>Answer</summary>

Implement `IHandleEvent` or move the handler into a child component.

</details>

**8. Why is `@onmousemove` expensive in Interactive Server?**

<details><summary>Answer</summary>

Every firing is a network message and possibly a render.

</details>

**9. What is a `RenderBatch`?**

<details><summary>Answer</summary>

A set of tree changes applied to the DOM.

</details>

**10. Where does optimization start?**

<details><summary>Answer</summary>

With measuring: what renders and how many times.

</details>

## Related materials

- Next: [16 · WebAssembly in depth](../16-webassembly-in-depth/expert.en.md)
- [C#: performance](../../../csharp/modules/19-performance/expert.en.md)

## Sources

- [Performance: rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
