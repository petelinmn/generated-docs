---
title: "Threading and async: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md) · **Time:** ~1 h

## What this module is about

**OrderDesk** computes totals over thousands of orders and loads them from a server. While a handler runs, the window does not repaint and is marked "Not responding". The [first module](../01-first-app/basics.en.md) told why: one thread handles all events. After this module you can do long work without freezing the window and show the result safely.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## Two threads

The **UI thread** runs the message loop and is the only one allowed to change controls. A **pool thread** is a worker from .NET's shared set; `Task.Run` hands it a computation. `await` releases the UI thread while waiting and then resumes the method on it.

```mermaid
sequenceDiagram
    participant UI as UI thread
    participant P as pool thread
    UI->>P: await Task.Run(work)
    Note over UI: handles clicks and painting
    P-->>UI: result
    UI->>UI: update controls
```

Like a waiter: hands the order to the kitchen and serves other tables instead of standing at the stove.

## Example

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var status = new Label { AutoSize = true, Location = new Point(12, 12) };
        Controls.Add(status);
        var ui = Environment.CurrentManagedThreadId;
        string Where() => Environment.CurrentManagedThreadId == ui ? "UI thread" : "pool thread";

        Shown += async (_, _) =>
        {
            var ticks = 0;
            using var timer = new System.Windows.Forms.Timer { Interval = 50 };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Console.WriteLine($"before: {Where()}");
            var total = await Task.Run(() =>
            {
                Console.WriteLine($"work: {Where()}");
                Thread.Sleep(500);
                return 42;
            });
            status.Text = $"Total: {total}";
            Console.WriteLine($"after: {Where()}, {status.Text}");
            Console.WriteLine($"timer ticked during work: {ticks > 3}");

            await Task.Run(async () =>
            {
                await status.InvokeAsync(() =>
                {
                    status.Text = "from a background task";
                    Console.WriteLine($"InvokeAsync: {Where()}, InvokeRequired={status.InvokeRequired}");
                });
                Console.WriteLine($"InvokeRequired in the task: {status.InvokeRequired}");
            });
        };
    }
}
```

```text
before: UI thread
work: pool thread
after: UI thread, Total: 42
timer ticked during work: True
InvokeAsync: UI thread, InvokeRequired=False
InvokeRequired in the task: True
```

- Code before and after `await` runs on the UI thread, the body of `Task.Run` on the pool.
- The timer kept ticking during the work: the message loop was free.
- A background task must not change a control directly. `InvokeAsync` (since .NET 9) queues a delegate to the UI thread and can be awaited.
- `InvokeRequired` tells whether you must switch to the UI thread from the current one.

## What to choose

| Work | How |
|---|---|
| a network request, file read, database | `await` the async method, no `Task.Run` |
| a heavy computation | `await Task.Run(...)` |
| a message from a background thread | `InvokeAsync` or `IProgress<T>` |
| a periodic action on a form | `System.Windows.Forms.Timer` |

## When to use

| Way | Fits | Does not fit |
|---|---|---|
| `async`/`await` | new code | — |
| `BackgroundWorker` | maintaining old code | new code |
| `new Thread` | a long-lived thread with its own settings | an ordinary background operation |

## Try it yourself

<details><summary>Replace <code>await Task.Run(...)</code> with a direct call with <code>Thread.Sleep(500)</code>. What does the timer line print?</summary>

<code>False</code>: the thread is busy and ticks are not processed.

</details>

<details><summary>Assign <code>status.Text</code> right inside <code>Task.Run</code>. What happens under the debugger?</summary>

An <code>InvalidOperationException</code> about a cross-thread operation. Without a debugger the check is off by default and the bug shows up unpredictably.

</details>

## Beginner mistakes

- ❌ `Application.DoEvents()` in a loop → ✅ `await`.
- ❌ `.Result` or `.Wait()` in a handler → ✅ `await`.
- ❌ A second click starts a second load → ✅ disable the button while working.

## Summary

- Only the UI thread changes controls.
- `await` does not block it and returns to it.
- `Task.Run` is for computation.
- From the background use `InvokeAsync`.

**Next:** a block of buttons and a number repeats on several forms. How to make it your own control — [11 · Custom controls](../11-custom-controls/basics.en.md).

## Related materials

- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [WPF: threading and Dispatcher](../../../wpf/modules/13-threading-and-async/basics.en.md)

## Sources

- [Thread-safe calls to controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-make-thread-safe-calls)
- [Control.InvokeAsync](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.invokeasync)
