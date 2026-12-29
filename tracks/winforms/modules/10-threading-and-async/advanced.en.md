---
title: "Threading and async: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Threading and async: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Progress and cancellation

A `Progress<T>` created on the UI thread calls its delegate there too. Cancellation is cooperative: the work itself checks the `CancellationToken`.

`MainForm.cs`:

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

```text
click returned, start enabled=False
import cancelled, progress between 1 and 9: True
```

- `PerformClick` returned without waiting for the import: the `async void` handler yielded at the first `await`.
- `finally` restores the buttons on any outcome.
- `Import` knows nothing about the form: it receives an `IProgress<int>` and a token.

## Deadlock

If the UI thread waits for a task synchronously while the task's continuation needs the UI thread, both wait for each other.

`MainForm.cs`:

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

```text
Wait on the UI thread finished: False
awaited: 7
ConfigureAwait(false), Wait finished: True
caught: no connection
```

- A 1000 ms `Wait` did not see a 100 ms task finish: the continuation sat in the queue of the busy thread. Without a timeout the application would hang forever.
- With `ConfigureAwait(false)` the continuation runs on the pool, so `Wait` finished. It is a safeguard for libraries, not an excuse to `Wait` in an application.
- An exception from `await` is caught by an ordinary `catch`.

## Best practices

- `async void` only for handlers, with the body in `try`.
- All other methods return `Task`.
- Cancel running work when the form closes.
- Throttle frequent progress updates.

## Common mistakes

- ❌ `ConfigureAwait(false)` in a handler followed by control access.
- ❌ Updating a control after the form has closed.
- ❌ `Task.Run` around every async call.

## Comparison with other tracks

WPF uses a `Dispatcher` (`InvokeAsync`) for this, WinForms uses methods of the control itself. `await` behaves the same.

## Related materials

- [05 · Forms and dialogs](../05-forms-and-dialogs/advanced.en.md)

## Sources

- [Progress](https://learn.microsoft.com/en-us/dotnet/api/system.progress-1)
- [Cancellation](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)
