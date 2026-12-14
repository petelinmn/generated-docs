---
title: "Blazor: lifecycle — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: lifecycle — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Everything starts with `SetParametersAsync(ParameterView)`. The base implementation assigns the properties and runs the other methods. By overriding it you can look at parameters **before** assignment (as in `Ex01_Lifecycle`) or not assign them at all.

## Reference

| Method | When | Asynchronous pair |
|---|---|---|
| `SetParametersAsync` | every time parameters are passed | itself asynchronous |
| `OnInitialized` | once per instance | `OnInitializedAsync` |
| `OnParametersSet` | after every pass | `OnParametersSetAsync` |
| `ShouldRender` | before a re-render (not the first) | — |
| `OnAfterRender(firstRender)` | after rendering, interactive only | `OnAfterRenderAsync` |
| `StateHasChanged` | a request to render | — |
| `Dispose` / `DisposeAsync` | the component is removed | — |

## Static rendering

During server rendering to HTML the same component gives:

```text
SetParametersAsync | OnInitialized | OnInitializedAsync start | OnInitializedAsync end | OnParametersSet Value=0 | ShouldRender
```

`OnAfterRender` is not called: there is no DOM. The renderer waits for asynchronous methods, so the resulting HTML contains data, not "Loading" (except streaming rendering, module 10). When an interactive component is prerendered, initialization runs **twice** — on the server and in the interactive instance.

## `ShouldRender`

**Code:** [`Ex06_ShouldRender.razor`](code/Examples/Ex06_ShouldRender.razor)

```razor
<p>@Value (@renders)</p>

@code {
    [Parameter] public int Value { get; set; }

    private int? shown;
    private int renders;

    protected override bool ShouldRender() => shown != Value;

    protected override void OnAfterRender(bool firstRender) => shown = Value;

    protected override void OnParametersSet()
    {
        if (shown != Value)
        {
            renders++;
        }
    }
}
```

Returning `false` skips building the tree. It does not affect the first render. Use it only after measuring: a wrong condition gives a "frozen" UI.

## Gotchas

### Gotcha: `StateHasChanged` after `Dispose`

A background task may finish when the component is gone. Cancel it with a token and check the token before writing state.

### Gotcha: an exception in a lifecycle method

In Interactive Server an unhandled exception tears the circuit down: the user sees the error bar. Catch expected errors (as in `S01_Loader`) or wrap part of the UI in an `ErrorBoundary` (module 13).

### Gotcha: `firstRender` and conditional markup

An element inside `@if (data is not null)` may not exist yet at `firstRender`. Check the reference or use a separate flag.

## Trade-offs and alternatives

- **`OnInitializedAsync` or `OnParametersSetAsync`.** The first is for data that does not depend on parameters.
- **`Dispose` or `DisposeAsync`.** The second is needed when cleanup is itself asynchronous, such as disposing a JS module.
- **`SetParametersAsync`.** Gives full control and a performance gain, but it is easy to break expectations.

## Interview questions

**1. Name the methods in the order of calls.**

<details><summary>Answer</summary>

`SetParametersAsync`, `OnInitialized[Async]`, `OnParametersSet[Async]`, rendering, `OnAfterRender[Async]`, finally `Dispose`.

</details>

**2. How does `OnInitialized` differ from `OnParametersSet`?**

<details><summary>Answer</summary>

The first is called once, the second after every pass of parameters.

</details>

**3. Why does a component render before `OnInitializedAsync` finishes?**

<details><summary>Answer</summary>

At an incomplete task Blazor draws the intermediate state so that the UI does not wait.

</details>

**4. Why is JS interop impossible in `OnInitialized`?**

<details><summary>Answer</summary>

There is no DOM yet, and during prerendering no connection to a browser either: an exception is thrown.

</details>

**5. Why does initialization run twice?**

<details><summary>Answer</summary>

Prerendering and interactive rendering use different component instances.

</details>

**6. When is `Dispose` called?**

<details><summary>Answer</summary>

When the component is removed from the tree or the circuit is closed.

</details>

**7. What does `ShouldRender` do?**

<details><summary>Answer</summary>

It can cancel a re-render; it does not cancel the first one.

</details>

**8. Is `OnAfterRender` called on the server during static rendering?**

<details><summary>Answer</summary>

No.

</details>

**9. How do you stop an old response from overwriting a new one?**

<details><summary>Answer</summary>

Cancel the previous request and check the token before assigning.

</details>

**10. When is `StateHasChanged` needed?**

<details><summary>Answer</summary>

When state changes outside an event handler and lifecycle methods, between `await`s, or in `OnAfterRender`.

</details>

## Related materials

- Next: [06 · Routing](../06-routing-and-navigation/expert.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
