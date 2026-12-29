---
title: "Templates: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Templates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Choosing a template

When the look depends on a value rather than a type, write a `DataTemplateSelector`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <DataTemplate x:Key="Normal">
            <TextBlock Text="{Binding Customer}" />
        </DataTemplate>
        <DataTemplate x:Key="Big">
            <TextBlock Text="{Binding Customer, StringFormat=VIP: {0}}" FontWeight="Bold" />
        </DataTemplate>
        <local:TotalTemplateSelector x:Key="ByTotal" Normal="{StaticResource Normal}" Big="{StaticResource Big}" />
    </Window.Resources>
    <ItemsControl x:Name="List" ItemTemplateSelector="{StaticResource ByTotal}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public record Order(string Customer, decimal Total);

public class TotalTemplateSelector : DataTemplateSelector
{
    public DataTemplate? Normal { get; set; }
    public DataTemplate? Big { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container) =>
        item is Order { Total: > 1000 } ? Big : Normal;
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        List.ItemsSource = new[] { new Order("Anna", 120m), new Order("Boris", 5000m) };
        ContentRendered += (_, _) =>
        {
            foreach (var order in List.Items)
            {
                var presenter = (ContentPresenter)List.ItemContainerGenerator.ContainerFromItem(order);
                var text = (TextBlock)VisualTreeHelper.GetChild(presenter, 0);
                Console.WriteLine($"{text.Text} ({text.FontWeight})");
            }
        };
    }
}
```

```text
Anna (Normal)
VIP: Boris (Bold)
```

The selector is called when the object's view is created. If the total changes later, the template is not re-selected: for changing values use a `DataTrigger` inside one template.

## Named parts

Some controls look up pieces of the template by `PART_…` names and drive them from code. `TextBox` puts its text into `PART_ContentHost`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="NoHost" TargetType="TextBox">
            <Border BorderBrush="Gray" BorderThickness="1" />
        </ControlTemplate>
        <ControlTemplate x:Key="WithHost" TargetType="TextBox">
            <Border BorderBrush="Gray" BorderThickness="1">
                <ScrollViewer x:Name="PART_ContentHost" />
            </Border>
        </ControlTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <TextBox x:Name="Broken" Text="Anna" Height="24" Template="{StaticResource NoHost}" />
        <TextBox x:Name="Fixed" Text="Anna" Height="24" Template="{StaticResource WithHost}" />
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
            foreach (var box in new[] { Broken, Fixed })
            {
                var host = box.Template.FindName("PART_ContentHost", box) as ScrollViewer;
                Console.WriteLine($"{box.Name,-7} Text={box.Text}, content host: {host?.Content?.GetType().Name ?? "none"}");
            }
        };
    }
}
```

```text
Broken  Text=Anna, content host: none
Fixed   Text=Anna, content host: TextBoxView
```

The first box is empty on screen although `Text` is `Anna`, and there is no error. Before replacing a template check which parts and states the control expects: they are listed on the control's "styles and templates" documentation page. `FindName` searches the template's namescope, so a plain `this.Box` does not work.

## Visual states

Instead of triggers a template can describe **visual states** (`VisualStateManager`): the control itself goes to `Normal`, `MouseOver`, `Pressed`, `Disabled`, and the template defines an animation for each.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="Stateful" TargetType="Button">
            <Border x:Name="Box" Background="LightGray">
                <VisualStateManager.VisualStateGroups>
                    <VisualStateGroup x:Name="CommonStates">
                        <VisualState x:Name="Normal" />
                        <VisualState x:Name="Disabled">
                            <Storyboard>
                                <DoubleAnimation Storyboard.TargetName="Box" Storyboard.TargetProperty="Opacity"
                                                 To="0.3" Duration="0" />
                            </Storyboard>
                        </VisualState>
                    </VisualStateGroup>
                </VisualStateManager.VisualStateGroups>
                <ContentPresenter />
            </Border>
        </ControlTemplate>
    </Window.Resources>
    <Button x:Name="Save" Content="Save" Template="{StaticResource Stateful}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var box = (Border)Save.Template.FindName("Box", Save);
            Console.WriteLine($"Enabled:  opacity={box.Opacity}");
            Save.IsEnabled = false;
            await Task.Delay(300);
            Console.WriteLine($"Disabled: opacity={box.Opacity}");
        };
    }
}
```

```text
Enabled:  opacity=1
Disabled: opacity=0.30000000000000004
```

Disabling the button moved it to the `Disabled` state, and the animation lowered the opacity (`0.3` with `double` rounding). Triggers are simpler for instant changes; states are better for animated transitions and design tools.

## Best practices

- Start from a copy of the theme template, not from an empty one.
- Keep `PART_` names and all states.
- Keep data templates close to what they show, shared ones in dictionaries.

## Common mistakes

- ❌ A `TextBox` template without `PART_ContentHost`.
- ❌ A selector for a value that changes.
- ❌ A template `x:Name` used from window code-behind.

## Comparison with other tracks

A `DataTemplate` solves the same task as a list row component in [React](../../../react/overview.en.md); a `ControlTemplate` is close to headless components, where behavior is separated from markup.

## Related materials

- [15 · Custom controls](../15-custom-controls/advanced.en.md)

## Sources

- [TextBox styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/textbox-styles-and-templates)
- [DataTemplateSelector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.datatemplateselector)
- [VisualStateManager](https://learn.microsoft.com/en-us/dotnet/api/system.windows.visualstatemanager)
