---
title: "MVVM and commands: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM and commands: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Data binding](../05-data-binding/basics.en.md) · **Time:** ~1.5 h

## What this module is about

After [module 05](../05-data-binding/basics.en.md) the data of the order card lives in an object, but clicks are still handled in code-behind. The rule "the button is available only when the customer name is not empty" is spread across window handlers, and it cannot be checked without opening the window. This module moves actions into the same object as the data and gives screen logic testable without UI.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## MVVM

**MVVM** (Model–View–ViewModel) splits a screen into three parts. The **model** holds domain objects and rules. The **view** is markup. The **view model** is an object holding the screen state and actions. Think of a remote control and a TV: the remote buttons know nothing about the insides, they send commands.

```mermaid
flowchart LR
    V["View (XAML)"] -->|"Binding, Command"| VM["ViewModel"]
    VM -->|PropertyChanged| V
    VM --> M["Model / services"]
```

There is no arrow from the view model to buttons and boxes: it knows nothing about elements.

## A command

A **command** is an object implementing `ICommand`: `Execute` performs the action, `CanExecute` says whether it is available, the `CanExecuteChanged` event asks to check again. A button with a `Command` calls `Execute` and disables itself. WPF has the interface but no ready simple implementation, so a small `RelayCommand` class is written.

`RelayCommand.cs`:

```csharp
using System.Windows.Input;

namespace OrderDesk;

public class RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => execute(parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
```

`OrdersViewModel.cs`:

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace OrderDesk;

public class OrdersViewModel : INotifyPropertyChanged
{
    private string _newCustomer = "";
    private int _lastNumber = 1000;

    public OrdersViewModel() =>
        AddCommand = new RelayCommand(_ => Add(), _ => NewCustomer.Trim().Length > 0);

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<string> Orders { get; } = [];

    public RelayCommand AddCommand { get; }

    public string NewCustomer
    {
        get => _newCustomer;
        set
        {
            _newCustomer = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewCustomer)));
            AddCommand.RaiseCanExecuteChanged();
        }
    }

    private void Add()
    {
        Orders.Add($"ORD-{++_lastNumber}: {NewCustomer.Trim()}");
        NewCustomer = "";
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <TextBox x:Name="CustomerBox" Text="{Binding NewCustomer, UpdateSourceTrigger=PropertyChanged}" />
        <Button x:Name="AddButton" Content="Add order" Command="{Binding AddCommand}" />
        <ListBox ItemsSource="{Binding Orders}" />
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
        var model = new OrdersViewModel();
        DataContext = model;

        Loaded += (_, _) =>
        {
            Console.WriteLine($"Empty box: button enabled = {AddButton.IsEnabled}");
            CustomerBox.Text = "Anna";
            Console.WriteLine($"Typed name: button enabled = {AddButton.IsEnabled}");
            AddButton.Command.Execute(null);
            Console.WriteLine($"Added: {string.Join("; ", model.Orders)}");
            Console.WriteLine($"After adding: box \"{CustomerBox.Text}\", button enabled = {AddButton.IsEnabled}");
        };
    }
}
```

```text
Empty box: button enabled = False
Typed name: button enabled = True
Added: ORD-1001: Anna
After adding: box "", button enabled = False
```

- With an empty box `CanExecute` returned `false` and the button was disabled without a line in the window.
- Typing a name changed the property, the setter called `RaiseCanExecuteChanged`, and the button was enabled.
- The command added an order and cleared the name — the box updated through the binding and the button was disabled again.

The code-behind is needed only for the demonstration: it sets `DataContext` and imitates actions.

## Checking without a window

A view model is an ordinary class. It can run in a console program or a test ([module 18](../18-testing/basics.en.md)). A project with `UseWPF`, the files `RelayCommand.cs`, `OrdersViewModel.cs` and `Program.cs`:

`Program.cs`:

```csharp
using OrderDesk;

var model = new OrdersViewModel();
Console.WriteLine($"Can add with empty name: {model.AddCommand.CanExecute(null)}");

model.NewCustomer = "  Anna ";
model.AddCommand.Execute(null);

Console.WriteLine($"Orders: {string.Join("; ", model.Orders)}");
Console.WriteLine($"Name cleared: {model.NewCustomer.Length == 0}");
```

```text
Can add with empty name: False
Orders: ORD-1001: Anna
Name cleared: True
```

No window was created, yet the whole behaviour of the screen is checked.

## When to use

**Fits:** forms with state and rules, applications that will grow and be tested. **Overkill:** a small utility with two buttons, or behaviour of a control itself.

| Approach | Where logic lives | Testing |
|---|---|---|
| code-behind | in the window | through UI only |
| MVVM | in the view model | plain unit tests |
| MVP, MVC | a presenter or controller drives the view | tests with a fake view |

The boilerplate of `INotifyPropertyChanged` and commands can be generated by the CommunityToolkit.Mvvm library ([module 19](../19-application-architecture/basics.en.md)). The patterns are covered in the [software design](../../../software-design/modules/10-architectural-patterns/basics.en.md) track.

## Try it yourself

<details><summary>Remove <code>RaiseCanExecuteChanged</code> from the <code>NewCustomer</code> setter. What happens to the button?</summary>

It stays disabled: the button asked `CanExecute` once and does not know the condition changed.

</details>

<details><summary>Why is <code>AddCommand</code> a property and not a field?</summary>

Binding works with properties only.

</details>

## Beginner mistakes

- ❌ The view model touches elements (`window.CustomerBox`) → ✅ properties and commands only.
- ❌ Forgetting to report a changed condition → ✅ `RaiseCanExecuteChanged`.
- ❌ Creating a new command in a getter → ✅ one command for the lifetime of the object.

## Summary

- A view model holds the state and actions of a screen and knows nothing about elements.
- A command unites an action and its availability.
- A changed condition must be announced through `CanExecuteChanged`.
- Screen logic is checked without a window.

**Next:** the basic tools are in place. Why element properties behave "smarter" than ordinary ones — inherited, animated, set by styles — is explained in [07 · Dependency properties](../07-dependency-properties/basics.en.md).

## Related materials

- [Windows Forms: application architecture](../../../winforms/modules/14-application-architecture/basics.en.md)
- [Architectural patterns](../../../software-design/modules/10-architectural-patterns/basics.en.md)
- [The Command pattern](../../../software-design/modules/05-behavioral-patterns-1/basics.en.md)

## Sources

- [Commanding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview)
- [ICommand](https://learn.microsoft.com/en-us/dotnet/api/system.windows.input.icommand)
