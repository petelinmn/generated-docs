---
title: "Blazor: JavaScript interop — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [05 · Lifecycle](../05-lifecycle/basics.en.md) · **Time:** ~1.5 h

## Why it matters

The width of an element, the clipboard or a third-party chart library cannot be obtained from C# directly.

## A call without your own file

**Code:** [`Ex01_Title.razor`](code/Examples/Ex01_Title.razor)

```razor
@inject IJSRuntime JS

<button id="set" @onclick="SetAsync">set title</button>
<p id="title">@title</p>

@code {
    private string title = "";

    private async Task SetAsync()
    {
        await JS.SetValueAsync("document.title", "From .NET");           // .NET 10+
        title = await JS.GetValueAsync<string>("document.title");
    }
}
```

`InvokeAsync<T>` calls a function and returns the result, `InvokeVoidAsync` returns none. `SetValueAsync` and `GetValueAsync` write and read properties.

## A module next to the component

**Code:** [`Ex02_Measure.razor`](code/Examples/Ex02_Measure.razor), [`Ex02_Measure.razor.js`](code/Examples/Ex02_Measure.razor.js)

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<div @ref="box" style="width: 320px">measure me</div>
<p id="width">@width</p>

@code {
    private ElementReference box;
    private IJSObjectReference? module;
    private double width;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Examples/Ex02_Measure.razor.js");
            width = await module.InvokeAsync<double>("getWidth", box);
            StateHasChanged();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is gone, so is everything on the browser side.
        }
    }
}
```

```javascript
export function getWidth(element) {
    return element.getBoundingClientRect().width;
}
```

- The `Ex02_Measure.razor.js` file lies next to the component. From a component library it is served at `./_content/<Assembly>/…`.
- You can call only from `OnAfterRenderAsync` and handlers: earlier there is no element.
- `ElementReference` arrives in the function as a real DOM element.

In a browser this example shows `320`.

## Beginner mistakes

- ❌ Calling JavaScript in `OnInitializedAsync` → ✅ `OnAfterRenderAsync(firstRender)`.
- ❌ Not calling `StateHasChanged` after getting a value in `OnAfterRender` → ✅ call it.
- ❌ A `<script>` inside component markup → ✅ a `.js` module.

## Related materials

- Next: [advanced](advanced.en.md)
- [JavaScript](../../../javascript/overview.en.md)

## Sources

- [Call JavaScript functions from .NET](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-11.0)
- [JavaScript location](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/location-of-javascript?view=aspnetcore-11.0)
