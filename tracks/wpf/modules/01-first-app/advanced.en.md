---
title: "First application: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples use the `OrderDesk` project from the [basics](basics.en.md#preparation).

## Unhandled exceptions

An exception that escapes a handler on the UI thread terminates the application. The `Application.DispatcherUnhandledException` event gives a last chance to log it and decide whether to continue: `e.Handled` does that.

`App.xaml` is from the template (`StartupUri="MainWindow.xaml"`). `App.xaml.cs`:

```csharp
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandled;
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Console.WriteLine($"Unhandled on UI thread: {e.Exception.Message}");
        e.Handled = e.Exception is InvalidDataException;
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200">
    <StackPanel Margin="16">
        <Button Content="Bad data" Click="OnBadDataClick" />
        <Button Content="Bug" Click="OnBugClick" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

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

    private void OnBadDataClick(object sender, RoutedEventArgs e) =>
        throw new InvalidDataException("order line has no price");

    private void OnBugClick(object sender, RoutedEventArgs e) =>
        throw new NullReferenceException("order was not loaded");
}
```

Press "Bad data" twice, then "Bug":

```text
Unhandled on UI thread: order line has no price
Unhandled on UI thread: order line has no price
Unhandled on UI thread: order was not loaded
```

After the third message the process ends with an unhandled `NullReferenceException`: `Handled` stayed `false`.

Note `using System.IO`: in a WPF project this namespace is not among the implicit `using` directives, unlike in a console application.

The event sees only UI thread exceptions. For the others there are `AppDomain.CurrentDomain.UnhandledException` (log before the crash) and `TaskScheduler.UnobservedTaskException` (tasks whose exceptions nobody read). An exception from an `async void` handler also reaches `DispatcherUnhandledException`: `async void` rethrows it into the synchronization context of the UI thread.

## Cancelling the close

`Closing` receives `CancelEventArgs`. This is the place to ask about unsaved changes.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200" Closing="OnClosing">
    <Button Content="Edit order" Margin="16" Click="OnEditClick" />
</Window>
```

`MainWindow.xaml.cs` (`App.xaml.cs` is empty again):

```csharp
using System.ComponentModel;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _hasUnsavedChanges;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnEditClick(object sender, RoutedEventArgs e) => _hasUnsavedChanges = true;

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_hasUnsavedChanges)
        {
            return;
        }

        Console.WriteLine("Closing cancelled: unsaved changes");
        e.Cancel = true;
        _hasUnsavedChanges = false; // the second attempt closes the window
    }
}
```

After "Edit order" the first attempt to close the window is cancelled:

```text
Closing cancelled: unsaved changes
```

A real application shows `MessageBox.Show(this, ..., MessageBoxButton.YesNoCancel)` instead of resetting the flag. An `await` before setting `e.Cancel` does not work: the handler returns before the answer, and the window closes. So for asynchronous saving, cancel the close first, then save and call `Close()` again.

## An invisible window prevents shutdown

`OnLastWindowClose` counts every created window, including ones never shown.

```csharp
using System.Windows;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly Window _preview = new() { Title = "Preview" }; // created, never shown

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += (_, _) => Console.WriteLine($"Main closed, windows left: {Application.Current.Windows.Count}");
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.InvokeAsync(() => Console.WriteLine("Background"), DispatcherPriority.Background);
        Dispatcher.InvokeAsync(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
        Dispatcher.InvokeAsync(() => Console.WriteLine("Render"), DispatcherPriority.Render);
        Console.WriteLine("Loaded handler finished");
    }
}
```

`MainWindow.xaml` is an empty window with `Title="Order desk" Width="300" Height="200"`. Output after closing the window:

```text
Loaded handler finished
Normal
Render
Background
Main closed, windows left: 1
```

The process does not end: the `_preview` window remains. Fix it by creating the window right before showing it, calling `Close()`, or using `OnMainWindowClose`.

## Dispatcher priorities

The same output shows the queue order: the items were queued as `Background`, `Normal`, `Render` but ran by priority — `Normal`, `Render`, `Background`, all after the handler returned. The full list of levels is in the [expert level](expert.en.md#dispatcherpriority). `Background` priority is convenient for work to be done after rendering and input processing.

## Deadlock on `.Result` and `.Wait`

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Task<int> task = CountOrdersAsync();
            bool finished = task.Wait(TimeSpan.FromSeconds(2)); // blocks the UI thread
            Console.WriteLine($"Finished while blocking: {finished}");
        };
    }

    private static async Task<int> CountOrdersAsync()
    {
        await Task.Delay(100); // the continuation is posted to the UI thread
        return 3;
    }
}
```

```text
Finished while blocking: False
```

The task takes 100 ms but does not finish even in two seconds: its continuation waits in the dispatcher queue, while the thread that must run it is stuck in `Wait`. Without the time limit the application would hang forever. Solutions: `await` all the way up to the handler; in library code, `ConfigureAwait(false)` (see [async/await](../../../csharp/modules/10-async-await/advanced.en.md)).

## Single instance and command line arguments

A named `Mutex` can forbid a second launch. `App.xaml` has no `StartupUri`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class App : Application
{
    private Mutex? _instanceLock;

    protected override void OnStartup(StartupEventArgs e)
    {
        _instanceLock = new Mutex(initiallyOwned: true, @"Local\OrderDesk.SingleInstance", out bool isFirst);
        if (!isFirst)
        {
            Console.WriteLine("Already running, exiting");
            Shutdown(1);
            return;
        }

        string customer = e.Args.Length > 0 ? e.Args[0] : "(any)";
        Console.WriteLine($"Started, customer filter: {customer}");
        base.OnStartup(e);
        new MainWindow().Show();
    }
}
```

`MainWindow.xaml.cs` prints `MainWindow created` after `InitializeComponent()`. Run `dotnet run -- Anna` and then a second instance from another terminal:

```text
Started, customer filter: Anna
MainWindow created
```

```text
Already running, exiting
```

The window is created in code on purpose. With `StartupUri` kept, the second instance still manages to create the main window after `Shutdown(1)`: `Shutdown` only queues the shutdown, while navigation to `StartupUri` follows `Startup`.

## Best practices

- Keep code-behind thin: reading fields and calling services, no business rules.
- Hook up unhandled exception logging at the start of `OnStartup`.
- `async void` only for event handlers, with `try`/`catch` for expected errors.
- Disable the button that starts a long operation while it runs: during `await` the window accepts clicks.

## Common mistakes

- ❌ `e.Handled = true` for any exception → ✅ only for those after which the application state is certainly intact.
- ❌ `Dispatcher.Invoke` from a background task that the UI thread awaits with `.Wait()` → ✅ it is the same deadlock; use `await`.
- ❌ `Environment.Exit` instead of `Shutdown` → ✅ `Shutdown` raises `Exit` and closes windows properly.

## Comparison with other tracks

In [Unity](../../../unity/modules/03-scripting-and-lifecycle/basics.en.md) the engine calls your code every frame; in WPF code runs only in response to an event. In [JavaScript](../../../javascript/overview.en.md) the task queue and single thread work much like the dispatcher.

## Related materials

- [async/await: advanced](../../../csharp/modules/10-async-await/advanced.en.md)
- [02 · XAML](../02-xaml/advanced.en.md)

## Sources

- [Application.DispatcherUnhandledException](https://learn.microsoft.com/en-us/dotnet/api/system.windows.application.dispatcherunhandledexception)
- [Window.Closing](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.closing)
- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
