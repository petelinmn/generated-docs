---
title: "Упражнения: Свои элементы управления"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Свои элементы управления

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Подписанная сумма

**Задача:** `UserControl` со свойством `Amount`, не ломающий `DataContext`.

**Ожидаемый результат:**

```text
control DataContext: window data
```

<details><summary>Подсказка</summary>

`Root.DataContext = this`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Счётчик

**Задача:** элемент «− значение +» с ограничением `Maximum`.

**Ожидаемый результат:**

```text
after 10 clicks: 5
```

<details><summary>Подсказка</summary>

`OnApplyTemplate`, `SetCurrentValue`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Проверить принуждение

**Задача:** предскажите значения счётчика после уменьшения и возврата `Maximum`.

**Ожидаемый результат:**

```text
local Value=2: 5 -> max 3: 3 -> max 100: 2
```

<details><summary>Подсказка</summary>

Базовое значение против текущего.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            foreach (var (title, box) in new[] { ("local Value=2", Quantity), ("default value", Bare) })
            {
                box.Maximum = 100;
                box.SetCurrentValue(QuantityBox.ValueProperty, 5);
                Console.Write($"{title}: {box.Value}");
                box.Maximum = 3;
                Console.Write($" -> max 3: {box.Value}");
                box.Maximum = 100;
                Console.WriteLine($" -> max 100: {box.Value}");
            }
        };
    }
}
```

</details>
