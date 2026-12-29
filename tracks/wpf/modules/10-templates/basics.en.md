---
title: "Templates: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Templates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Controls and content](../04-controls-and-content/basics.en.md), [09 · Styles and triggers](../09-resources-styles-triggers/basics.en.md) · **Time:** ~1 h

## What this module is about

The designer asks for a rounded button in **OrderDesk**, and the order list must show a name and a total instead of `OrderDesk.Order` lines. A style changes property values only. The structure — what a control consists of on screen — is set by a **template**.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Two kinds of templates

WPF controls are **lookless**: a `Button` is behavior (click, command, focus), and its look comes from a theme template. It can be replaced entirely.

```mermaid
flowchart LR
    B["Button (behavior)"] -->|Template| CT["ControlTemplate:<br>how the control looks"]
    B -->|Content = Order| DT["DataTemplate:<br>how the data looks"]
```

| Template | Answers | Assigned to |
|---|---|---|
| `ControlTemplate` | how a control looks | `Control.Template` |
| `DataTemplate` | how a data object looks | `ContentTemplate`, `ItemTemplate` or a resource with `DataType` |

## ControlTemplate

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="Pill" TargetType="Button">
            <Border x:Name="Box" CornerRadius="12" Padding="{TemplateBinding Padding}"
                    Background="{TemplateBinding Background}">
                <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center" />
            </Border>
            <ControlTemplate.Triggers>
                <Trigger Property="IsEnabled" Value="False">
                    <Setter TargetName="Box" Property="Opacity" Value="0.4" />
                </Trigger>
            </ControlTemplate.Triggers>
        </ControlTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <Button x:Name="Save" Content="Save" Padding="8,2" Background="LightGreen"
                Template="{StaticResource Pill}" />
        <Button x:Name="Off" Content="Disabled" Template="{StaticResource Pill}" IsEnabled="False" />
    </StackPanel>
</Window>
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
        ContentRendered += (_, _) =>
        {
            foreach (var button in new[] { Save, Off })
            {
                var box = (Border)button.Template.FindName("Box", button);
                Console.WriteLine($"{button.Content,-9} root={VisualTreeHelper.GetChild(button, 0).GetType().Name}, " +
                                  $"background={box.Background}, padding={box.Padding}, opacity={box.Opacity}");
            }
        };
    }
}
```

```text
Save      root=Border, background=#FF90EE90, padding=8,2,8,2, opacity=1
Disabled  root=Border, background=#FFDDDDDD, padding=1,1,1,1, opacity=0.4
```

- `TemplateBinding` connects a property inside the template to a property of the control: the green background and the `8,2` padding set on `Save` reached the `Border`. Without it they would affect nothing.
- `ContentPresenter` is where `Content` goes. Without it the button would have no caption.
- The root of the button's visual tree is now our `Border`.
- The old effects (hover highlight, focus frame) disappeared together with the theme template. Everything needed is described again with triggers; here only `IsEnabled`.

## DataTemplate

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <DataTemplate DataType="{x:Type local:Order}">
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="{Binding Customer}" Width="80" />
                <TextBlock Text="{Binding Total, StringFormat=N2}" />
            </StackPanel>
        </DataTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <ItemsControl x:Name="List" />
        <ContentControl x:Name="Single" />
        <ContentControl x:Name="Unknown" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public record Order(string Customer, decimal Total);

public record Note(string Text);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        List.ItemsSource = new[] { new Order("Anna", 120m), new Order("Boris", 75.5m) };
        Single.Content = new Order("Vera", 10m);
        Unknown.Content = new Note("call back");
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"List:    {string.Join(" | ", Texts(List))}");
            Console.WriteLine($"Single:  {string.Join(" | ", Texts(Single))}");
            Console.WriteLine($"Unknown: {string.Join(" | ", Texts(Unknown))}");
        };
    }

    private static IEnumerable<string> Texts(DependencyObject root)
    {
        if (root is TextBlock text)
            yield return text.Text;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            foreach (var t in Texts(VisualTreeHelper.GetChild(root, i)))
                yield return t;
    }
}
```

```text
List:    Anna | 120.00 | Boris | 75.50
Single:  Vera | 10.00
Unknown: Note { Text = call back }
```

A template with `DataType` and no key is **implicit**: WPF applies it wherever an `Order` is shown — in the list and in the `ContentControl`. There is no template for `Note`, so the result of `ToString()` is shown. Inside the template the [`DataContext`](../05-data-binding/basics.en.md) is the object itself, and bindings start from it.

## When to use

| Task | Tool |
|---|---|
| another color or margin | [style](../09-resources-styles-triggers/basics.en.md) |
| another shape or structure of a control | `ControlTemplate` |
| show a data object | `DataTemplate` |
| own behavior and properties | [a custom control](../15-custom-controls/basics.en.md) |

## Try it yourself

<details><summary>Remove <code>ContentPresenter</code> from the button template. What changes?</summary>

The captions disappear: there is nowhere to show `Content`. Clicks work as before.

</details>

<details><summary>Add <code>x:Key="OrderRow"</code> to the <code>Order</code> template. What does the list show?</summary>

`Order { Customer = Anna, Total = 120 }` lines: the template is no longer implicit and must be assigned with `ItemTemplate="{StaticResource OrderRow}"`.

</details>

## Beginner mistakes

- ❌ Fixed colors in a template → ✅ `TemplateBinding`.
- ❌ A `ControlTemplate` just for a color → ✅ a style.
- ❌ Forgotten hover, focus and disabled states → ✅ a trigger for each.

## Summary

- A `ControlTemplate` sets a control's structure, a `DataTemplate` the look of data.
- `TemplateBinding` and `ContentPresenter` connect a template to its control.
- A keyless `DataTemplate` with `DataType` applies by itself.
- Replacing a template makes its visual states your job.

**Next:** lists of thousands of orders, sorting and filtering — [11 · Items and collections](../11-items-and-collections/basics.en.md).

## Related materials

- [04 · Controls and content](../04-controls-and-content/basics.en.md)

## Sources

- [Styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/styles-templates-overview)
- [Data templating overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/data-templating-overview)
