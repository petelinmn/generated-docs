---
title: "Blazor: JavaScript interop — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Calls from JavaScript

**Code:** [`Ex03_Keys.razor`](code/Examples/Ex03_Keys.razor), [`wwwroot/keys.js`](code/Examples/wwwroot/keys.js)

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<p id="keys">keys: @count, last: @last</p>

@code {
    private int count;
    private string last = "";
    private IJSObjectReference? module;
    private IJSObjectReference? listener;
    private DotNetObjectReference<Ex03_Keys>? self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Examples/keys.js");
            self = DotNetObjectReference.Create(this);
            listener = await module.InvokeAsync<IJSObjectReference>("listen", self);
        }
    }

    [JSInvokable]
    public void OnKey(string key)
    {
        count++;
        last = key;
        StateHasChanged();
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (listener is not null)
            {
                await listener.InvokeVoidAsync("dispose");
                await listener.DisposeAsync();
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

```javascript
export function listen(dotNet) {
    const handler = (event) => dotNet.invokeMethodAsync('OnKey', event.key);
    document.addEventListener('keydown', handler);
    return { dispose: () => document.removeEventListener('keydown', handler) };
}
```

- `DotNetObjectReference.Create(this)` gives JavaScript a reference to the object; only `[JSInvokable]` methods can be called.
- The call arrives outside a Blazor handler, so `StateHasChanged` is needed.
- The module returns an object with `dispose` so that the subscription can be removed.

## The order of disposal

1. Unsubscribe in JavaScript.
2. Dispose the `IJSObjectReference`.
3. Dispose the `DotNetObjectReference`.

`JSDisconnectedException` is caught: if the circuit is already broken, there is no browser side. In a browser check, after the component was removed and created again one key press is counted once — the old handler is gone.

## Best practices

- Keep your JavaScript in modules, not in global functions.
- Wrap interop in a typed service: components should not know function names.
- One call with data is better than ten small ones: in Interactive Server each goes over the network.
- Do not fill an element managed by a third-party library with Blazor markup.

## Common mistakes

- ❌ Not disposing a `DotNetObjectReference` → ✅ the component is never collected.
- ❌ `addEventListener` without removal → ✅ handlers pile up.
- ❌ Building a call from user input (`eval`) → ✅ fixed functions.

## Related materials

- [Expert](expert.en.md)
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [Call .NET methods from JavaScript](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-dotnet-from-javascript?view=aspnetcore-11.0)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
