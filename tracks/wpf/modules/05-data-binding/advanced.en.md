---
title: "Data binding: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Converters, fallback values and sources

A **converter** (`IValueConverter`) transforms a value on the way from source to target (`Convert`) and back (`ConvertBack`). The example below gathers the other binding tools and sends binding errors to the console.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <local:PaidToBrushConverter x:Key="PaidBrush" />
    </Window.Resources>
    <StackPanel Margin="12">
        <TextBlock x:Name="Status" Text="{Binding Number}" Foreground="{Binding Paid, Converter={StaticResource PaidBrush}}" />
        <TextBlock x:Name="Note" Text="{Binding Note, TargetNullValue=(no note)}" />
        <TextBlock x:Name="Wrong" Text="{Binding Custmer, FallbackValue=(unknown)}" />
        <TextBlock x:Name="Silent" Text="{Binding Custmer}" />
        <TextBlock x:Name="Date" Text="{Binding Created, StringFormat=d}" />
        <TextBlock x:Name="LocalDate" Text="{Binding Created, StringFormat=d, ConverterCulture=de-DE}" />
        <TextBlock x:Name="Multi">
            <TextBlock.Text>
                <MultiBinding StringFormat="{}{0} x {1}">
                    <Binding Path="Quantity" />
                    <Binding Path="Product" />
                </MultiBinding>
            </TextBlock.Text>
        </TextBlock>
        <TextBox x:Name="Source" Text="abc" />
        <TextBlock x:Name="FromElement" Text="{Binding Text.Length, ElementName=Source}" />
        <TextBlock x:Name="FromSelf" Width="200" Text="{Binding Width, RelativeSource={RelativeSource Self}}" />
        <TextBlock x:Name="FromAncestor" Text="{Binding Title, RelativeSource={RelativeSource AncestorType=Window}}" />
    </StackPanel>
</Window>
```

`PaidToBrushConverter.cs`:

```csharp
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace OrderDesk;

public class PaidToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Brushes.Green : Brushes.Red;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
```

`MainWindow.xaml.cs`:

```csharp
using System.Diagnostics;
using System.Windows;

namespace OrderDesk;

public record OrderCard(string Number, bool Paid, string? Note, DateTime Created, int Quantity, string Product);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        PresentationTraceSources.Refresh();
        PresentationTraceSources.DataBindingSource.Listeners.Add(new ConsoleTraceListener());
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;

        InitializeComponent();
        DataContext = new OrderCard("ORD-1001", true, null, new DateTime(2026, 12, 29), 2, "laptop");

        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"Status: {Status.Text}, brush {Status.Foreground}");
            Console.WriteLine($"Note: {Note.Text}");
            Console.WriteLine($"Wrong with fallback: {Wrong.Text}");
            Console.WriteLine($"Wrong without: \"{Silent.Text}\"");
            Console.WriteLine($"Date: {Date.Text}, de-DE: {LocalDate.Text}");
            Console.WriteLine($"Multi: {Multi.Text}");
            Console.WriteLine($"ElementName: {FromElement.Text}, Self: {FromSelf.Text}, Ancestor: {FromAncestor.Text}");
        };
    }
}
```

```text
System.Windows.Data Error: 40 : BindingExpression path error: 'Custmer' property not found on 'object' ''OrderCard' (HashCode=1994638871)'. BindingExpression:Path=Custmer; DataItem='OrderCard' (HashCode=1994638871); target element is 'TextBlock' (Name='Silent'); target property is 'Text' (type 'String')
Status: ORD-1001, brush #FF008000
Note: (no note)
Wrong with fallback: (unknown)
Wrong without: ""
Date: 12/29/2026, de-DE: 29.12.2026
Multi: 2 x laptop
ElementName: 3, Self: 200, Ancestor: Order desk
```

| Tool | When it applies |
|---|---|
| `TargetNullValue` | the path resolves, the value is `null` |
| `FallbackValue` | no value can be obtained (for example, no such property) |
| `ElementName` | the source is another element by name |
| `RelativeSource Self` | the source is the element itself |
| `RelativeSource AncestorType` | the nearest ancestor of a type |
| `Source={StaticResource …}` | an object from resources |
| `MultiBinding` | several sources with `StringFormat` or an `IMultiValueConverter` |

## Binding errors

A typo in a path (`Custmer`) throws nothing: the element stays empty and `System.Windows.Data Error: 40` appears in the debugger output window. Without a debugger there is nowhere to show it, so the example attaches a `ConsoleTraceListener`. For the binding with `FallbackValue` there is no message at the `Error` level: the fallback counts as handling the case. During development `d:DataContext="{d:DesignInstance local:OrderCard}"` helps: the editor suggests names and underlines typos.

## Culture and format

`StringFormat=d` gave `12/29/2026`: a binding uses the element's `Language`, `en-US` by default. `ConverterCulture=de-DE` changes the culture of one binding. For the whole application the UI culture is set once at startup:

```csharp
FrameworkElement.LanguageProperty.OverrideMetadata(
    typeof(FrameworkElement),
    new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
```

## When a binding disappears

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <TextBlock x:Name="CustomerText" Text="{Binding Customer}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Data;

namespace OrderDesk;

public class PlainOrder
{
    public string Customer { get; set; } = "Anna";
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var order = new PlainOrder();
        DataContext = order;

        ContentRendered += (_, _) =>
        {
            order.Customer = "Boris";
            Console.WriteLine($"Without INotifyPropertyChanged: model={order.Customer}, view={CustomerText.Text}");
            BindingOperations.GetBindingExpression(CustomerText, System.Windows.Controls.TextBlock.TextProperty).UpdateTarget();
            Console.WriteLine($"After UpdateTarget: view={CustomerText.Text}");

            CustomerText.Text = "Vera";
            Console.WriteLine($"Binding after local assignment: {BindingOperations.GetBinding(CustomerText, System.Windows.Controls.TextBlock.TextProperty)?.Path.Path ?? "removed"}");
        };
    }
}
```

```text
Without INotifyPropertyChanged: model=Boris, view=Anna
After UpdateTarget: view=Boris
Binding after local assignment: removed
```

Without `INotifyPropertyChanged` the UI learns of a change only when asked (`UpdateTarget`). The direct assignment `CustomerText.Text = "Vera"` **removed** the one-way binding: the local value replaced it. To set a value without breaking the binding use `SetCurrentValue`.

## Best practices

- Keep display logic needed by more than one window in the model, and converters small and stateless.
- Enable binding tracing in debug builds and treat errors 40 as defects.
- `Delay=300` on a search box, so that not every key press filters.

## Common mistakes

- ❌ Assigning a value to a bound property → ✅ change the source or use `SetCurrentValue`.
- ❌ A converter that throws → ✅ return `DependencyProperty.UnsetValue` or `Binding.DoNothing`.
- ❌ Expecting the Windows culture format → ✅ set `Language` or `ConverterCulture`.

## Comparison with other tracks

[RxJS](../../../rxjs/overview.en.md) and [Angular](../../../angular/overview.en.md) signals solve the same change propagation problem but describe the subscription in code.

## Related materials

- [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md)
- [12 · Validation](../12-validation/basics.en.md)

## Sources

- [Binding declarations](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/binding-declarations-overview)
- [IValueConverter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.ivalueconverter)
