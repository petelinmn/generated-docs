---
title: "Custom controls: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Dependency properties](../07-dependency-properties/basics.en.md), [10 · Templates](../10-templates/basics.en.md) · **Time:** ~1 h

## What this module is about

A labeled order total repeats in three **OrderDesk** windows, and the item quantity should be entered with "−" and "+" buttons. Styles and templates do not help here: a new control with its own properties is needed.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). A `UserControl` is created with `dotnet new wpf-usercontrol -n PriceTag`.

## Two ways

|---|---|---|
| made of | XAML + code-behind, like a window | a class + a default template in `Themes/Generic.xaml` |
| replacing the look | not meaningfully | entirely |
| when | composing controls for your application | a reusable control, a library |

```mermaid
flowchart LR
    UC["UserControl"] --> X["its own XAML<br>fixed structure"]
    CC["Custom control"] --> K["behavior in C#"] --> T["ControlTemplate<br>replaceable"]
```

## UserControl

`PriceTag.xaml`:

```xml
<UserControl x:Class="OrderDesk.PriceTag"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <StackPanel x:Name="Root" Orientation="Horizontal">
        <TextBlock Text="Total: " />
        <TextBlock x:Name="Text" Text="{Binding Amount, StringFormat=N2}" />
    </StackPanel>
</UserControl>
```

`PriceTag.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class PriceTag : UserControl
{
    public static readonly DependencyProperty AmountProperty = DependencyProperty.Register(
        nameof(Amount), typeof(decimal), typeof(PriceTag));

    public PriceTag()
    {
        InitializeComponent();
        // Bindings inside look at this control, while the outside DataContext stays untouched
        Root.DataContext = this;
    }

    public decimal Amount
    {
        get => (decimal)GetValue(AmountProperty);
        set => SetValue(AmountProperty, value);
    }

    public string DisplayedText => Text.Text;
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <local:PriceTag x:Name="Price" Amount="1200" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Automation.Peers;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = "window data";
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"shows: {Price.DisplayedText}");
            Console.WriteLine($"control DataContext: {Price.DataContext}");
            var peer = UIElementAutomationPeer.CreatePeerForElement(Price);
            Console.WriteLine($"automation: {peer.GetType().Name}, {peer.GetAutomationControlType()}");
        };
    }
}
```

```text
shows: 1,200.00
control DataContext: window data
automation: UserControlAutomationPeer, Custom
```

- `Amount` is a [dependency property](../07-dependency-properties/basics.en.md), so it can be set as an attribute and bound from outside.
- The data context is assigned to the **inner** root `Root`, not to the control itself. With `DataContext = this` an outer binding `Amount="{Binding Total}"` would look for `Total` on `PriceTag`.
- The control's own context is still inherited from the window.

## When to use

| Task | Tool |
|---|---|
| another look of an existing control | [style or template](../10-templates/basics.en.md) |
| add behavior to a control | an attached property or a behavior (a class adding behavior to an existing control without inheritance) |
| compose a block of controls | `UserControl` |
| new behavior with a replaceable look | custom control |

Check first whether a template is enough: your own class is code to maintain.

## Try it yourself

<details><summary>Replace <code>Root.DataContext = this</code> with <code>DataContext = this</code> and set <code>Amount="{Binding}"</code> with the window's <code>DataContext = 5m</code>. What does the control show?</summary>

Not 5: `{Binding}` now refers to `PriceTag` itself, which cannot be converted to `decimal`.

</details>

<details><summary>Why a dependency property rather than a plain one?</summary>

A plain one cannot be a binding target or animated, and it announces no changes.

</details>

## Beginner mistakes

- ❌ `DataContext = this` in a `UserControl` → ✅ context on the inner root or `ElementName`.
- ❌ A plain property instead of a dependency property → ✅ `DependencyProperty.Register`.
- ❌ A custom control where a template is enough → ✅ a template.

## Summary

- A `UserControl` is composition; a custom control is new behavior with a replaceable look.
- Public properties are dependency properties.
- Leave the control's own data context alone.

**Next:** drawing a sales chart and animating the interface — [16 · Graphics and animation](../16-graphics-and-animation/basics.en.md).

## Related materials

- [Windows Forms: custom controls](../../../winforms/modules/11-custom-controls/basics.en.md)
- [07 · Dependency properties](../07-dependency-properties/advanced.en.md)

## Sources

- [Control authoring overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/control-authoring-overview)
- [UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.usercontrol)
