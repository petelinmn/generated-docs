---
title: "XAML: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First application](../01-first-app/basics.en.md) · **Time:** ~1 h

## What this module is about

In the [first module](../01-first-app/basics.en.md) a window was described by a `.xaml` file without explaining its rules. This module shows how markup turns into objects: elements, attributes, nesting, namespaces and curly braces. Afterwards you can read unfamiliar markup and tell which C# code corresponds to it.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `App.xaml` with `StartupUri="MainWindow.xaml"`, `App.xaml.cs` is an empty class. Each example replaces the `MainWindow` files. Run with `dotnet run`.

## Markup describes objects

XAML is not a separate interface language but a way to write the creation of .NET objects as XML. Think of a packing list: it names items and their properties, and someone else assembles them. Here the assembler is the XAML loader.

| XAML | C# |
|---|---|
| element `<Button />` | `new Button()` |
| attribute `Width="80"` | `button.Width = 80` |
| attribute `Click="OnPay"` | `button.Click += OnPay` |
| nested element | adding to content or a collection |
| `x:Name="PayButton"` | a `PayButton` field in the window class |

```mermaid
flowchart TD
    W["Window"] --> S["StackPanel"]
    S --> T["TextBlock"]
    S --> B["Button"]
    B --> S2["StackPanel"]
    S2 --> C["CheckBox"]
    S2 --> T2["TextBlock"]
```

## Attributes, property elements and content

A simple value is written as an attribute. When the value is itself an object, a **property element** `<Button.Content>` is used. Most elements have a **content property**: whatever is nested without naming a property goes into it (`Content` of a button, `Children` of panels).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="400" Height="250">
    <StackPanel x:Name="Root" Margin="16,8" Background="WhiteSmoke">
        <TextBlock FontSize="18" FontWeight="Bold">
            Order
            ORD-1001
        </TextBlock>
        <Button>
            <Button.Content>
                <StackPanel Orientation="Horizontal">
                    <CheckBox />
                    <TextBlock Text="Paid" />
                </StackPanel>
            </Button.Content>
        </Button>
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Console.WriteLine($"Margin: {Root.Margin} ({Root.Margin.GetType().Name})");
        Console.WriteLine($"Background: {Root.Background} ({Root.Background.GetType().Name})");
        Dump(this, 0);
    }

    private static void Dump(object node, int depth)
    {
        string text = node is TextBlock t ? $" \"{t.Text}\"" : "";
        Console.WriteLine($"{new string(' ', depth * 2)}{node.GetType().Name}{text}");

        if (node is DependencyObject parent)
        {
            foreach (object child in LogicalTreeHelper.GetChildren(parent))
            {
                Dump(child, depth + 1);
            }
        }
    }
}
```

```text
Margin: 16,8,16,8 (Thickness)
Background: #FFF5F5F5 (SolidColorBrush)
MainWindow
  StackPanel
    TextBlock "Order ORD-1001"
      String
    Button
      StackPanel
        CheckBox
        TextBlock "Paid"
          String
```

What happened:

- The strings `"16,8"` and `"WhiteSmoke"` became `Thickness` and `SolidColorBrush` objects. A **type converter** does this: the loader sees the property type and converts the string. `"16,8"` means 16 left and right, 8 top and bottom.
- Line breaks inside `TextBlock` collapsed into one space, giving `Order ORD-1001`.
- The tree repeats the nesting of the markup. This is the **logical tree**: elements and their content.

## The same in C#

Everything written in markup can be written in code. `MainWindow.xaml` is an empty window with `Title="Order desk" Width="400" Height="250"`:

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

        var title = new TextBlock { Text = "Order ORD-1001", FontSize = 18, FontWeight = FontWeights.Bold };

        var root = new StackPanel { Margin = new Thickness(16, 8, 16, 8), Background = Brushes.WhiteSmoke };
        root.Children.Add(title);

        var pay = new Button { Content = "Pay" };
        Grid.SetRow(pay, 1); // attached property: stored on the button, defined by Grid
        root.Children.Add(pay);

        Content = root;
        Console.WriteLine($"Margin: {root.Margin}; Grid.Row on button: {Grid.GetRow(pay)}");
    }
}
```

```text
Margin: 16,8,16,8; Grid.Row on button: 1
```

`Grid.SetRow(pay, 1)` is an **attached property**. It is declared by `Grid`, while the value is stored on the button; in markup it is the attribute `Grid.Row="1"`. This is how a panel gets placement information from its children, although a button has no `Row` property. The parent here is a `StackPanel`, so the value is stored but has no effect.

## Namespaces and markup extensions

An element name has to be mapped to a .NET type. The `xmlns` declarations on the root do that. The `x:Class` attribute there names the code-behind class the markup becomes a part of:

| Declaration | What it provides |
|---|---|
| `xmlns="…/xaml/presentation"` | WPF elements: `Button`, `Grid` |
| `xmlns:x="…/winfx/2006/xaml"` | features of XAML itself: `x:Class`, `x:Name`, `x:Key` |
| `xmlns:local="clr-namespace:OrderDesk"` | the project's own classes |

