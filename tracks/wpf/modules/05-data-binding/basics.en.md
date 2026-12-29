---
title: "Data binding: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Controls and content](../04-controls-and-content/basics.en.md), [events in C#](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md) · **Time:** ~1.5 h

## What this module is about

In [module 04](../04-controls-and-content/basics.en.md) values were read and written one by one: `CustomerBox.Text`, `Quantity.Value`. The **OrderDesk** order card has dozens of such fields, and every change of an order would have to be copied into the UI by hand. **Data binding** does it for you. After this module you can connect a form to an object and understand why the screen sometimes "does not update".

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). Each example replaces the `MainWindow` files.

## Source and target

A binding connects a property of an ordinary object (the **source**) with a property of an element (the **target**). It is like a subscription: the element does not keep asking "has it changed?", it gets a notification.

```mermaid
flowchart LR
    M["OrderViewModel.Customer"] -->|PropertyChanged| B["Binding"]
    B --> T["TextBox.Text"]
    T -->|"UpdateSourceTrigger"| B
    B --> M
```

The default source is the element's `DataContext`. It is **inherited down the tree**: set it on the window and all nested elements look for properties in that object. To report changes the object implements `INotifyPropertyChanged`: one event carrying the name of the changed property.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <TextBox x:Name="CustomerBox" Text="{Binding Customer, UpdateSourceTrigger=PropertyChanged}" />
        <TextBox x:Name="TotalBox" Text="{Binding Total}" />
        <TextBlock x:Name="SummaryText" Text="{Binding Summary}" />
    </StackPanel>
