---
title: "Dependency properties: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Dependency properties: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Value precedence and inheritance

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style x:Key="Accent" TargetType="Button">
            <Setter Property="Width" Value="100" />
            <Style.Triggers>
                <Trigger Property="Tag" Value="urgent">
                    <Setter Property="Width" Value="200" />
                </Trigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <StackPanel x:Name="Root" TextElement.FontSize="20">
        <Button x:Name="PayButton" Style="{StaticResource Accent}" Content="Pay" />
        <TextBlock x:Name="Note" Text="inherited size" />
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
        Loaded += (_, _) =>
        {
            Show("style setter");
            PayButton.Tag = "urgent";
            Show("style trigger");
            PayButton.Width = 150;
            Show("local value");
            PayButton.SetCurrentValue(WidthProperty, 170.0);
            Show("SetCurrentValue");
            PayButton.ClearValue(WidthProperty);
            Show("ClearValue");

            var source = DependencyPropertyHelper.GetValueSource(Note, TextBlock.FontSizeProperty);
            Console.WriteLine($"TextBlock.FontSize = {Note.FontSize}, source = {source.BaseValueSource}");
        };
    }

    private void Show(string step)
    {
        var source = DependencyPropertyHelper.GetValueSource(PayButton, WidthProperty);
        Console.WriteLine($"{step,-16} Width = {PayButton.Width,-4} source = {source.BaseValueSource}, current = {source.IsCurrent}");
    }
}
```

```text
style setter     Width = 100  source = Style, current = False
style trigger    Width = 200  source = StyleTrigger, current = False
local value      Width = 150  source = Local, current = False
SetCurrentValue  Width = 170  source = Local, current = True
ClearValue       Width = 200  source = StyleTrigger, current = False
TextBlock.FontSize = 20, source = Inherited
```

- A local value (from code or an attribute) is stronger than a style and its triggers: after `Width = 150` the trigger no longer applies.
- `SetCurrentValue` changes the effective value without changing its source (`IsCurrent = True`): bindings and styles survive.
- `ClearValue` removes the local value, and the trigger returns.
- `TextElement.FontSize` is set on the panel and **inherited** by the text.

## Attached properties and the shared default value

An attached property of your own is declared with `RegisterAttached` and a `GetX`/`SetX` pair. With the `Inherits` flag it propagates down the tree.

`Audit.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public static class Audit
{
    public static readonly DependencyProperty ScreenProperty = DependencyProperty.RegisterAttached(
        "Screen", typeof(string), typeof(Audit),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.Inherits));

    public static string GetScreen(DependencyObject element) => (string)element.GetValue(ScreenProperty);

    public static void SetScreen(DependencyObject element, string value) => element.SetValue(ScreenProperty, value);
}

public class TagList : DependencyObject
{
    // Pitfall: the default value is one object shared by all instances
    public static readonly DependencyProperty TagsProperty = DependencyProperty.Register(
        nameof(Tags), typeof(List<string>), typeof(TagList), new PropertyMetadata(new List<string>()));

    public List<string> Tags => (List<string>)GetValue(TagsProperty);
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="Root" local:Audit.Screen="orders">
        <TextBox x:Name="CustomerBox" local:Audit.Screen="card" />
        <TextBox x:Name="CommentBox" />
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
            Console.WriteLine($"Customer box: {Audit.GetScreen(CustomerBox)}");
            Console.WriteLine($"Comment box: {Audit.GetScreen(CommentBox)}");

            var first = new TagList();
            var second = new TagList();
            first.Tags.Add("urgent");
            Console.WriteLine($"Second list: {string.Join(", ", second.Tags)}");
        };
    }
}
```

```text
Customer box: card
Comment box: orders
Second list: urgent
```

The second line shows inheritance: a box without its own value takes the panel's. The third is a pitfall: the default value is created **once** and shared by all objects, so an addition to the first list is visible in the second. Set a collection in the constructor: `SetValue(TagsProperty, new List<string>())`.

Attached properties are the basis of "behaviours": the callback receives the element and may subscribe to its events, adding behaviour from markup without inheritance.

## Best practices

- Use `SetCurrentValue` to change a value from inside a control.
- Register read-only properties with `RegisterReadOnly`.
- Set `AffectsMeasure` and `AffectsRender` flags instead of calling `InvalidateVisual` by hand.

## Common mistakes

- ❌ Assigning your own property from inside the control with the plain setter → ✅ that is a local value and it overrides styles.
- ❌ A mutable object as a default value → ✅ set it in the constructor.
- ❌ Expecting a style trigger to change a property with a local value → ✅ move the value into a style setter.

## Comparison with other tracks

The precedence resembles the CSS cascade: a local value is like the `style` attribute and a style like a stylesheet rule.

## Related materials

- [09 · Resources, styles, triggers](../09-resources-styles-triggers/basics.en.md)
- [15 · Custom controls](../15-custom-controls/advanced.en.md)

## Sources

- [Dependency property value precedence](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-value-precedence)
- [Attached properties overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/attached-properties-overview)
