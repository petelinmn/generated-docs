---
title: "Windows, navigation and dialogs: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Windows, navigation and dialogs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Canceling a close

The `Closing` event allows canceling a close, for example with unsaved data.

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _unsaved = true;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
        Closed += (_, _) => Console.WriteLine("Closed");
        ContentRendered += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={IsVisible}");
            _unsaved = false;
            Close();
        };
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        e.Cancel = _unsaved;
        Console.WriteLine($"Closing, cancel={e.Cancel}");
    }
}
```

```text
Closing, cancel=True
after first Close: visible=True
Closing, cancel=False
Closed
```

`Closed` comes only after a close that was not canceled. `Closing` is synchronous: an `await` before `e.Cancel = true` does not help, so cancel first, then ask asynchronously and close again.

## System dialogs

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using Microsoft.Win32;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var dialog = new OpenFileDialog { Filter = "CSV files|*.csv|All files|*.*", Multiselect = true };
        Console.WriteLine($"FileName='{dialog.FileName}', filter index={dialog.FilterIndex}");
        var folder = new OpenFolderDialog { Title = "Export folder" };
        Console.WriteLine($"FolderName='{folder.FolderName}'");
        foreach (var buttons in Enum.GetValues<MessageBoxButton>())
            Console.WriteLine($"{(int)buttons} {buttons}");
    }
}
```

```text
FileName='', filter index=1
FolderName=''
0 OK
1 OKCancel
2 AbortRetryIgnore
3 YesNoCancel
4 YesNo
5 RetryCancel
6 CancelTryContinue
```

The `ShowDialog()` of these returns `bool?`; read `FileName`, `FileNames` or `FolderName`. `OpenFolderDialog` appeared in .NET 8. In .NET 10 `MessageBoxButton` gained `AbortRetryIgnore`, `RetryCancel` and `CancelTryContinue`.

## Frame and Page

For browser-like transitions there are `Frame` and `Page` with a navigation journal.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Frame x:Name="Host" NavigationUIVisibility="Hidden" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace OrderDesk;

public class ListPage : Page
{
    public ListPage() => Title = "Orders";
}

public class DetailsPage : Page
{
    public DetailsPage() => Title = "Details";
}

public partial class MainWindow : Window
{
    private readonly Queue<Action> _steps = new();

    public MainWindow()
    {
        InitializeComponent();
        Host.Navigated += (_, e) =>
        {
            Console.WriteLine($"navigated: {((Page)e.Content).Title}, CanGoBack={Host.CanGoBack}");
            if (_steps.TryDequeue(out var next))
                Dispatcher.BeginInvoke(next);
        };
        _steps.Enqueue(() => Host.Navigate(new DetailsPage()));
        _steps.Enqueue(() => Host.GoBack());
        Host.Navigate(new ListPage());
    }
}
```

```text
navigated: Orders, CanGoBack=False
navigated: Details, CanGoBack=True
navigated: Orders, CanGoBack=False
```

Navigation is asynchronous: `Navigate` only queues the transition, the result is seen in `Navigated`. Many MVVM applications do without `Page`: a `ContentControl` is bound to a "current view model" property, and the view is picked by an implicit [`DataTemplate`](../10-templates/basics.en.md).

## Dialogs and MVVM

A view model should not create windows: it could not be tested. Hide dialogs behind an interface.

```csharp
public interface IDialogService
{
    bool Confirm(string question);
    string? PickExportFile();
}
```

The implementation lives in the application project and calls `MessageBox` and `SaveFileDialog`; a test substitutes its own.

## Best practices

- Always set `Owner`.
- `SizeToContent` for dialogs instead of fixed sizes.
- One navigation approach per application.

## Common mistakes

- ❌ `await` in `Closing` without canceling.
- ❌ A `Frame` with `Page` for two screens.
- ❌ `MessageBox` from a view model.

## Comparison with other tracks

A dialog service is plain dependency inversion from [software design](../../../software-design/overview.en.md).

## Related materials

- [19 · Application architecture](../19-application-architecture/advanced.en.md)

## Sources

- [Window.Closing](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.closing)
- [Navigation overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/navigation-overview)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
- [What's new in WPF for .NET 8](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net80)
