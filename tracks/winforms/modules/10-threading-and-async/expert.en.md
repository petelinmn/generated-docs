---
title: "Threading and async: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How await comes back to the UI thread

WinForms installs a `WindowsFormsSynchronizationContext` on the UI thread. `await` captures it and sends the continuation back with `Post`, which internally uses the same window message mechanism as `BeginInvoke`.

```mermaid
flowchart LR
    T["task completes"] --> P["SynchronizationContext.Post"] --> Q["message queue"] --> L["message loop"] --> C["continuation"]
```

## Reference

| Way | Waits | Note |
|---|---|---|
| `Invoke` | yes, blocking the caller | dangerous if the UI thread waits for this thread |
| `BeginInvoke` | no | exceptions go to `ThreadException` |
| `InvokeAsync(Action)` | with `await` | .NET 9 |
| `InvokeAsync(Func<CancellationToken, ValueTask>)` | with `await` | for an async delegate |
| `SynchronizationContext.Post` | no | independent of a particular control |

## Pitfalls

1. Without a debugger a cross-thread access may not throw.
2. `InvokeAsync` with a delegate returning a `Task`, without the token overload, does not await it — analyzer `WFO2001`.
3. Before the handle exists `InvokeRequired` is `False` even from another thread.
4. `Invoke` from the background plus `Wait` on the UI thread is a deadlock.
5. Touching a disposed form after `await` gives `ObjectDisposedException`.
6. An `async void` handler gives the caller no way to learn of completion.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `IProgress<T>` | the work does not know the UI | one direction only |
| `InvokeAsync` | any action, awaitable | the work depends on a control |
| `DoEvents` | no restructuring | reentrancy into handlers; avoid |

## Code review checklist

- No `.Result`, `.Wait()`, `DoEvents`.
- `async void` only in handlers, with `try`.
- The button is guarded against a second start.
- Work is cancelled on close.
- Background code does not touch controls directly.

## Interview questions

**1. Why can't another thread change controls?**

<details><summary>Answer</summary>

A window belongs to the thread that created it; controls are not thread-safe.

</details>

**2. Where does the code after `await` in a handler run?**

<details><summary>Answer</summary>

On the UI thread.

</details>

**3. `Invoke` versus `BeginInvoke`?**

<details><summary>Answer</summary>

The first waits, the second only queues.

</details>

**4. Why does `.Result` hang the application?**

<details><summary>Answer</summary>

The continuation needs the thread that is busy waiting.

</details>

**5. What does `ConfigureAwait(false)` do?**

<details><summary>Answer</summary>

Does not return the continuation to the captured context.

</details>

**6. Trick: does `HttpClient.GetAsync` need `Task.Run`?**

<details><summary>Answer</summary>

No, the operation is already asynchronous.

</details>

**7. How do you cancel background work?**

<details><summary>Answer</summary>

`CancellationTokenSource.Cancel` + `ThrowIfCancellationRequested`.

</details>

**8. Why is `Progress<T>` safe for the UI?**

<details><summary>Answer</summary>

It captures the context in its constructor.

</details>

**9. Trick: `InvokeRequired` returned `False` on a background thread. Possible?**

<details><summary>Answer</summary>

Yes, if the handle is not created yet.

</details>

**10. What is wrong with `DoEvents`?**

<details><summary>Answer</summary>

Handlers re-enter in the middle of another handler.

</details>

## Cheat sheet

```text
x = await Task.Run(Compute);
await control.InvokeAsync(() => ...);
var p = new Progress<int>(v => bar.Value = v);   // create on the UI thread
```

## Related materials

- [01 · First app](../01-first-app/expert.en.md)

## Sources

- [WindowsFormsSynchronizationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.windowsformssynchronizationcontext)
- [WFO2001](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo2001)
