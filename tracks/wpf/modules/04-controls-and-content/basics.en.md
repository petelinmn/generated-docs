---
title: "Controls and content: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and content: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Layout](../03-layout/basics.en.md) · **Time:** ~1 h

## What this module is about

The panels of [module 03](../03-layout/basics.en.md) place elements but show nothing themselves. The **OrderDesk** order card consists of captions, fields, check boxes, lists and buttons. This module explains what a control is, what can be put inside it and how to read the value the user chose.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). Each example replaces the `MainWindow` files; run with `dotnet run`.

## The content model

A **control** is an element the user interacts with and whose look is defined by a template. The key difference of WPF from older libraries: a button is not "a button with text" but a frame for **any content**. It is like an envelope: you can put a sheet, a photo or another envelope inside.

```mermaid
flowchart TD
    C["Control"] --> CC["ContentControl: Content (1 object)"]
    C --> IC["ItemsControl: Items (many objects)"]
    CC --> B["Button, CheckBox, Label, Window"]
    CC --> H["GroupBox, Expander, TabItem: Header + Content"]
    IC --> L["ListBox, ComboBox, TabControl, Menu, DataGrid"]
```

What happens to content depends on its type: a UI element is shown as is, any other object is turned into text with `ToString()`. How to present an object nicely is explained by [data templates](../10-templates/basics.en.md).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <Button x:Name="TextButton" Content="Pay" />
        <Button x:Name="ObjectButton" />
        <Button x:Name="PanelButton">
            <StackPanel Orientation="Horizontal">
                <Ellipse Width="10" Height="10" Fill="Green" Margin="0,0,6,0" />
                <TextBlock Text="Ship" />
            </StackPanel>
        </Button>
        <TextBlock x:Name="Rich">Order <Bold>ORD-1001</Bold> is <Run Foreground="Green">paid</Run></TextBlock>
        <GroupBox Header="Delivery">
            <TextBlock Text="Courier" />
        </GroupBox>
        <Expander Header="History" x:Name="History">
            <TextBlock Text="Created yesterday" />
        </Expander>
    </StackPanel>
</Window>
```

`Order.cs`:

```csharp
namespace OrderDesk;

