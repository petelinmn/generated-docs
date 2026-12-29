---
title: "MVVM and commands: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM and commands: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Routed commands and hotkeys

Besides your own `ICommand`s, WPF has **routed commands** (`RoutedCommand`): `ApplicationCommands.Copy`, `New`, `Save` and others. The command does not know what to do: on execution an event travels the tree from the target element and a `CommandBinding` handles it. Many controls already carry such bindings: `TextBox` handles `Copy` and `Paste`. A `KeyBinding` connects keys with any command.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.CommandBindings>
        <CommandBinding Command="ApplicationCommands.New" Executed="OnNew" CanExecute="OnCanNew" />
    </Window.CommandBindings>
    <Window.InputBindings>
        <KeyBinding Key="F5" Command="{Binding RefreshCommand}" />
    </Window.InputBindings>
    <StackPanel Margin="12">
        <Button x:Name="NewButton" Command="ApplicationCommands.New" />
        <Button x:Name="CopyButton" Command="ApplicationCommands.Copy" />
        <TextBox x:Name="Comment" Text="fragile" />
        <Button x:Name="OpenButton" Content="Open" Command="{Binding OpenCommand}" CommandParameter="ORD-1001" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Input;

namespace OrderDesk;

public class ShellViewModel
{
    public RelayCommand RefreshCommand { get; } = new(_ => Console.WriteLine("Refresh"));

    public RelayCommand OpenCommand { get; } = new(number => Console.WriteLine($"Open {number}"));
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ShellViewModel();

        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"New: content = \"{NewButton.Content}\", enabled = {NewButton.IsEnabled}");
            ((RoutedCommand)NewButton.Command).Execute(null, NewButton);

            Console.WriteLine($"Copy without selection: {ApplicationCommands.Copy.CanExecute(null, Comment)}");
            Comment.SelectAll();
            Console.WriteLine($"Copy with selection: {ApplicationCommands.Copy.CanExecute(null, Comment)}");

            OpenButton.Command.Execute(OpenButton.CommandParameter);
            var key = (KeyBinding)InputBindings[0];
            Console.WriteLine($"Key binding: {key.Key}, command bound = {key.Command is not null}");
            key.Command!.Execute(null);
        };
    }

    private void OnCanNew(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

    private void OnNew(object sender, ExecutedRoutedEventArgs e) => Console.WriteLine("New order");
}
```

```text
New: content = "", enabled = True
New order
Copy without selection: False
Copy with selection: True
Open ORD-1001
Key binding: F5, command bound = True
Refresh
```

- `NewButton` is empty: only a `MenuItem` takes the command's `Text` as its caption, a button needs `Content`.
- The availability of `Copy` is decided by the text box: with no selection there is nothing to copy.
- `CommandParameter` is passed to `Execute` and `CanExecute`.
- A `KeyBinding` binds to a view model command: `InputBindings` inherit the window context.

## Notification of availability

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Button x:Name="PayButton" Content="Pay" Command="{Binding PayCommand}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public class PayViewModel
{
    public bool HasOrder { get; set; }

    public RelayCommand PayCommand { get; }

    public PayViewModel() => PayCommand = new RelayCommand(_ => { }, _ => HasOrder);
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new PayViewModel();
        DataContext = model;

        ContentRendered += (_, _) =>
        {
            model.HasOrder = true;
            Console.WriteLine($"Condition changed, no notification: {PayButton.IsEnabled}");
            model.PayCommand.RaiseCanExecuteChanged();
            Console.WriteLine($"After RaiseCanExecuteChanged: {PayButton.IsEnabled}");
        };
    }
}
```

```text
Condition changed, no notification: False
After RaiseCanExecuteChanged: True
```

Another common `RelayCommand` variant forwards the event to `CommandManager.RequerySuggested`:

```csharp
public event EventHandler? CanExecuteChanged
{
    add => CommandManager.RequerySuggested += value;
    remove => CommandManager.RequerySuggested -= value;
}
```

Then WPF re-queries all commands after input and focus changes. It is convenient, but the check runs often, and changes without user involvement (a server reply) need `CommandManager.InvalidateRequerySuggested()`.

## Asynchronous commands

`ICommand.Execute` returns `void`, so an asynchronous command is an `async void` with two duties: not to be started again and not to lose an exception.

```csharp
public class AsyncCommand(Func<Task> execute) : ICommand
{
    private bool _isRunning;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_isRunning;

    public async void Execute(object? parameter)
    {
        _isRunning = true;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        try
        {
            await execute();
        }
        finally
        {
            _isRunning = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
```

A ready implementation with cancellation and an `IsRunning` property is `AsyncRelayCommand` from CommunityToolkit.Mvvm ([module 19](../19-application-architecture/advanced.en.md)).

## Best practices

- Call dialogs and navigation from a view model through a service interface ([module 14](../14-windows-navigation-dialogs/advanced.en.md)).
- One view model per screen, not per application.
- Routed commands for editing actions, your own for application logic.

## Common mistakes

- ❌ `MessageBox.Show` in a view model → ✅ a dialog service: otherwise a test hangs on a window.
- ❌ An asynchronous command without protection against re-entry → ✅ a running flag.
- ❌ A heavy `CanExecute` → ✅ it is called often and must be cheap.

## Related materials

- [08 · Events and input](../08-routed-events-and-input/advanced.en.md)
- [13 · Threading and async](../13-threading-and-async/advanced.en.md)

## Sources

- [CommandManager.RequerySuggested](https://learn.microsoft.com/en-us/dotnet/api/system.windows.input.commandmanager.requerysuggested)
- [Input overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/input-overview)
