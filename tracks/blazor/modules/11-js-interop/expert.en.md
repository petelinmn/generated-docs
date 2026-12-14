---
title: "Blazor: JavaScript interop — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Arguments and results are serialized to JSON (`System.Text.Json`, camelCase names). `ElementReference`, `DotNetObjectReference` and `IJSObjectReference` are passed as references. In Interactive Server a call goes over the circuit and has a timeout; in WebAssembly it stays in the browser and the synchronous `IJSInProcessRuntime` is also available.

## Errors

**Code:** [`Ex04_Errors.razor`](code/Examples/Ex04_Errors.razor)

```razor
@inject IJSRuntime JS

<button id="fail" @onclick="FailAsync">call a missing function</button>
<p id="error">@error</p>

@code {
    private string error = "";

    private async Task FailAsync()
    {
        try
        {
            await JS.InvokeVoidAsync("noSuchFunction");
        }
        catch (JSException ex)
        {
            error = ex.Message.Split('\n')[0];
        }
    }
}
```

An exception from JavaScript arrives as `JSException`; here the text begins with `The value 'noSuchFunction' is not a function.`

## Reference

| Tool | Purpose |
|---|---|
| `InvokeAsync<T>`, `InvokeVoidAsync` | call a function |
| `InvokeConstructorAsync` (.NET 10+) | create a JS object |
| `GetValueAsync`, `SetValueAsync` (.NET 10+) | read and write properties |
| `IJSObjectReference` | a module or an object |
| `ElementReference`, `FocusAsync` | an element |
| `DotNetObjectReference<T>`, `[JSInvokable]` | calls into .NET |
| `[JSImport]`, `[JSExport]` | fast interop for WebAssembly only |

## Gotchas

### Gotcha: static rendering

An interop call during prerendering throws `InvalidOperationException`: there is no browser yet.

### Gotcha: Blazor and a library change the same DOM

If a library moves nodes, the next Blazor render applies the difference in the wrong place. Give the library an empty container.

### Gotcha: large amounts of data

Circuit messages are limited in size; large data is passed as streams (`IJSStreamReference`, `DotNetStreamReference`).

### Gotcha: the wrong thread

A callback from JavaScript already runs on the dispatcher, while .NET timers and events do not ([module 03](../03-data-binding-and-events/expert.en.md)).

## Trade-offs and alternatives

- **`IJSRuntime` or `[JSImport]`.** The first works in all modes; the second is faster but WebAssembly only.
- **A ready wrapper or your own interop.** Packages save time but add a dependency.

## Interview questions

**1. When may you call JavaScript?**

<details><summary>Answer</summary>

After rendering: `OnAfterRenderAsync` and handlers.

</details>

**2. How do you pass an element?**

<details><summary>Answer</summary>

`ElementReference` through `@ref`.

</details>

**3. How do you call an instance method from JavaScript?**

<details><summary>Answer</summary>

`DotNetObjectReference` and `[JSInvokable]`.

</details>

**4. Why dispose references?**

<details><summary>Answer</summary>

Otherwise objects are held on both sides.

</details>

**5. What is collocated JavaScript?**

<details><summary>Answer</summary>

A `Name.razor.js` file next to the component, loaded as a module.

</details>

**6. What is `JSDisconnectedException`?**

<details><summary>Answer</summary>

A call after the circuit is broken.

</details>

**7. How are objects serialized?**

<details><summary>Answer</summary>

JSON, camelCase.

</details>

**8. Can you call synchronously?**

<details><summary>Answer</summary>

Only in WebAssembly.

</details>

**9. Why must you not change Blazor's DOM?**

<details><summary>Answer</summary>

The renderer relies on the structure it knows.

</details>

**10. What is expensive in Interactive Server?**

<details><summary>Answer</summary>

Frequent small calls.

</details>

## Related materials

- Next: [12 · Authentication and authorization](../12-authentication/expert.en.md)
- [JavaScript](../../../javascript/overview.en.md)

## Sources

- [JavaScript interoperability](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/?view=aspnetcore-11.0)
- [JSImport/JSExport](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/import-export-interop?view=aspnetcore-11.0)
