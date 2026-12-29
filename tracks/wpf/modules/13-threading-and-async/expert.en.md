---
title: "Threading and async: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The dispatcher loop

`Application.Run` runs the Windows message loop through the dispatcher. A `Dispatcher` belongs to a thread; every `DispatcherObject` remembers its own and checks access (`VerifyAccess`). `DispatcherSynchronizationContext` is what `await` captures: the continuation is queued to the dispatcher.

```mermaid
sequenceDiagram
    participant UI as UI thread
    participant IO as I/O
    UI->>IO: start operation
    UI-->>UI: handler returns, queue continues
    IO-->>UI: completion posts continuation
    UI->>UI: continuation runs
```

A second window can run on its own STA thread with its own dispatcher, but its elements cannot be shared with the first; frozen [`Freezable`](../07-dependency-properties/advanced.en.md) objects can.

## Reference

| API | Purpose |
|---|---|
| `Dispatcher.CheckAccess` / `VerifyAccess` | am I on the owner thread |
| `InvokeAsync(action, priority)` | queue and await |
| `Invoke` | queue and block the caller |
| `BeginInvoke` | queue, older style |
| `Dispatcher.Yield(priority)` | let higher priority work run |
| `DispatcherUnhandledException` | unhandled UI exceptions |

Priorities from high to low: `Send`, `Normal`, `DataBind`, `Render`, `Loaded`, `Input`, `Background`, `ContextIdle`, `ApplicationIdle`, `SystemIdle`.

Bindings marshal `INotifyPropertyChanged` notifications from the background by themselves, collection changes they do not.

## Pitfalls

1. `.Result` on the UI thread deadlocks the application.
2. `async void` cannot be awaited or caught from outside.
3. A `Progress<T>` created in the background calls its handler in the background.
4. `Progress<T>.Report` is asynchronous: the handler runs later.
5. Code inside `Task.Run` must not touch elements.
6. `Send` priority overtakes input and can freeze the UI if used often.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `await` | simple, returns to UI | needs async all the way |
| `Task.Run` | unloads the UI | switching, data copies |
| `Dispatcher.Invoke` | gets a result now | deadlock risk |

## Code review checklist

- No `.Result` or `.Wait()` in UI code.
- `async void` only in handlers, with `try/catch`.
- Long operations can be canceled.
- A second start is forbidden or cancels the first.
- Elements are not touched from the background.
- Timers and subscriptions are stopped.

## Interview questions

**1. Why is the UI single-threaded?**

<details><summary>Answer</summary>

Elements are not thread-safe; access goes through the dispatcher queue.

</details>

**2. What does `await` do on the UI thread?**

<details><summary>Answer</summary>

Releases the thread and queues the continuation to the dispatcher.

</details>

**3. `Invoke` vs `InvokeAsync`?**

<details><summary>Answer</summary>

The former blocks the caller.

</details>

**4. Trick: why does `.Result` hang the app?**

<details><summary>Answer</summary>

The continuation needs the blocked thread.

</details>

**5. When is `Task.Run` needed?**

<details><summary>Answer</summary>

For CPU-bound work.

</details>

**6. How do you report progress?**

<details><summary>Answer</summary>

An `IProgress<T>` created on the UI thread.

</details>

**7. What is dispatcher priority?**

<details><summary>Answer</summary>

The order in which queued work runs.

</details>

**8. How does `DispatcherTimer` differ from `System.Timers.Timer`?**

<details><summary>Answer</summary>

It ticks on the UI thread through the queue.

</details>

**9. Where do you catch unhandled UI exceptions?**

<details><summary>Answer</summary>

`Application.DispatcherUnhandledException`.

</details>

**10. Trick: may a view model property be changed from the background?**

<details><summary>Answer</summary>

A scalar one, yes: binding marshals the notification; a collection, no.

</details>

## Cheat sheet

```text
await io; await Task.Run(cpu); Dispatcher.InvokeAsync(ui)
never .Result on UI; CancellationTokenSource; IProgress<T>
```

## Related materials

- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Dispatcher](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcher)
- [DispatcherSynchronizationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatchersynchronizationcontext)
