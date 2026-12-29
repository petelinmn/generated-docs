---
title: "First application: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OOP in C#](../../../csharp/modules/04-oop-basics/basics.en.md), [events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md) · **Time:** ~1 h

## What this module is about

A console program runs from top to bottom and ends. A desktop application works differently: it shows a window and waits for the user to do something. This module covers what a WPF application consists of, in which order it starts and closes, and why long work must not run where clicks are handled. The result is the first window of **OrderDesk**, an application for an online store operator.

## Preparation

Windows and the .NET 10 SDK are required. The project is created once:

```bash
dotnet new wpf -n OrderDesk
cd OrderDesk
```

In `OrderDesk.csproj` replace `WinExe` with `Exe`, so that a console opens with the window and `Console.WriteLine` output is visible:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
  </PropertyGroup>

</Project>
```

The `-windows` suffix and the `UseWPF` property bring in the WPF libraries. The examples below replace the contents of individual files; the other files stay as the template created them.

## What an application consists of

A WPF application resembles an office with a single clerk at the front desk. `Application` is the office itself: it opens, works and closes. `Window` is the counter where visitors come. The clerk is the **UI thread**: it takes requests from a queue one at a time — key presses, clicks, redrawing. That queue is called the **dispatcher** (`Dispatcher`).

```mermaid
flowchart LR
    Main["Main()"] --> App["Application.Run()"]
    App --> Q["Dispatcher: work queue"]
    Q --> H["your handlers"]
    Q --> R["layout and rendering"]
    Input["mouse, keyboard, timers"] --> Q
```

Each window is described by two files:

| File | What is in it |
|---|---|
| `MainWindow.xaml` | the look, in [XAML](../02-xaml/basics.en.md) — a markup language where an element corresponds to a .NET object |
| `MainWindow.xaml.cs` | **code-behind**: the constructor and event handlers in C# |

Both files are parts of one `partial` class. The `InitializeComponent()` call in the constructor creates everything the markup describes. The `Main` method is not visible in the project: the build generates it from `App.xaml`, and it creates the `App` object and calls `Run()`.

## Lifecycle of the application and the window

The order of events is needed all the time: where to load data, where to ask about unsaved changes. It is easier to see than to memorize.

`App.xaml` — without `StartupUri`, the window is created by code:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
</Application>
```

`App.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Console.WriteLine("App: Startup");

        var window = new MainWindow();
        Console.WriteLine("App: window created, calling Show");
        window.Show();
        Console.WriteLine("App: Show returned");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Console.WriteLine($"App: Exit, code {e.ApplicationExitCode}");
        base.OnExit(e);
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <TextBlock Text="No orders yet" Margin="16" />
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
        Console.WriteLine("Window: constructor finished");

        SourceInitialized += (_, _) => Console.WriteLine("Window: SourceInitialized");
        Activated += (_, _) => Console.WriteLine("Window: Activated");
        Loaded += (_, _) => Console.WriteLine("Window: Loaded");
        ContentRendered += (_, _) => Console.WriteLine("Window: ContentRendered");
        Closing += (_, _) => Console.WriteLine("Window: Closing");
        Closed += (_, _) => Console.WriteLine("Window: Closed");
    }
}
```

`dotnet run`, then close the window with the close button:

```text
App: Startup
Window: constructor finished
App: window created, calling Show
Window: SourceInitialized
Window: Activated
Window: Loaded
App: Show returned
Window: ContentRendered
Window: Closing
Window: Closed
App: Exit, code 0
```

What happened:

- `SourceInitialized` — the window got a Windows handle (HWND);
- `Loaded` — elements are built and measured; data is usually loaded here. It fired inside `Show()`, before the `Show returned` line;
- `ContentRendered` — the content was drawn for the first time, after `Show()` returned;
- `Closing` — the window is about to close, and this can still be cancelled (`e.Cancel = true`);
- `Closed`, then `Exit` — the window is closed, the application ends.

## Reacting to user actions

An element in the markup gets a name (`x:Name`) so that code can refer to it, and a handler is attached with an event attribute.

`MainWindow.xaml` (`App.xaml` has `StartupUri="MainWindow.xaml"` again, `App.xaml.cs` is the empty class from the template):

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="300">
    <StackPanel Margin="16">
        <TextBlock Text="Customer" />
        <TextBox x:Name="CustomerBox" Text="Anna" />
        <Button Content="Add order" Margin="0,8" Click="OnAddOrderClick" />
        <ListBox x:Name="OrdersList" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private int _lastNumber = 1000;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnAddOrderClick(object sender, RoutedEventArgs e)
    {
        string customer = CustomerBox.Text.Trim();
        if (customer.Length == 0)
        {
            Console.WriteLine("Rejected: customer name is empty");
            return;
        }

        string order = $"ORD-{++_lastNumber}: {customer}";
        OrdersList.Items.Add(order);
        CustomerBox.Clear();
        Console.WriteLine($"Added {order}; orders in list: {OrdersList.Items.Count}");
    }
}
```

Two presses of "Add order" in a row:

```text
Added ORD-1001: Anna; orders in list: 1
Rejected: customer name is empty
```

The first press added a line and cleared the box, so the second was rejected. `StackPanel` puts elements one under another — panels are covered in [03 · Layout](../03-layout/basics.en.md). Reading and writing properties through element names suits small windows; larger applications connect data and markup with data binding ([module 05](../05-data-binding/basics.en.md)).

## Several windows and shutdown

An extra window is shown with `Show` (does not block the others) or `ShowDialog` (modal: the main window is unavailable while it is open). The `Owner` property makes a window owned: it stays above its owner and closes together with it.

**`ShutdownMode`** decides when the application ends:

| Value | The application ends |
|---|---|
| `OnLastWindowClose` (default) | when the last window is closed |
| `OnMainWindowClose` | when the main window (`MainWindow`) is closed |
| `OnExplicitShutdown` | only on a `Shutdown()` call |

`App.xaml`:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             ShutdownMode="OnMainWindowClose"
             StartupUri="MainWindow.xaml">
</Application>
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="200">
    <Button Content="Show details" Margin="16" Click="OnShowDetailsClick" />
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
    }

    private void OnShowDetailsClick(object sender, RoutedEventArgs e)
    {
        var details = new Window { Title = "Order details", Width = 300, Height = 150, Owner = this };
        details.Closed += (_, _) => Console.WriteLine("Details closed");
        details.Show();

        Console.WriteLine($"Open windows: {Application.Current.Windows.Count}");
        Console.WriteLine($"Main window: {Application.Current.MainWindow.Title}");
        Console.WriteLine($"Owned by main: {OwnedWindows.Count}");
    }
}
```

