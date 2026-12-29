---
title: "Threading and async: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Dispatcher priorities

Queued work has a priority. Blocking the UI thread delays the whole queue, timers included.

`MainWindow.xaml.cs`:

```csharp
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            var ticks = 0;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Thread.Sleep(400);
            Console.WriteLine($"after blocking the UI thread: ticks={ticks}");

            Dispatcher.BeginInvoke(() => Console.WriteLine("Background"), DispatcherPriority.Background);
            Dispatcher.BeginInvoke(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
            Dispatcher.BeginInvoke(() => Console.WriteLine("Send"), DispatcherPriority.Send);
            Console.WriteLine("handler finished");
        };
    }
}
```

```text
after blocking the UI thread: ticks=0
handler finished
Send
Normal
Background
```

During 400 ms of blocking the timer did not tick once. Queued actions ran after the handler ended, by descending priority. `Background` is below input and render, so it is used to split long work into chunks without losing responsiveness.

`DispatcherTimer` ticks on the UI thread and may be late when the queue is busy; `PeriodicTimer` and `System.Threading.Timer` are for background work.

## Deadlock

Waiting synchronously for an async method on the UI thread blocks the thread the method wants to return to.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            var work = FetchAsync();
            var finished = work.Wait(TimeSpan.FromSeconds(1));
            Console.WriteLine($"blocking wait finished: {finished}");
        };
    }

    private static async Task<int> FetchAsync()
    {
        await Task.Delay(100);
        return 42;
    }
}
```

```text
blocking wait finished: False
```

The delay is 100 ms, yet the method did not finish within a second. With `Wait()` and no timeout the application would hang forever. The way out is `await` all the way.

## Best practices

- `ConfigureAwait(false)` in library code, not window code.
- Cancel the previous request on a new one (search as you type).
- Async commands from [CommunityToolkit.Mvvm](../19-application-architecture/basics.en.md) instead of `async void`.

## Common mistakes

- ❌ `Dispatcher.Invoke` from background while the UI waits for it — a deadlock.
- ❌ Thousands of `InvokeAsync` per second flood the queue.
- ❌ A forgotten `timer.Stop()` keeps the window in memory.

## Comparison with other tracks

The WPF dispatcher resembles the [JavaScript event loop](../../../javascript/overview.en.md): one queue and one thread for the interface; unlike the browser, WPF has priorities and background threads with shared memory.

## Related materials

- [11 · Items: background collections](../11-items-and-collections/advanced.en.md)

## Sources

- [DispatcherPriority](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherpriority)
- [DispatcherTimer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatchertimer)