</Window>
```

`OrderViewModel.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class OrderViewModel : INotifyPropertyChanged
{
    private string _customer = "Anna";
    private decimal _total = 100m;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Customer
    {
        get => _customer;
        set
        {
            if (Set(ref _customer, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public decimal Total
    {
        get => _total;
        set
        {
            if (Set(ref _total, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public string Summary => FormattableString.Invariant($"{Customer}: {Total:F2} EUR");

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        Notify(name);
        return true;
    }

    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly OrderViewModel _order = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _order;

        Loaded += (_, _) =>
        {
            Show("start");

            _order.Total = 250m; // object -> UI
            Show("set in code");

            CustomerBox.Text = "Boris"; // UI -> object at once
            Show("typed customer");

            TotalBox.Text = "300"; // TextBox.Text updates the source on LostFocus
            Show("typed total");

            TotalBox.GetBindingExpression(TextBox.TextProperty).UpdateSource();
            Show("UpdateSource");
        };
    }

    private void Show(string step) =>
        Console.WriteLine($"{step,-15} box: {CustomerBox.Text}/{TotalBox.Text,-4} model: {_order.Summary,-18} label: {SummaryText.Text}");
}
```

```text
start           box: Anna/100  model: Anna: 100.00 EUR   label: Anna: 100.00 EUR
set in code     box: Anna/250  model: Anna: 250.00 EUR   label: Anna: 250.00 EUR
typed customer  box: Boris/250  model: Boris: 250.00 EUR  label: Boris: 250.00 EUR
typed total     box: Boris/300  model: Boris: 250.00 EUR  label: Boris: 250.00 EUR
UpdateSource    box: Boris/300  model: Boris: 300.00 EUR  label: Boris: 300.00 EUR
```

Line by line:
- `start` — after loading, the boxes and the caption show the object's values.
- `set in code` — the object changed and the box updated by itself: `PropertyChanged` fired.
- `typed customer` — the box wrote to the object at once because of `UpdateSourceTrigger=PropertyChanged`.
- `typed total` — the box already has `300` while the model has `250`: the default for `TextBox.Text` is `LostFocus`, the source updates when the box loses focus.
- `UpdateSource` — writing to the source was triggered by hand.

`Summary` is a computed property without a setter, so the setters of `Customer` and `Total` report its change. A forgotten notification of this kind is the most common reason for "the screen does not update".

## Binding modes

| `Mode` | Direction | Example |
|---|---|---|
| `OneTime` | once from the source | a number that never changes |
| `OneWay` | source → target | a caption |
| `TwoWay` | both ways | an input box |
| `OneWayToSource` | target → source | pass a value of an element to the model |

Without `Mode` the default of the property itself applies: `TwoWay` for `TextBox.Text` and `CheckBox.IsChecked`, `OneWay` for `TextBlock.Text`.

## Lists

A property notification does not help when the **content** of a collection changes: the reference to the list stays the same. That is what `ObservableCollection<T>` is for: it reports additions and removals (`INotifyCollectionChanged`).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <ListBox x:Name="PlainList" ItemsSource="{Binding Plain}" />
        <ListBox x:Name="LiveList" ItemsSource="{Binding Live}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Collections.ObjectModel;
using System.Windows;

namespace OrderDesk;

public class OrdersViewModel
{
    public List<string> Plain { get; } = ["ORD-1001"];
    public ObservableCollection<string> Live { get; } = ["ORD-1001"];
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var model = new OrdersViewModel();
        DataContext = model;

        ContentRendered += (_, _) =>
        {
            model.Plain.Add("ORD-1002");
            model.Live.Add("ORD-1002");
            UpdateLayout();
            Console.WriteLine($"List<T>: {model.Plain.Count} in model, rows shown: {Containers(PlainList)}");
            Console.WriteLine($"ObservableCollection<T>: {model.Live.Count} in model, rows shown: {Containers(LiveList)}");
        };
    }

    private static int Containers(System.Windows.Controls.ListBox list) =>
        Enumerable.Range(0, 2).Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);
}
```

```text
List<T>: 2 in model, rows shown: 1
ObservableCollection<T>: 2 in model, rows shown: 2
```

Both collections hold two orders, yet the list bound to `List<T>` shows only the first one.

## When to use

Binding is for every place where the UI reflects the state of an object: forms, lists, button availability. Code-behind stays appropriate for the behaviour of the UI itself: focus, animation, scrolling to a row.

| Approach | Plus | Minus |
|---|---|---|
| binding | automatic sync, the model knows nothing of the UI | path errors raise no exception |
| assignment in code | every step is visible | easy to forget an update |
| [Blazor](../../../blazor/modules/03-data-binding-and-events/basics.en.md) `@bind` | the same on the web | component re-rendering instead of a property subscription |

## Try it yourself

<details><summary>Remove <code>Notify(nameof(Summary))</code> from the <code>Total</code> setter. What changes in the output?</summary>

The model computes the new total while the `label` keeps showing the old one until `Customer` changes.

</details>

<details><summary>Replace the collection of <code>LiveList</code> with another <code>ObservableCollection</code>. Will the UI update?</summary>

Only if the property reports the replacement through `PropertyChanged`. A collection reports its items, not that it was swapped itself.

</details>

## Beginner mistakes

- ❌ Plain fields instead of properties → ✅ binding works with properties only.
- ❌ Expecting updates from `List<T>` → ✅ `ObservableCollection<T>`.
- ❌ Forgetting to notify for a computed property → ✅ report it from every setter it depends on.

## Summary

- `Binding` connects an element property with a path in `DataContext`.
- Source changes arrive through `INotifyPropertyChanged` and `INotifyCollectionChanged`.
- `Mode` sets the direction, `UpdateSourceTrigger` the moment of writing to the source.
- `TextBox.Text` writes to the source on focus loss by default.

**Next:** the data is bound, but button clicks are still handled in code-behind. Moving them out too — [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md).

## Related materials

- [Windows Forms: data binding](../../../winforms/modules/06-data-binding/basics.en.md)
- [Events in C#](../../../csharp/modules/09-delegates-events-lambdas/basics.en.md)
- [Collections in C#](../../../csharp/modules/06a-collections-catalog/basics.en.md)

## Sources

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/)
- [INotifyPropertyChanged](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged)
