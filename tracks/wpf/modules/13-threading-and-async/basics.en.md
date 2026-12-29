---
title: "Threading and async: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md) · **Time:** ~1 h

## What this module is about

**OrderDesk** takes seconds to load orders. Doing this directly in a handler freezes the window: it cannot be dragged or repainted. The work has to be awaited without blocking, with progress shown and cancellation allowed.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## One UI thread

A window has a **UI thread** and a **dispatcher** (`Dispatcher`) — the work queue of that thread: clicks, repainting and your handlers run one at a time. Like a single cashier: while they count the takings, the queue waits. Elements may be touched only from their own thread.

```mermaid
flowchart LR
    Q["Dispatcher queue:<br>input, render, handlers"] --> U["UI thread"]
    W["thread pool"] -->|InvokeAsync| Q
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <TextBlock x:Name="Status" Text="idle" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            Log("start");
            await Task.Delay(50);
            Log("after await");
            await Task.Delay(50).ConfigureAwait(false);
            Log("after ConfigureAwait(false)");
            try
            {
                Status.Text = "done";
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"  {e.GetType().Name}");
            }
            await Dispatcher.InvokeAsync(() => Status.Text = "done");
            await Dispatcher.InvokeAsync(() => Log($"Status={Status.Text}"));
        };
    }

    private void Log(string step) =>
        Console.WriteLine($"{step}: UI thread = {Dispatcher.CheckAccess()}");
}
```

```text
start: UI thread = True
after await: UI thread = True
after ConfigureAwait(false): UI thread = False
  InvalidOperationException
Status=done: UI thread = True
```

- After a plain `await` execution returned to the UI thread.
- `ConfigureAwait(false)` asks not to return: the next line runs in the pool, and touching the `TextBlock` throws `InvalidOperationException`.
- `Dispatcher.InvokeAsync` puts an action into the UI thread queue.

## Progress and cancellation

`Progress<T>` remembers the thread it was created on and calls the handler there. A `CancellationTokenSource` cancels the wait.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <ProgressBar x:Name="Bar" Height="12" Maximum="100" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var progress = new Progress<int>(p => Bar.Value = p);
            Console.WriteLine($"loaded {await LoadAsync(progress, CancellationToken.None)} orders, bar={Bar.Value}");

            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(120));
            try
            {
                await LoadAsync(progress, cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"canceled, bar below 100: {Bar.Value < 100}");
            }
        };
    }

    private static async Task<int> LoadAsync(IProgress<int> progress, CancellationToken token)
    {
        for (var i = 1; i <= 5; i++)
        {
            await Task.Delay(50, token);
            progress.Report(i * 20);
        }
        await Task.Yield();
        return 5;
    }
}
```

```text
loaded 5 orders, bar=100
canceled, bar below 100: True
```

Cancellation is an `OperationCanceledException`, not a failure: catch it separately and do not show it as an error. Move heavy **computation** off the UI thread with `await Task.Run(…)`; I/O with an async API needs no `Task.Run`.

## When to use

| Work | Tool |
|---|---|
| network, database, file request | `await` an async method |
| a long computation | `await Task.Run` |
| update the UI from another thread | `Dispatcher.InvokeAsync` |
| repeat on the UI thread | `DispatcherTimer` |

## Try it yourself

<details><summary>Replace <code>Task.Delay(50, token)</code> with <code>Thread.Sleep(50)</code>. What does the user see?</summary>

The window freezes during loading, the progress bar is not repainted, a cancel button would not work.

</details>

<details><summary>Why <code>try/catch</code> inside an <code>async void</code> handler?</summary>

An exception from `async void` goes to `DispatcherUnhandledException` and crashes the application if unhandled.

</details>

## Beginner mistakes

- ❌ `.Result` or `.Wait()` in a handler → ✅ `await`.
- ❌ `ConfigureAwait(false)` in window code → ✅ a plain `await`.
- ❌ "Load" stays enabled while loading → ✅ disable it or use an async command.

## Summary

- The UI lives on one thread with a dispatcher queue.
- `await` does not block and returns to the UI thread.
- `Progress<T>` and `CancellationToken` give progress and cancellation.
- From another thread only through the dispatcher.

**Next:** dialogs, windows and navigation — [14 · Windows and dialogs](../14-windows-navigation-dialogs/basics.en.md).

## Related materials

- [Windows Forms: threading and async](../../../winforms/modules/10-threading-and-async/basics.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [Progress&lt;T&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.progress-1)
