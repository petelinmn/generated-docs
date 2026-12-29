---
title: "XAML: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples use the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Events during markup loading

The loader creates objects in order and assigns properties as it reads. An event may fire while later elements do not exist yet.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <StackPanel>
        <Slider x:Name="DiscountSlider" Minimum="5" Maximum="50" ValueChanged="OnDiscountChanged" />
        <TextBlock x:Name="DiscountText" Foreground="#FF4682B4" />
        <TextBlock x:Name="HintText" Foreground="#FF4682B4" Text="Discount in percent" />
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
        Console.WriteLine("Window loaded");
    }

    private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        DiscountText.Text = $"{e.NewValue:F0}%";
}
```

The window does not open: the application crashes with a `NullReferenceException` in `OnDiscountChanged`, wrapped in a `TargetInvocationException`. `Minimum="5"` raised `Value` from 0 to 5, which raised `ValueChanged`, while the `DiscountText` field is still `null`: that element is declared later. The same happens with `CheckBox IsChecked="True"` and `Checked`, `TextBox Text="…"` and `TextChanged`.

Solutions: declare the dependent element earlier; check the field for `null` and set the initial state after `InitializeComponent`; replace the handler with a binding ([module 05](../05-data-binding/basics.en.md)).

## Resources: StaticResource and DynamicResource

`StaticResource` looks the resource up once during loading, so it must be declared **before** use. `DynamicResource` remembers the key and looks it up at run time, again when the dictionary changes. The experiment below checks this and also shows loading XAML from a string.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" Width="300" Height="200">
    <Window.Resources>
        <SolidColorBrush x:Key="Shared" Color="Red" />
        <SolidColorBrush x:Key="Fresh" x:Shared="False" Color="Red" />
    </Window.Resources>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private const string Ns =
        "xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
        "xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'";

    public MainWindow()
    {
        InitializeComponent();

        var button = (Button)XamlReader.Parse($"<Button {Ns} Content='Pay' Width='80' />");
        Console.WriteLine($"Parsed: {button.GetType().Name} {button.Content} {button.Width}");

        Try("forward StaticResource",
            $"<StackPanel {Ns}><Border Background='{{StaticResource Accent}}'/>" +
            "<StackPanel.Resources><SolidColorBrush x:Key='Accent' Color='Red'/></StackPanel.Resources></StackPanel>");
        Try("forward DynamicResource",
            $"<StackPanel {Ns}><Border Background='{{DynamicResource Accent}}'/>" +
            "<StackPanel.Resources><SolidColorBrush x:Key='Accent' Color='Red'/></StackPanel.Resources></StackPanel>");
        Try("event handler in loose XAML", $"<Button {Ns} Click='OnClick' />");
        Try("unknown property", $"<Button {Ns} Colour='Red' />");
        Try("bad value", $"<Button {Ns} Width='wide' />");

        Console.WriteLine($"Shared: {ReferenceEquals(FindResource("Shared"), FindResource("Shared"))}");
        Console.WriteLine($"x:Shared=False: {ReferenceEquals(FindResource("Fresh"), FindResource("Fresh"))}");


        Console.WriteLine(XamlWriter.Save(button));
    }

    private static void Try(string name, string xaml)
    {
        try
        {
            object result = XamlReader.Parse(xaml);
            string extra = result is StackPanel { Children: [Border b] } ? $", background = {b.Background}" : "";
            Console.WriteLine($"{name}: ok{extra}");
        }
        catch (XamlParseException ex)
        {
            Console.WriteLine($"{name}: XamlParseException, {ex.InnerException?.GetType().Name ?? "no inner"}");
        }
    }
}
```

```text
Parsed: Button Pay 80
forward StaticResource: XamlParseException, Exception
forward DynamicResource: ok, background = #FFFF0000
event handler in loose XAML: XamlParseException, ArgumentException
unknown property: XamlParseException, XamlObjectWriterException
bad value: XamlParseException, FormatException
Shared: True
x:Shared=False: False
<Button Width="80" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">Pay</Button>
```

- XAML without `x:Class` can be loaded with `XamlReader.Parse`; event handlers cannot be specified in it.
- All loading errors arrive as `XamlParseException`; the cause is in the inner exception.
- A resource is shared by default; `x:Shared="False"` creates a new object on each access and works only in compiled dictionaries.
- `XamlWriter.Save` serializes an object back to XAML, but bindings and handlers are not fully preserved.

> ⚠️ Never load XAML from an untrusted source: markup creates arbitrary types and can call methods through `ObjectDataProvider`, which means executing code.

## Build errors and run-time errors

| Mistake in markup | When it shows |
|---|---|
| `<Button Colour="Red" />` | build: `MC3072`, no such property |
| `<Button/><Button/>` directly in `Window` | build: `MC3089` |
| `<Button Width="wide" />` | the build passes, `XamlParseException` at run time |
| a typo in a binding path | no exception: a message in the debugger output window |

So a successful build does not guarantee that a window opens: open each window at least once, preferably from a test.

