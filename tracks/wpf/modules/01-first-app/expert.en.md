---
title: "First application: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## What the build generates

From `App.xaml` the markup compiler creates the entry point in `obj/.../App.g.cs`:

```csharp
[System.STAThreadAttribute()]
public static void Main() {
    OrderDesk.App app = new OrderDesk.App();
    app.InitializeComponent();
    app.Run();
}
```

The application's `InitializeComponent` assigns `StartupUri` and resources. In `MainWindow.g.cs` the window's `InitializeComponent` calls `Application.LoadComponent(this, uri)`, which reads the [BAML](../02-xaml/expert.en.md) embedded in the assembly. An own entry point is rarely needed (checks before WPF is created, Generic Host): `App.xaml` is then switched from `ApplicationDefinition` to `Page`, and you write `Main` with `[STAThread]` yourself.

## Threads inside

A WPF application usually starts with two threads: the **UI thread** (input, handlers, layout) and the **render thread**, which puts the picture on screen. The render thread is managed by the library, and application code does not run on it.

`Dispatcher.Run` is a Windows message loop: it takes messages from the thread queue and hands them to windows, and between them runs dispatcher operations by priority. `ShowDialog` and `MessageBox.Show` start a nested loop: the calling method stands still while windows keep receiving messages.

Almost all WPF objects derive from `DispatcherObject` and are tied to the thread that created them. The exception is **frozen** `Freezable` objects (brushes, pens, geometries): after `Freeze()` they are immutable and usable from any thread.

### DispatcherPriority

| Priority | For what |
|---|---|
| `Send` | before all others |
| `Normal` | ordinary operations |
| `DataBind` | together with data binding |
| `Render` | together with rendering |
| `Loaded` | after layout and render, before input |
| `Input` | like input processing |
| `Background` | after the operations above |
| `ContextIdle` | when background operations are done |
| `ApplicationIdle` | when the application is idle |
| `SystemIdle` | when the system is idle |
| `Inactive` | queued but not processed |

The levels are listed from highest to lowest. `InvokeAsync` queues an operation and returns a `DispatcherOperation` that can be awaited; `Invoke` blocks the calling thread; `BeginInvoke` is the older form of asynchronous queuing.

## Pitfalls