Press "Show details", then close the main window:

```text
Open windows: 2
Main window: Order desk
Owned by main: 1
Details closed
```

## The UI thread

Element properties may be changed only from the thread that created them. A long operation in a handler occupies that thread, and the window stops responding. So the work is moved off it with [`async`/`await`](../../../csharp/modules/10-async-await/basics.en.md), and a background thread reaches elements through `Dispatcher`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="200">
    <TextBlock x:Name="StatusText" Text="Loading orders..." Margin="16" />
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
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Console.WriteLine($"UI thread: {Environment.CurrentManagedThreadId}, {Thread.CurrentThread.GetApartmentState()}");

        await Task.Run(() =>
        {
            Console.WriteLine($"Pool thread: {Environment.CurrentManagedThreadId}");
            Console.WriteLine($"CheckAccess: {StatusText.CheckAccess()}");
            try
            {
                StatusText.Text = "3 orders";
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"{ex.GetType().Name} on direct update");
            }

            Dispatcher.Invoke(() => StatusText.Text = "3 orders");
        });

        Console.WriteLine($"After await: thread {Environment.CurrentManagedThreadId}, text = {StatusText.Text}");
    }
}
```

Output (your thread numbers may differ):

```text
UI thread: 2, STA
Pool thread: 4
CheckAccess: False
InvalidOperationException on direct update
After await: thread 2, text = 3 orders
```

`Task.Run` executed the lambda on a pool thread. A direct assignment there threw, and `Dispatcher.Invoke` passed it to the UI thread and waited for it. After `await` the method continued on thread 2 again: WPF returns the continuation to the UI thread, and elements can be changed there directly.

## When to use

**Fits:** desktop tools and business applications for Windows only; complex forms, grids and panels; access to Windows devices and APIs.

**Does not fit:** macOS, Linux or mobile devices are needed; the application must open in a browser.

| Technology | Platforms | Interface | When to choose |
|---|---|---|---|
| WPF | Windows | XAML, custom styles and templates | rich desktop applications for Windows |
| WinForms | Windows | designer and code | simple utilities, maintaining old code |
| WinUI 3 | Windows | XAML, Windows App SDK controls | a new Windows 11 style interface |
| .NET MAUI | Windows, macOS, iOS, Android | XAML | one codebase for desktop and mobile |
| Avalonia | Windows, macOS, Linux and others | XAML similar to WPF | cross-platform desktop interface |
| [Blazor](../../../blazor/overview.en.md) | browser | Razor, HTML and CSS | a web application in C# |

## Try it yourself

<details>
<summary>Remove Owner = this and ShutdownMode in the two-window example. What happens when the main window closes?</summary>

The details window stays and the application keeps running: `OnLastWindowClose` applies by default, and a window without an owner is not closed with the main one.

</details>

<details>
<summary>Replace Task.Run in the thread example with a direct Thread.Sleep(5000) in OnLoaded. What does the user see?</summary>

The window appears empty and does not respond for five seconds: the UI thread is busy and handles neither rendering nor input.

</details>

## Beginner mistakes

- ❌ Long work right in a handler → ✅ `await` an asynchronous operation, or `Task.Run` for computations.
- ❌ Changing elements from a background thread → ✅ return to the UI thread with `await` or `Dispatcher`.
- ❌ Loading data in the window constructor → ✅ in the `Loaded` handler: the window exists and an error can be shown to the user.

## Summary

- An application is an `Application`, windows and a loop processing the `Dispatcher` queue on one UI thread.
- A window consists of XAML and code-behind of one class.
- The order: `Startup` → constructor → `Loaded` → `ContentRendered` → `Closing` → `Closed` → `Exit`.
- `ShutdownMode` defines when the application ends; by default, after the last window.
- Elements are changed only from the UI thread.

**Next:** what exactly the elements and attributes in `.xaml` mean and how objects come out of them — [02 · XAML](../02-xaml/basics.en.md).

## Related materials

- [Windows Forms: first app](../../../winforms/modules/01-first-app/basics.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/basics.en.md)
- [02 · XAML](../02-xaml/basics.en.md)

## Sources

- [Application management overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/application-management-overview)
- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [Windows overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/)