## Your own type converter and markup extension

A type converter lets you set your own type from a string; a markup extension computes a value.

`Money.cs`:

```csharp
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;

namespace OrderDesk;

[TypeConverter(typeof(MoneyConverter))]
public record Money(decimal Amount, string Currency);

/// <summary>Lets XAML set a Money property from a string such as "99.90 EUR".</summary>
public class MoneyConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is not string text)
        {
            return base.ConvertFrom(context, culture, value);
        }

        string[] parts = text.Split(' ', 2);
        return new Money(decimal.Parse(parts[0], CultureInfo.InvariantCulture), parts[1]);
    }
}

public class Order
{
    public Money? Total { get; set; }
}

/// <summary>{local:Today Format=yyyy} puts the formatted current date into a property.</summary>
[MarkupExtensionReturnType(typeof(string))]
public class TodayExtension : MarkupExtension
{
    public string Format { get; set; } = "d";

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var target = (IProvideValueTarget?)serviceProvider.GetService(typeof(IProvideValueTarget));
        Console.WriteLine($"ProvideValue for {target?.TargetObject.GetType().Name}");
        return new DateTime(2026, 12, 29).ToString(Format, CultureInfo.InvariantCulture);
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        xmlns:sys="clr-namespace:System;assembly=System.Runtime"
        Title="Order desk" Width="400" Height="300">
    <Window.Resources>
        <local:Order x:Key="Sample" Total="99.90 EUR" />
        <x:Array x:Key="Statuses" Type="{x:Type sys:String}">
            <sys:String>New</sys:String>
            <sys:String>Paid</sys:String>
        </x:Array>
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="Year" Text="{local:Today Format=yyyy}" />
        <ComboBox x:Name="StatusBox" ItemsSource="{StaticResource Statuses}" />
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
        var order = (Order)Resources["Sample"];
        Console.WriteLine($"Total: {order.Total}");
        Console.WriteLine($"Year: {Year.Text}");
        Console.WriteLine($"Statuses: {string.Join(", ", StatusBox.Items.Cast<string>())}");
    }
}
```

```text
ProvideValue for TextBlock
Total: Money { Amount = 99.90, Currency = EUR }
Year: 2026
Statuses: New, Paid
```

`ProvideValue` is called during loading and receives the target object through `serviceProvider`. The `Extension` suffix is omitted in markup. `x:Array` creates an array, and `String` comes from the namespace declared with `assembly=System.Runtime`.

## Logical and visual trees

Markup describes the logical tree. For rendering, a control expands into a **visual tree** according to its template ([module 10](../10-templates/basics.en.md)).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <Button x:Name="PayButton" Content="Pay" Width="100" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Initialized += (_, _) => Console.WriteLine("Initialized raised after the constructor subscribed");
        Console.WriteLine($"IsInitialized in ctor: {IsInitialized}");
        Dump("before layout", PayButton, 0);
        ContentRendered += (_, _) => Dump("after layout", PayButton, 0);
    }

    private static void Dump(string title, DependencyObject node, int depth)
    {
        if (depth == 0)
        {
            Console.WriteLine($"--- {title}: logical children of the button = " +
                string.Join(", ", LogicalTreeHelper.GetChildren(node).Cast<object>().Select(c => c.GetType().Name)));
        }

        Console.WriteLine($"{new string(' ', depth * 2)}{node.GetType().Name}");
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            Dump(title, VisualTreeHelper.GetChild(node, i), depth + 1);
        }
    }
}
```

```text
IsInitialized in ctor: True
--- before layout: logical children of the button = String
Button
--- after layout: logical children of the button = String
Button
  Border
    ContentPresenter
      TextBlock
```

Before layout the button has no visual children: the template is not applied yet. Subscribing to `Initialized` in the constructor after `InitializeComponent` is too late — the event has already happened, so its line is missing from the output.

## Best practices

- `x:Name` only for elements that code or markup needs to access.
- Repeated values go to resources; application-wide ones to `App.xaml` or a separate dictionary.
- `StaticResource` by default, `DynamicResource` only when a resource changes at run time.

## Common mistakes

- ❌ Touching in a handler an element declared later → ✅ set the initial state after `InitializeComponent`.
- ❌ Expecting an exception for a typo in a binding → ✅ read the debugger output window.
- ❌ `XamlReader` for a user-supplied file → ✅ a data format (JSON) and predefined templates.

## Comparison with other tracks

Like JSX in [React](../../../react/overview.en.md), XAML describes a tree but does not replace code: it is a notation for objects. In [Unity](../../../unity/modules/06-ui/basics.en.md) UI Toolkit uses a similar XML markup, UXML.

## Related materials

- [03 · Layout](../03-layout/advanced.en.md)
- [01 · First application](../01-first-app/advanced.en.md)

## Sources

- [Object lifetime events](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/object-lifetime-events)
- [Trees in WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/trees-in-wpf)
- [XAML security considerations](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/security-considerations)
