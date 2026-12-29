---
title: "Exercises: Threading and async"
lang: en
track: winforms
kind: module
doc: exercises
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Threading and async

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A background computation

**Task:** compute on the pool, show the result in a label, keep the window responsive.

**Expected result:**

```text
before: UI thread
work: pool thread
after: UI thread, Total: 42
timer ticked during work: True
InvokeAsync: UI thread, InvokeRequired=False
InvokeRequired in the task: True
```

<details><summary>Hint</summary>

`Task.Run`, `InvokeAsync`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A cancellable import

**Task:** a progress bar and a cancel button.

**Expected result:**

```text
click returned, start enabled=False
import cancelled, progress between 1 and 9: True
```

<details><summary>Hint</summary>

`Progress<int>`, `CancellationTokenSource`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private CancellationTokenSource? _import;

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(260, 90);
        var bar = new ProgressBar { Location = new Point(12, 12), Width = 236, Maximum = 10 };
        var start = new Button { Location = new Point(12, 46), Text = "Import" };
        var cancel = new Button { Location = new Point(100, 46), Text = "Cancel", Enabled = false };
        Controls.AddRange(bar, start, cancel);

        start.Click += async (_, _) =>
        {
            start.Enabled = false;
            cancel.Enabled = true;
            using var source = _import = new CancellationTokenSource();
            var progress = new Progress<int>(done => bar.Value = done);
            try
            {
                await Task.Run(() => Import(progress, source.Token), source.Token);
                Console.WriteLine("import finished");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"import cancelled, progress between 1 and 9: {bar.Value is > 0 and < 10}");
            }
            finally
            {
                _import = null;
                start.Enabled = true;
                cancel.Enabled = false;
            }
        };
        cancel.Click += (_, _) => _import?.Cancel();

        Shown += async (_, _) =>
        {
            start.PerformClick();
            Console.WriteLine($"click returned, start enabled={start.Enabled}");
            await Task.Delay(350);
            cancel.PerformClick();
        };
    }

    private static void Import(IProgress<int> progress, CancellationToken token)
    {
        for (var i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            Thread.Sleep(100);
            progress.Report(i);
        }
    }
}
```

</details>

## 3. 🔴 Show the deadlock

**Task:** reproduce the `Wait` hang with a timeout and remove it.

**Expected result:**

```text
Wait on the UI thread finished: False
awaited: 7
ConfigureAwait(false), Wait finished: True
caught: no connection
```

<details><summary>Hint</summary>

`ConfigureAwait(false)`, `await`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += async (_, _) =>
        {
            var task = LoadAsync();
            var finished = task.Wait(1000); // blocks the UI thread
            Console.WriteLine($"Wait on the UI thread finished: {finished}");
            Console.WriteLine($"awaited: {await task}");

            var safe = LibraryLoadAsync();
            Console.WriteLine($"ConfigureAwait(false), Wait finished: {safe.Wait(1000)}");

            try
            {
                await FailAsync();
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"caught: {e.Message}");
            }
        };
    }

    private static async Task<int> LoadAsync()
    {
        await Task.Delay(100); // the continuation needs the UI thread
        return 7;
    }

    private static async Task<int> LibraryLoadAsync()
    {
        await Task.Delay(100).ConfigureAwait(false);
        return 7;
    }

    private static async Task FailAsync()
    {
        await Task.Delay(10);
        throw new InvalidOperationException("no connection");
    }
}
```

</details>