public class Order
{
    public string Number { get; set; } = "";
    public decimal Total { get; set; }
}
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ObjectButton.Content = new Order { Number = "ORD-1001", Total = 99.90m };

        ContentRendered += (_, _) =>
        {
            Show("TextButton", TextButton.Content);
            Show("ObjectButton", ObjectButton.Content);
            Show("PanelButton", PanelButton.Content);
            Console.WriteLine($"ObjectButton displays: {FindText(ObjectButton)}");
            Console.WriteLine($"Rich inlines: {string.Join(", ", Rich.Inlines.Select(i => i.GetType().Name))}");
            Console.WriteLine($"Expander expanded: {History.IsExpanded}");
        };
    }

    private static void Show(string name, object content) =>
        Console.WriteLine($"{name}.Content: {content.GetType().Name}");

    private static string? FindText(DependencyObject node)
    {
        if (node is TextBlock text)
        {
            return text.Text;
        }

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            if (FindText(VisualTreeHelper.GetChild(node, i)) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
```

```text
TextButton.Content: String
ObjectButton.Content: Order
PanelButton.Content: StackPanel
ObjectButton displays: OrderDesk.Order
Rich inlines: Run, Bold, Run, Run
Expander expanded: False
```

- Three buttons got three kinds of content: a string, an object and a panel with a circle and a caption.
- The `Order` object without a template is shown as the type name `OrderDesk.Order`. Such text in a UI is a sign of a forgotten `ToString` or template.
- `TextBlock` stores not a string but a list of **inlines**: plain text is a `Run`, bold is `Bold`. That is why a part of a phrase can be styled separately.
- `GroupBox` and `Expander` have two contents: the `Header` and the `Content` body. An `Expander` is collapsed by default.

## Input and selection

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="420">
    <StackPanel Margin="12">
        <CheckBox x:Name="GiftBox" Content="_Gift wrap" />
        <CheckBox x:Name="MixedBox" Content="All lines" IsThreeState="True" IsChecked="{x:Null}" />
        <RadioButton x:Name="Courier" GroupName="delivery" Content="Courier" IsChecked="True" />
        <RadioButton x:Name="Pickup" GroupName="delivery" Content="Pickup" />
        <ComboBox x:Name="StatusBox" SelectedValuePath="Tag">
            <ComboBoxItem Content="New order" Tag="new" />
            <ComboBoxItem Content="Paid order" Tag="paid" />
        </ComboBox>
        <Slider x:Name="Quantity" Minimum="1" Maximum="10" TickFrequency="1" IsSnapToTickEnabled="True" />
        <DatePicker x:Name="ShipDate" />
        <TextBox x:Name="Comment" MaxLength="10" CharacterCasing="Upper" />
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
        Loaded += (_, _) =>
        {
            Console.WriteLine($"Gift: {GiftBox.IsChecked}, mixed: {MixedBox.IsChecked?.ToString() ?? "null"}");
            Pickup.IsChecked = true;
            Console.WriteLine($"Courier: {Courier.IsChecked}, Pickup: {Pickup.IsChecked}");
            Console.WriteLine($"Status before: {StatusBox.SelectedIndex}, {StatusBox.SelectedValue ?? "null"}");
            StatusBox.SelectedValue = "paid";
            Console.WriteLine($"Status after: {StatusBox.SelectedIndex}, {StatusBox.SelectedValue}");
            Quantity.Value = 25;
            Console.WriteLine($"Quantity: {Quantity.Value}");
            Console.WriteLine($"Ship date: {ShipDate.SelectedDate?.ToString() ?? "null"}");
            Comment.Text = "leave at the door";
            Console.WriteLine($"Comment from code: {Comment.Text}");
        };
    }
}
```

```text
Gift: False, mixed: null
Courier: False, Pickup: True
Status before: -1, null
Status after: 1, paid
Quantity: 10
Ship date: null
Comment from code: leave at the door
```

- `IsChecked` has type `bool?`: a check box with `IsThreeState` has a third state `null` ("partially").
- `RadioButton`s with the same `GroupName` exclude each other: choosing "Pickup" unchecked "Courier".
- With no selection `SelectedIndex` is −1. `SelectedValuePath="Tag"` says which property of an item is its value: the user sees "Paid order", the program gets `paid`.
- A `Slider` does not go beyond `Maximum`: 25 was assigned, 10 came out.
- `MaxLength` and `CharacterCasing` apply **only to user input**: code wrote the whole lowercase string. Data limits are checked separately ([module 12](../12-validation/basics.en.md)).
- The `_` in `Content="_Gift wrap"` defines an access key: <kbd>Alt</kbd>+<kbd>G</kbd> toggles the box.

## When to use

| Task | Control | Instead of |
|---|---|---|
| yes/no | `CheckBox` | — |
| one of 2–5 options | `RadioButton` | `ComboBox` hides the options |
| one of many | `ComboBox` | `ListBox` when the list must be visible |
| a table of records | `DataGrid` | `ListView` with `GridView` for read-only |
| a number in a range | `Slider` | `TextBox` with validation for an exact value |
| just show text | `TextBlock` | `Label` when an access key for a field is needed |

The standard set has no numeric input or autocomplete box: they are built from `TextBox` or taken from third-party libraries. The same controls in WinForms cannot take arbitrary content.

## Try it yourself

<details><summary>Add a <code>ToString</code> override to <code>Order</code> returning <code>Number</code>. What will the button show?</summary>

`ORD-1001`: an object that is not an element is shown as the result of `ToString()`.

</details>

<details><summary>Remove <code>GroupName</code> and put the radio buttons into different panels. What changes?</summary>

They stop excluding each other: without `GroupName` the group is formed by buttons with a common parent.

</details>

## Beginner mistakes

- ❌ Looking for a `Text` property on a button → ✅ `Content`.
- ❌ Writing `if (CheckBox.IsChecked)` → ✅ `IsChecked == true`: the type is `bool?`.
- ❌ Relying on `MaxLength` as data validation → ✅ check the value in code.

## Summary

- `ContentControl` holds one object of any type, `ItemsControl` a set.
- An object that is not an element is shown through `ToString()` unless a template exists.
- The choice is read through `IsChecked`, `SelectedItem`, `SelectedValue`, `Value`, `Text`.
- Input box limits do not protect a value written by code.

**Next:** copying values between controls and objects by hand is tedious and fragile. [05 · Data binding](../05-data-binding/basics.en.md) does it for you.

## Related materials

- [Windows Forms: controls and events](../../../winforms/modules/02-controls-and-events/basics.en.md)
- [Blazor: forms](../../../blazor/overview.en.md)
- [UI in Unity](../../../unity/modules/06-ui/basics.en.md)

## Sources

- [WPF content model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/wpf-content-model)
- [Controls](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/)
- [TextBox.MaxLength](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.textbox.maxlength)
