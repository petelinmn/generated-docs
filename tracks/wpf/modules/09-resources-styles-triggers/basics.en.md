---
title: "Resources, styles, triggers: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Resources, styles, triggers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · XAML](../02-xaml/basics.en.md), [07 · Dependency properties](../07-dependency-properties/basics.en.md) · **Time:** ~1 h

## What this module is about

In the **OrderDesk** order window twenty buttons must look alike, the "Save" button must stand out and an overdue unpaid order must turn red. Setting this with attributes on each element repeats the same thing twenty times. A **style** describes a set of values once, a **trigger** changes them on a condition.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## A style

A style is a [resource](../02-xaml/basics.en.md) with a set of **setters** (`Setter`: a property and a value). `TargetType` names the element type. Like a style in a word processor: change "Heading 1" and every heading changes.

| Declaration | Applies to |
|---|---|
| without `x:Key` (**implicit** style) | all elements of **exactly this** type in scope |
| with `x:Key` | only those referring to it: `Style="{StaticResource Primary}"` |

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style TargetType="Button">
            <Setter Property="Margin" Value="4" />
            <Setter Property="MinWidth" Value="100" />
        </Style>
        <Style x:Key="Primary" TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
        <Style x:Key="Lonely" TargetType="Button">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
    </Window.Resources>
    <StackPanel>
        <Button x:Name="Plain" Content="Cancel" />
        <Button x:Name="Save" Content="Save" Style="{StaticResource Primary}" />
        <Button x:Name="NoBase" Content="Delete" Style="{StaticResource Lonely}" />
        <ToggleButton x:Name="Toggle" Content="Pin" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls.Primitives;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            foreach (ButtonBase button in new ButtonBase[] { Plain, Save, NoBase, Toggle })
            {
                Console.WriteLine($"{button.Name,-7} MinWidth={button.MinWidth,-4} Margin={button.Margin.Left,-2} {button.FontWeight}");
            }
        };
    }
}
```

```text
Plain   MinWidth=100  Margin=4  Normal
Save    MinWidth=100  Margin=4  Bold
NoBase  MinWidth=0    Margin=0  Bold
Toggle  MinWidth=0    Margin=0  Normal
```

- `Plain` got the implicit style.
- `Save` got `Primary`, which inherits from the implicit one through `BasedOn`: both margins and bold font.
- `NoBase` uses a style without `BasedOn`: it **replaces** the implicit one entirely, the margins are gone.
- `ToggleButton` did not get the implicit button style although it is a button too: the type must match exactly.

## Triggers

A **trigger** is a set of setters active while a condition holds. A `Trigger` looks at a property of the element itself (`IsMouseOver`), a `DataTrigger` at data through a binding, `Multi…` requires several conditions at once. Nothing has to be undone: when the condition disappears the value returns.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style x:Key="Status" TargetType="TextBlock">
            <Setter Property="Foreground" Value="Black" />
            <Style.Triggers>
                <DataTrigger Binding="{Binding Paid}" Value="True">
                    <Setter Property="Foreground" Value="Green" />
                </DataTrigger>
                <MultiDataTrigger>
                    <MultiDataTrigger.Conditions>
                        <Condition Binding="{Binding Paid}" Value="False" />
                        <Condition Binding="{Binding Overdue}" Value="True" />
                    </MultiDataTrigger.Conditions>
                    <Setter Property="Foreground" Value="Red" />
                </MultiDataTrigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="Status" Text="ORD-1001" Style="{StaticResource Status}" />
        <TextBlock x:Name="Fixed" Text="ORD-1001" Style="{StaticResource Status}" Foreground="Gray" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public class OrderState : INotifyPropertyChanged
{
    private bool _paid;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool Overdue { get; init; }

    public bool Paid
    {
        get => _paid;
        set
        {
            _paid = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Paid)));
        }
    }
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var order = new OrderState { Overdue = true };
        DataContext = order;

        Loaded += (_, _) =>
        {
            Show("unpaid, overdue");
            order.Paid = true;
            Show("paid");
        };
    }

    private void Show(string title)
    {
        static string Name(Brush b) => new BrushConverter().ConvertToString(b)!;
        Console.WriteLine($"{title,-16} status={Name(Status.Foreground)}, with local value={Name(Fixed.Foreground)}");
    }
}
```

```text
unpaid, overdue  status=#FFFF0000, with local value=#FF808080
paid             status=#FF008000, with local value=#FF808080
```

The first text changes color with the model. The second stays gray: the local value `Foreground="Gray"` is stronger than the style ([precedence](../07-dependency-properties/advanced.en.md)). A color that a trigger must change is set by a style setter, not an attribute.

## When to use

| Tool | For what |
|---|---|
| attribute | a one-off value |
| resource | one value in several places |
| style | a set of values for many elements |
| trigger | a look that depends on state |
| [template](../10-templates/basics.en.md) | a different structure of a control |

A style changes property values only. Rounding button corners or putting an icon inside every button cannot be done by a style without a template.

## Try it yourself

<details><summary>Add <code>Width="70"</code> to the <code>Save</code> button. Does <code>MinWidth=100</code> still apply?</summary>

Yes: `MinWidth` from the style stays and wins over `Width` in layout, the button is 100 wide.

</details>

<details><summary>Swap two triggers whose conditions hold at the same time. Does order matter?</summary>

Yes: on a conflict the one declared later wins.

</details>

## Beginner mistakes

- ❌ Your own keyed style without `BasedOn` → ✅ `BasedOn="{StaticResource {x:Type Button}}"`.
- ❌ A local attribute and a trigger on the same property → ✅ the default value in a setter.
- ❌ An implicit style "for all buttons" counting on subclasses → ✅ one per type.

## Summary

- A style is a reusable set of setters.
- An implicit style applies to the exact type; a keyed style without `BasedOn` replaces it.
- Triggers change values on a condition and restore them by themselves.
- A local value beats a style and a trigger.

**Next:** how to change not the values but the structure of a control — [10 · Templates](../10-templates/basics.en.md).

## Related materials

- [05 · Data binding](../05-data-binding/basics.en.md)

## Sources

- [Styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/styles-templates-overview)
- [Style.BasedOn](https://learn.microsoft.com/en-us/dotnet/api/system.windows.style.basedon)
