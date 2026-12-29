---
title: "Свои элементы управления: продвинутая теория"
lang: ru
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

# Свои элементы управления: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Custom control целиком

Три части: класс-наследник `Control`, стиль по умолчанию в `Themes/Generic.xaml` и атрибут `ThemeInfo`, говорящий, где искать тему (его добавляет шаблон `dotnet new wpfcustomcontrollib`, а в проекте приложения — `AssemblyInfo.cs`).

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

- `DefaultStyleKeyProperty.OverrideMetadata` велит искать стиль по типу `QuantityBox`, а не по `Control`.
- `OnApplyTemplate` может вызываться повторно: сначала отписываются от старых частей.
- Отсутствие частей не считается ошибкой: автор чужого шаблона вправе убрать кнопку.
- `SetCurrentValue` меняет значение, не уничтожая привязку пользователя элемента; шаг ограничен заранее, чтобы не накапливать значения за пределом.
- `Maximum` при изменении принуждает `Value` пересчитаться.

## Лучшие практики

- Объявлять части атрибутом `TemplatePart`.
- Вид — только в шаблоне, код не знает о кистях и размерах.
- Кнопки внутри заменять командами, когда это возможно: шаблону тогда не нужны имена.
- Общие элементы — в отдельной библиотеке (`wpfcustomcontrollib`).

## Частые ошибки

- ❌ Забыт `ThemeInfo` — элемент пустой.
- ❌ Обращение к частям в конструкторе.
- ❌ `Value = …` внутри элемента вместо `SetCurrentValue` при внешней односторонней привязке.

## Сравнение с другими треками

`UserControl` похож на компонент в [React](../../../react/overview.ru.md) или [Blazor](../../../blazor/overview.ru.md); custom control — на headless-компонент с темой по умолчанию.

## Связанные материалы

- [10 · Шаблоны: части и состояния](../10-templates/advanced.ru.md)

## Источники

- [Create a templated control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/how-to-create-apply-template)
- [ThemeInfoAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.windows.themeinfoattribute)
- [TemplatePartAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.windows.templatepartattribute)
