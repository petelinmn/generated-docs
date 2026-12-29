---
title: "Custom controls: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A complete custom control

Three parts: a class derived from `Control`, a default style in `Themes/Generic.xaml` and the `ThemeInfo` attribute saying where to look for the theme (the `dotnet new wpfcustomcontrollib` template adds it; in an application project — `AssemblyInfo.cs`).

`AssemblyInfo.cs`:

```csharp
using System.Windows;

[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
```

`Themes/Generic.xaml`:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:local="clr-namespace:OrderDesk">
    <Style TargetType="local:QuantityBox">
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="local:QuantityBox">
                    <StackPanel Orientation="Horizontal">
                        <RepeatButton x:Name="PART_Decrease" Content="-" Width="24" />
                        <TextBlock Text="{TemplateBinding Value}" Width="32" TextAlignment="Center" />
                        <RepeatButton x:Name="PART_Increase" Content="+" Width="24" />
                    </StackPanel>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>
</ResourceDictionary>
```

`QuantityBox.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace OrderDesk;

[TemplatePart(Name = "PART_Decrease", Type = typeof(RepeatButton))]
[TemplatePart(Name = "PART_Increase", Type = typeof(RepeatButton))]
public class QuantityBox : Control
{
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(int), typeof(QuantityBox),
        new PropertyMetadata(100, (d, _) => d.CoerceValue(ValueProperty)));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(QuantityBox),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            null, (d, v) => Math.Clamp((int)v, 0, ((QuantityBox)d).Maximum)));

    private RepeatButton? _decrease;
    private RepeatButton? _increase;

    static QuantityBox() => DefaultStyleKeyProperty.OverrideMetadata(
        typeof(QuantityBox), new FrameworkPropertyMetadata(typeof(QuantityBox)));

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_decrease is not null) _decrease.Click -= Decrease;
        if (_increase is not null) _increase.Click -= Increase;

        _decrease = GetTemplateChild("PART_Decrease") as RepeatButton;
        _increase = GetTemplateChild("PART_Increase") as RepeatButton;

        if (_decrease is not null) _decrease.Click += Decrease;
        if (_increase is not null) _increase.Click += Increase;
    }

    private void Decrease(object sender, RoutedEventArgs e) => SetCurrentValue(ValueProperty, Math.Max(Value - 1, 0));

    private void Increase(object sender, RoutedEventArgs e) => SetCurrentValue(ValueProperty, Math.Min(Value + 1, Maximum));
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <local:QuantityBox x:Name="Quantity" Value="2" Maximum="5" />
        <local:QuantityBox x:Name="Bare" />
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
        ContentRendered += (_, _) =>
        {
            var increase = (RepeatButton)Quantity.Template.FindName("PART_Increase", Quantity);
            for (var i = 0; i < 10; i++)
                increase.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Console.WriteLine($"after 10 clicks: {Quantity.Value}");
            Quantity.Maximum = 3;
            Console.WriteLine($"maximum 3: {Quantity.Value}");
            Console.WriteLine($"default template applied: {Bare.Template is not null}");
        };
    }
}
```

```text
after 10 clicks: 5
maximum 3: 3
default template applied: True
```

- `DefaultStyleKeyProperty.OverrideMetadata` tells WPF to look up the style by `QuantityBox`, not by `Control`.
- `OnApplyTemplate` may run again: unsubscribe from old parts first.
- Missing parts are not an error: the author of another template may drop a button.
- `SetCurrentValue` changes the value without destroying the binding of the control's user; the step is clamped beforehand so values beyond the limit do not accumulate.
- A change of `Maximum` forces `Value` to be re-evaluated.

## Best practices

- Declare parts with `TemplatePart`.
- The look lives in the template only; code knows nothing about brushes and sizes.
- Prefer commands to named buttons where possible: the template then needs no names.
- Shared controls go into a separate library (`wpfcustomcontrollib`).

## Common mistakes

- ❌ A forgotten `ThemeInfo` — the control is empty.
- ❌ Touching parts in the constructor.
- ❌ `Value = …` inside the control instead of `SetCurrentValue` with an outer one-way binding.

## Comparison with other tracks

A `UserControl` is like a component in [React](../../../react/overview.en.md) or [Blazor](../../../blazor/overview.en.md); a custom control is like a headless component with a default theme.

## Related materials

- [10 · Templates: parts and states](../10-templates/advanced.en.md)

## Sources

- [Create a templated control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/how-to-create-apply-template)
- [ThemeInfoAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.windows.themeinfoattribute)
- [TemplatePartAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.windows.templatepartattribute)
