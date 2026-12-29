---
title: "Dependency properties: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Dependency properties: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Data binding](../05-data-binding/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The `Width` of a button may come from markup, from a style, from a mouse-over trigger or from an animation — and it also reports its changes and can be a binding target. An ordinary C# property with a field cannot do that. Behind it are **dependency properties**. This module explains how they work and shows how to add your own — for example an order rating for **OrderDesk**.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## The idea

An ordinary property keeps its value in a field of the object. A dependency property has no field: the value comes from a shared system that knows all its sources and picks the strongest. Think of temperature in a building with several controls: the general mode, a floor setting, a manual panel in the room. The strongest one wins, and when the panel is switched off the floor setting returns.

```mermaid
flowchart TD
    A["local value"] --> E["effective value"]
    B["style and triggers"] --> E
    C["inherited from parent"] --> E
    D["default from metadata"] --> E
    E --> F["coercion"] --> G["GetValue"]
```

A side benefit is memory: a thousand buttons do not store a thousand copies of unchanged values.

## Your own property

The property is registered once in a static field, and an ordinary .NET property is a convenient wrapper over `GetValue` and `SetValue`. The class must derive from `DependencyObject` (all WPF elements do).

| Part of registration | Purpose |
|---|---|
| name, type, owner type | identification |
| default value | when nobody set a value |
| property changed callback | reaction to a new value |
| coerce callback | adjust a value, for example clamp it |
| validate callback | reject an invalid value with an exception |

`RatingControl.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class RatingControl : TextBlock
{
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(5, OnMaximumChanged));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValueRange),
        value => (int)value >= 0);

    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static object CoerceValueRange(DependencyObject d, object baseValue) =>
        Math.Min((int)baseValue, ((RatingControl)d).Maximum);

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Console.WriteLine($"Value changed: {e.OldValue} -> {e.NewValue}");
        ((RatingControl)d).Text = new string('*', (int)e.NewValue);
    }

    private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        d.CoerceValue(ValueProperty);
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="12">
        <local:RatingControl x:Name="Rating" />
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
            Console.WriteLine($"Default: {Rating.Value}");
            Rating.Value = 4;
            Rating.Value = 9;
            Console.WriteLine($"Asked for 9, got {Rating.Value}");
            Rating.Maximum = 10;
            Console.WriteLine($"Maximum raised: {Rating.Value}");
            try
            {
                Rating.Value = -1;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"-1 rejected: {ex.GetType().Name}");
            }
        };
    }
}
```

```text
Default: 0
Value changed: 0 -> 4
Value changed: 4 -> 5
Asked for 9, got 5
Value changed: 5 -> 9
Maximum raised: 9
-1 rejected: ArgumentException
```

- `0 -> 4` and `4 -> 5`: the attempt to write 9 was coerced to `Maximum`, which is 5.
- When `Maximum` was raised to 10, the value became 9 by itself. The system **remembers the requested value** and applies coercion on top: `OnMaximumChanged` asks to recompute (`CoerceValue`).
- `-1` failed validation: `ArgumentException`.
- `BindsTwoWayByDefault` makes a binding to `Value` two-way without `Mode`.

The reaction to a change goes into the callback, not into the wrapper setter: markup, styles and bindings call `SetValue` directly, bypassing the setter.

## When to use

Your own dependency property is needed when it must be set by a style, animated, be a binding target or be inherited — that is, on **your own controls** ([module 15](../15-custom-controls/basics.en.md)). View models use ordinary properties with `INotifyPropertyChanged`.

| | Dependency property | `INotifyPropertyChanged` |
|---|---|---|
| where | UI elements | data objects |
| binding target | yes | no |
| styles and animation | yes | no |
| access from any thread | no | like any object |

## Try it yourself

<details><summary>Remove <code>OnMaximumChanged</code> from the <code>Maximum</code> registration. What does "Maximum raised" print?</summary>

`5`: coercion is not recomputed until asked.

</details>

<details><summary>Assign <code>Rating.Value = 4</code> twice in a row. How many messages appear?</summary>

One: the callback fires only when the effective value changes.

</details>

## Beginner mistakes

- ❌ Logic in the wrapper setter → ✅ in the property changed callback.
- ❌ A field name against the convention → ✅ `ValueProperty` for the property `Value`: tools rely on it.
- ❌ A dependency property in a view model → ✅ an ordinary property with notification.

## Summary

- The value of a dependency property is computed from several sources.
- Registration defines the default value and callbacks.
- Coercion keeps the requested value.
- The wrapper is only `GetValue` and `SetValue`.

**Next:** events travel the tree too — [08 · Events and input](../08-routed-events-and-input/basics.en.md).

## Related materials

- [Properties in C#](../../../csharp/modules/04-oop-basics/basics.en.md)

## Sources

- [Dependency properties overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-properties-overview)
- [Dependency property callbacks and validation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-callbacks-and-validation)
