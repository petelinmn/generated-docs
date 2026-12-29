---
title: "Exercises: Threading and async"
lang: en
track: wpf
kind: module
doc: exercises
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Threading and async

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 From background to UI

**Task:** after `ConfigureAwait(false)` update a `TextBlock` without an exception.

**Expected result:**

```text
Status=done: UI thread = True
```

<details><summary>Hint</summary>

`Dispatcher.InvokeAsync`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 Progress and cancellation

**Task:** a five-step load with a progress bar and cancellation by timeout.

**Expected result:**

```text
canceled, bar below 100: True
```

<details><summary>Hint</summary>

`Progress<T>`, `CancellationTokenSource(TimeSpan)`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Priorities

**Task:** predict and check the order of three actions with different priorities.

**Expected result:**

```text
handler finished
Send
```

<details><summary>Hint</summary>

`Dispatcher.BeginInvoke(action, priority)`.

</details>

<details><summary>Solution</summary>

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

</details>