All five are checked by one program (the project from the [basics](basics.en.md#preparation), an empty window with `Width="300" Height="200"`):

```csharp
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        var thawed = new SolidColorBrush(Colors.Red);
        var frozen = new SolidColorBrush(Colors.Red);
        frozen.Freeze();

        await Task.Run(() =>
        {
            Try("frozen brush", () => frozen.Color.ToString());
            Try("unfrozen brush", () => thawed.Color.ToString());
        });

        var done = new TaskCompletionSource();
        var second = new Thread(() =>
        {
            var window = new Window { Title = "Second UI thread", Width = 200, Height = 100, Content = "Printing" };
            window.ContentRendered += (_, _) =>
            {
                Console.WriteLine($"Second window on own dispatcher: {window.Dispatcher != Dispatcher}");
                window.Close();
            };
            window.Closed += (_, _) => window.Dispatcher.InvokeShutdown();
            window.Show();
            Dispatcher.Run();
            done.SetResult();
        });
        second.SetApartmentState(ApartmentState.STA);
        second.Start();
        await done.Task;

        var mta = new Thread(() => Try("window on MTA thread", () => new Window().Title));
        mta.Start();
        mta.Join();

        await Task.Delay(10).ConfigureAwait(false);
        Try("Title after ConfigureAwait(false)", () => Title);
    }

    private static void Try(string name, Func<string> action)
    {
        try
        {
            action();
            Console.WriteLine($"{name}: ok");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{name}: {ex.GetType().Name}");
        }
    }
}
```

```text
frozen brush: ok
unfrozen brush: InvalidOperationException
Second window on own dispatcher: True
window on MTA thread: InvalidOperationException
Title after ConfigureAwait(false): InvalidOperationException
```

1. A background thread reads a frozen brush but not an unfrozen one: even reading a property checks the thread.
2. A second window can run on its own UI thread: an STA thread, `Show`, then `Dispatcher.Run`. Without `InvokeShutdown` the loop never ends. Such a window cannot be updated from the main thread directly.
3. A window cannot be created on an MTA thread (including a pool thread).
4. After `ConfigureAwait(false)` the handler code runs on a pool thread, and touching the window fails. The call is not needed in handlers.
5. A window without content does not raise `ContentRendered`, which is why the second window sets `Content`.

Two more pitfalls are covered in the [advanced level](advanced.en.md): an invisible window keeps the process alive, and `Shutdown` in `OnStartup` does not cancel `StartupUri`.

## Trade-offs

| Choice | Plus | Minus |
|---|---|---|
| `StartupUri` | nothing to write | no dependencies can be passed to the window constructor |
| window in `OnStartup` | DI, checks before showing | you call `Show` yourself |
| one UI thread | simple code | heavy layout in one window slows all |
| a thread per window | independent windows | manual synchronization, shared objects only frozen |

## Code review

A change from a PR: an order import button and a log window. Markup:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200">
    <StackPanel Margin="16">
        <Button x:Name="ImportButton" Content="Import" Click="OnImportClick" />
        <TextBlock x:Name="StatusText" />
    </StackPanel>
</Window>
```

The code under review:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly Window _log = new() { Title = "Import log" };

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnImportClick(object sender, RoutedEventArgs e)
    {
        int count = LoadOrdersAsync().Result;
        StatusText.Text = $"Imported: {count}";
        Console.WriteLine(StatusText.Text);
    }

    private static async Task<int> LoadOrdersAsync()
    {
        await Task.Delay(500);
        return 3;
    }
}
```

On pressing "Import" the window hangs forever.

| Where | Severity | Comment |
|---|---|---|
| `LoadOrdersAsync().Result` | blocker | deadlock: the continuation waits for a thread that is stuck in `.Result` |
| the `_log` field | high | a window is created but never shown or closed: the process will not exit |
| the handler | medium | no handling of a load error; a second click starts a second import |

The fixed code:

```csharp
using System.IO;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnImportClick(object sender, RoutedEventArgs e)
    {
        ImportButton.IsEnabled = false;
        try
        {
            int count = await LoadOrdersAsync();
            StatusText.Text = $"Imported: {count}";
        }
        catch (IOException ex)
        {
            StatusText.Text = $"Import failed: {ex.Message}";
        }
        finally
        {
            ImportButton.IsEnabled = true;
        }

        Console.WriteLine(StatusText.Text);
    }

    private static async Task<int> LoadOrdersAsync()
    {
        await Task.Delay(500);
        return 3;
    }
}
```

```text
Imported: 3
```

## Code review checklist

- No `.Result`, `.Wait()` or `GetAwaiter().GetResult()` on the UI thread.
- Long synchronous work is moved to `Task.Run`; elements change only on the UI thread.
- `async void` only in handlers, expected exceptions caught.
- The button of a long operation is disabled while it runs.
- Windows are not created "for later"; child windows have an `Owner`.
- `DispatcherUnhandledException` does not swallow every exception.

## Interview questions

**1. What is the UI thread and why is there one?**

<details><summary>Answer</summary>

The thread that created the elements. WPF objects are not thread-safe and check the thread on access, which removes the need for locks inside the library.

</details>

**2. How does Invoke differ from InvokeAsync?**

<details><summary>Answer</summary>

`Invoke` blocks the calling thread until the work runs; `InvokeAsync` queues it and returns an awaitable object.

</details>

**3. Why STAThread?**

<details><summary>Answer</summary>

WPF relies on COM and Windows components (clipboard, drag and drop, dialogs) that need the single-threaded mode. Without it the window constructor throws.

</details>

**4. Trick: can WPF have two UI threads?**

<details><summary>Answer</summary>

Yes: each STA thread with its own `Dispatcher.Run`. Objects are not passed between them directly, except frozen ones.

</details>

**5. What is ShutdownMode and its default?**

<details><summary>Answer</summary>

When the application ends; the default is `OnLastWindowClose`.

</details>

**6. Trick: all windows are closed but the process is alive. Why?**

<details><summary>Answer</summary>

A window was created but never shown, `OnExplicitShutdown` is in effect, or a foreground thread is running, for example a second UI thread.

</details>

**7. How does Loaded differ from ContentRendered and the constructor?**

<details><summary>Answer</summary>

The constructor has no sizes yet; `Loaded` means elements are built and measured; `ContentRendered` means content was drawn for the first time.

</details>

**8. Why does .Result in a handler hang?**

<details><summary>Answer</summary>

The `await` continuation is posted to the UI thread context, which is blocked waiting for that same task.

</details>

**9. What does DispatcherUnhandledException catch and what not?**

<details><summary>Answer</summary>

Only exceptions on the UI thread. For background threads there is `AppDomain.UnhandledException`, for forgotten tasks `TaskScheduler.UnobservedTaskException`.

</details>

**10. What is Freezable?**

<details><summary>Answer</summary>

An object that can be frozen: it stops changing, stops tracking changes and is usable from any thread.

</details>

## Cheat sheet

```text
Startup -> ctor -> SourceInitialized -> Loaded -> ContentRendered -> Closing -> Closed -> Exit
UI update from background: await, Dispatcher.InvokeAsync, IProgress<T>
never .Result / .Wait() on the UI thread
```

## Related materials

- [Concurrency in C#](../../../csharp/modules/18-concurrency/overview.en.md)
- [02 · XAML: expert](../02-xaml/expert.en.md)

## Sources

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [DispatcherPriority](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherpriority)
- [Freezable objects overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/freezable-objects-overview)
