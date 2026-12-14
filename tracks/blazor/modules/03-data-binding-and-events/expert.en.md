---
title: "Blazor: data binding and events — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: data binding and events — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## Under the hood

`@bind="name"` is a `value` attribute with the formatted value and an `onchange` handler that parses the string and writes the field. Handlers do not live in the browser: the event is passed to .NET (over the SignalR connection in Interactive Server), runs on the component's dispatcher, and the difference between render trees goes back to the browser.

```mermaid
sequenceDiagram
    participant B as Browser
    participant C as Component
    B->>C: event
    C->>C: handler starts
    C-->>B: render (first incomplete await)
    C->>C: handler completes
    C-->>B: render
```

`EventCallback` differs from a delegate in remembering the **receiver** — the component that declared the handler — and notifying it after the call that its state may have changed.

## Reference

### Binding

| Syntax | Purpose |
|---|---|
| `@bind="x"` | the value and the `onchange` event |
| `@bind:event="oninput"` | another event |
| `@bind:after="M"` | run after writing |
| `@bind:get="x"`, `@bind:set="M"` | separate read and write |
| `@bind:culture="c"` | the conversion culture |
| `@bind:format="f"` | the date format |
| `@bind-Value="x"` | `Value` and `ValueChanged` of a component |

### Events

| Syntax | Argument type |
|---|---|
| `@onclick`, `@ondblclick`, `@onmousemove` | `MouseEventArgs` |
| `@onkeydown`, `@onkeyup` | `KeyboardEventArgs` |
| `@onchange`, `@oninput` | `ChangeEventArgs` (`Value`) |
| `@onfocus`, `@onblur` | `FocusEventArgs` |
| `@ondrag`, `@ondrop` | `DragEventArgs` |
| `@on…:preventDefault`, `@on…:stopPropagation` | may take a condition: `="flag"` |

## Gotchas

### Gotcha: `Action` does not re-render the parent

**Code:** [`Ex04_Notify.razor`](code/Examples/Ex04_Notify.razor)

```razor
<button id="action" @onclick="() => OnAction?.Invoke()">Action</button>
<button id="callback" @onclick="() => OnCallback.InvokeAsync()">EventCallback</button>
```

The parent increments the counters `actions` and `callbacks`. After the first button is clicked it shows:

```text
actions=0 callbacks=0
```

The value changed, but only the child re-rendered. After the second one:

```text
actions=1 callbacks=1
```

### Gotcha: nobody waits for `async void`

```csharp
private async void Bad() { s = "b"; await Gate.Task; s = "c"; }
```

After `Gate` completes the screen still shows `b`: the framework got no `Task` and does not know when to re-render. An exception from such a method also bypasses the ordinary error handling of the component. Return `Task`.

### Gotcha: `StateHasChanged` from another thread

```text
InvalidOperationException: The current thread is not associated with the Dispatcher. Use InvokeAsync() to switch execution to the Dispatcher when triggering rendering or component state.
```

**Code:** [`Ex08_Inbox.razor`](code/Examples/Ex08_Inbox.razor), [`Notifier.cs`](code/Examples/Notifier.cs)

```csharp
private void OnMessage(string text) => _ = InvokeAsync(() =>
{
    last = text;
    StateHasChanged();
});

public void Dispose() => Notifier.Message -= OnMessage;
```

Unsubscribing in `Dispose` is mandatory: otherwise a long-lived service keeps the component in memory.

### Gotcha: unsuitable input is silently dropped

`@bind` on an `int` keeps the previous value when `abc` is typed and reports no error. Messages to the user need forms and validation.

## Trade-offs and alternatives

- **`@bind:after` or `@bind:set`.** `after` is simpler when the value is not changed; `set` when it must be transformed or passed to the parent.
- **`EventCallback` or `Action`.** For component parameters use `EventCallback`; `Action` suits code that needs no re-render.
- **Binding or JavaScript.** Very frequent events (dragging, scrolling) are cheaper to handle in JS in Interactive Server, telling .NET only the result.

## Interview questions

**1. How does `@bind` differ from `value="@x"`?**

<details><summary>Answer</summary>

`value` only outputs the value; `@bind` also writes the input back with a type conversion.

</details>

**2. When does `@bind` fire by default?**

<details><summary>Answer</summary>

On `change`: when focus is lost or Enter is pressed.

</details>

**3. How do you make your component work with `@bind-Value`?**

<details><summary>Answer</summary>

A `Value` parameter and an `EventCallback<T> ValueChanged` parameter.

</details>

**4. Why `EventCallback` when there are delegates?**

<details><summary>Answer</summary>

It notifies the receiver that its state may have changed (a re-render) and accepts synchronous and asynchronous handlers alike.

</details>

**5. When does Blazor re-render after an async handler?**

<details><summary>Answer</summary>

At the first incomplete `await` and after the task completes. Intermediate renders need `StateHasChanged`.

</details>

**6. Why is `async void` dangerous?**

<details><summary>Answer</summary>

It cannot be awaited: there is no final render, and exceptions bypass the component's error handling.

</details>

**7. What does `InvokeAsync` do?**

<details><summary>Answer</summary>

It runs a delegate on the renderer's dispatcher. It is needed when an update comes from a timer, a service or another thread.

</details>

**8. Do two handlers run at the same time?**

<details><summary>Answer</summary>

Not in parallel: the dispatcher is single-threaded. But at an `await` a second handler may start before the first one finishes.

</details>

**9. How do you cancel submitting or following a link?**

<details><summary>Answer</summary>

`@onclick:preventDefault` (or for another event), with a condition if needed.

</details>

**10. Why can `oninput` be a problem?**

<details><summary>Answer</summary>

In Interactive Server every keystroke is a network message and a render; with latency typing feels slow.

</details>

## Cheat sheet

| Task | Code |
|---|---|
| Input field | `<input @bind="x" />` |
| On every input | `@bind:event="oninput"` |
| Code after input | `@bind:after="M"` |
| Transform | `@bind:get="x" @bind:set="M"` |
| Child ↔ parent | `@bind-Value` |
| From another thread | `InvokeAsync(StateHasChanged)` |

## Related materials

- Track overview: [Blazor](../../overview.en.md)
- [C#: concurrency](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
