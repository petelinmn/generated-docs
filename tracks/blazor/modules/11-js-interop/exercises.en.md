---
title: "Exercises: JavaScript interop"
lang: en
track: blazor
kind: module
doc: exercises
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: JavaScript interop

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 Typed storage

**Task:** a service over `localStorage` for any type.

**Expected result:** the array `[1,2]` is saved and read back.

<details><summary>Hint</summary>

`JsonSerializer` and two calls.

</details>

<details><summary>Solution</summary>

```csharp
using System.Text.Json;
using Microsoft.JSInterop;

namespace Solutions;

public sealed class BrowserStorage(IJSRuntime js)
{
    public ValueTask SetAsync<T>(string key, T value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value));

    public async ValueTask<T?> GetAsync<T>(string key)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
```

File: [`BrowserStorage.cs`](code/Solutions/BrowserStorage.cs).

</details>

## 2. 🟢 A copy button

**Task:** copy a text and report the result.

**Expected result:** the label `Copied` or `Failed`.

<details><summary>Hint</summary>

`navigator.clipboard.writeText` and `JSException`.

</details>

<details><summary>Solution</summary>

```razor
@inject IJSRuntime JS

<button @onclick="CopyAsync">@label</button>

@code {
    [Parameter, EditorRequired] public string Text { get; set; } = "";

    private string label = "Copy";

    private async Task CopyAsync()
    {
        try
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", Text);
            label = "Copied";
        }
        catch (JSException)
        {
            label = "Failed";       // no permission or an insecure context
        }
    }
}
```

File: [`S02_CopyButton.razor`](code/Solutions/S02_CopyButton.razor).

</details>

## 3. 🔴 An element became visible

**Task:** raise an event when a block appears on the screen, and release everything.

**Expected result:** the event happens after scrolling, once.

<details><summary>Hint</summary>

`IntersectionObserver` and `DotNetObjectReference`.

</details>

<details><summary>Solution</summary>

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<div @ref="element">@ChildContent</div>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback OnVisible { get; set; }

    private ElementReference element;
    private IJSObjectReference? module;
    private IJSObjectReference? observer;
    private DotNetObjectReference<S03_Visible>? self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Solutions/visible.js");
            self = DotNetObjectReference.Create(this);
            observer = await module.InvokeAsync<IJSObjectReference>("observe", element, self);
        }
    }

    [JSInvokable]
    public Task Visible() => OnVisible.InvokeAsync();

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (observer is not null)
            {
                await observer.InvokeVoidAsync("disconnect");
                await observer.DisposeAsync();
            }

            if (module is not null)
            {
                await module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            self?.Dispose();
        }
    }
}
```

File: [`S03_Visible.razor`](code/Solutions/S03_Visible.razor).

</details>