A value in curly braces is a **markup extension**: not a string to convert but an object that computes the value.

| Extension | What it returns |
|---|---|
| `{StaticResource Key}` | a resource from a dictionary by key |
| `{x:Static local:Defaults.Title}` | the value of a static member |
| `{x:Null}` | `null` |
| `{Binding Path}` | a binding to an object property ([05](../05-data-binding/basics.en.md)) |

A **resource** is an object declared once with an `x:Key` and used by key anywhere below in the tree. A **binding** (`Binding`) copies a property value of a source object into an element property; the source is set through the element's `DataContext`.

`Order.cs`:

```csharp
namespace OrderDesk;

public class Order
{
    public string Number { get; set; } = "";
    public string Customer { get; set; } = "";
    public decimal Total { get; set; }
}
```

`Defaults.cs`:

```csharp
namespace OrderDesk;

public static class Defaults
{
    public static string Title => "Order desk";
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="{x:Static local:Defaults.Title}" Width="400" Height="250">
    <Window.Resources>
        <local:Order x:Key="SampleOrder" Number="ORD-1001" Customer="Anna" Total="99.90" />
        <SolidColorBrush x:Key="AccentBrush" Color="SteelBlue" />
    </Window.Resources>

    <StackPanel Margin="16" DataContext="{StaticResource SampleOrder}">
        <TextBlock x:Name="NumberText" Text="{Binding Number}" Foreground="{StaticResource AccentBrush}" />
        <TextBlock x:Name="CustomerText" Text="{Binding Path=Customer}" />
        <TextBlock x:Name="TotalText" Text="{Binding Total, StringFormat={}{0:F2} EUR}" />
        <TextBlock x:Name="BraceText" Text="{}{not an extension}" />
        <TextBox x:Name="SearchBox" Text="{x:Null}" />
        <TextBlock x:Name="EchoText" Text="{Binding Text, ElementName=SearchBox}" />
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
            SearchBox.Text = "laptop";
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Number: {NumberText.Text}");
            Console.WriteLine($"Customer: {CustomerText.Text}");
            Console.WriteLine($"Total: {TotalText.Text}");
            Console.WriteLine($"Braces: {BraceText.Text}");
            Console.WriteLine($"Echo: {EchoText.Text}");
            Console.WriteLine($"Same brush instance: {ReferenceEquals(NumberText.Foreground, FindResource("AccentBrush"))}");
        };
    }
}
```

```text
Title: Order desk
Number: ORD-1001
Customer: Anna
Total: 99.90 EUR
Braces: {not an extension}
Echo: laptop
Same brush instance: True
```

- The `Order` object was created by markup: the parameterless constructor was called, then properties were assigned.
- `{}` at the start of a string cancels reading the braces as an extension.
- Every reference to `AccentBrush` gets the same brush instance.
- `Total` is printed with a dot under any Windows regional settings: `StringFormat` in a binding uses the `en-US` culture by default (the element's `Language` property).
- `ElementName=SearchBox` binds to another element of the window.

## When to use

**XAML fits** everything known in advance: element placement, styles, templates, bindings. **Code is handier** when the number or kind of elements depends on runtime data, though even then templates ([module 10](../10-templates/basics.en.md)) usually help more than creating elements by hand.

| Approach | Plus | Minus |
|---|---|---|
| XAML | structure is visible, designer, build-time checks | some errors appear only at run time |
| C# | loops and conditions, type checking | the UI tree is hard to read |
| WinForms Designer | drag and drop | generated code, absolute coordinates |
| Razor ([Blazor](../../../blazor/overview.ru.md)) | markup mixed with C# | HTML, not .NET objects |

## Try it yourself

<details>
<summary>Change Margin="16,8" to Margin="4" in the first example. What does the first line print?</summary>

`Margin: 4,4,4,4 (Thickness)`: one number sets all four sides.

</details>

<details>
<summary>Remove {} before {not an extension}. What happens?</summary>

The build fails: the markup tries to find an extension named `not`.

</details>

## Beginner mistakes

- ❌ A forgotten `x:` in `Name` or `Key` → ✅ `x:Key` for resources, `x:Name` for access from code.
- ❌ Two elements directly inside `Window` → ✅ a window has one content; a panel is needed.
- ❌ The same color as a string in ten places → ✅ a keyed resource.

## Summary

- A XAML element is a .NET object, an attribute is a property or an event.
- Attribute strings are turned into the right type by converters; curly braces call markup extensions.
- An attached property is declared by one class and stored on another object.
- `xmlns` maps element names to .NET namespaces.

**Next:** how panels decide where each element goes and what size it gets — [03 · Layout](../03-layout/basics.en.md).

## Related materials

- [01 · First application](../01-first-app/basics.en.md)
- [Reflection in C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [XAML overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/)
- [XAML syntax in detail](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/xaml-syntax-in-detail)
- [Markup extensions and WPF XAML](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/markup-extensions-and-wpf-xaml)
