---
title: "03 · A search box with focus"
lang: en
track: blazor
kind: code-review
doc: task
slug: 03-focus-search
part: 3
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · A search box with focus 🔴

🌐 [Русский](03-focus-search.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The search box is focused by the script `./focus.js`, which exports a function `focus(element)`. The application uses the interactive server mode with prerendering. Requirements:

- After the first render the box gets focus through `focus(element)`.
- Before the element is on the page, and during prerendering, no JavaScript is called.
- The script module is released when the component is removed.
- The parent receives the text through `OnSearch` **on every typed character**.

## Code

`FocusSearch.razor`:

```razor
@inject IJSRuntime Js

<input @ref="_input" @bind="_text" @bind:after="NotifyAsync" />

@code {
    private ElementReference _input;
    private string _text = "";

    [Parameter]
    public EventCallback<string> OnSearch { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var module = await Js.InvokeAsync<IJSObjectReference>("import", "./focus.js");
        await module.InvokeVoidAsync("focus", _input);
    }

    private Task NotifyAsync() => OnSearch.InvokeAsync(_text);
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 1 blocker and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 3 · important · `@bind` listens to `onchange`, not `oninput`**

By default the value is updated when the box loses focus or Enter is pressed, so the parent does not get the text on every typed character. `@bind:event="oninput"` is needed.

**PR comment:** "`@bind:event="oninput"` is needed"

</details>

<details><summary>Problem 2</summary>

**Line 12 · blocker · JavaScript is called before rendering**

`OnInitializedAsync` runs before the first render, and during prerendering on the server an `IJSRuntime` call throws: there is no browser yet. Besides, `_input` is empty at that point, there is no element on the page and nothing to focus. JavaScript is called from `OnAfterRenderAsync(bool firstRender)`, when the `ElementReference` is filled.

**PR comment:** "Blocker: JS in `OnInitializedAsync`"

</details>

<details><summary>Problem 3</summary>

**Line 14 · important · the module is not released**

Every `IJSObjectReference` holds an object in the browser and a reference in the circuit on the server. It must be released: the component implements `IAsyncDisposable` and calls the module's `DisposeAsync` (keeping in mind that there is no module before the first render).

**PR comment:** "Release the module in `DisposeAsync`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 18.** The method returns the `Task` of `EventCallback.InvokeAsync` and `@bind:after` awaits it. This is the right way: a failure in the parent's handler is not lost. `async void` is not needed here.

</details>

<details><summary>Comments that do not count</summary>

If the focus is needed on every appearance of the box, not only the first, use the `autofocus` attribute or call again after a state change. In server interactivity `@bind:event="oninput"` makes many round trips: consider debouncing.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/FocusSearch.razor](code/Fixed/FocusSearch.razor), [code/Tests/FocusSearchTests.cs](code/Tests/FocusSearchTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~FocusSearchTests"
```

</details>

<details><summary>Related materials</summary>

- [Blazor: JavaScript interop](../modules/11-js-interop/overview.en.md)
- [Blazor: component lifecycle](../modules/05-lifecycle/overview.en.md)
- [Blazor: render modes](../modules/08-render-modes/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Call JavaScript functions from .NET methods](https://learn.microsoft.com/en-us/aspnet/core/blazor/js-interop/call-javascript-from-dotnet)
- [JavaScript interop: prerendering](https://learn.microsoft.com/en-us/aspnet/core/blazor/js-interop/#javascript-interop-in-prerendered-components)
- [ASP.NET Core Blazor data binding](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/data-binding)

</details>
