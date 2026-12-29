---
title: "XAML: продвинутая теория"
lang: ru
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

# XAML: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры используют проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## События во время загрузки разметки

Загрузчик создаёт объекты по порядку и присваивает свойства по мере чтения. Событие может сработать, когда следующие элементы ещё не существуют.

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

Окно не открывается: приложение падает с `NullReferenceException` в `OnDiscountChanged`, обёрнутым в `TargetInvocationException`. `Minimum="5"` поднял значение `Value` с 0 до 5, это вызвало `ValueChanged`, а поле `DiscountText` ещё равно `null`: элемент объявлен ниже. То же случается с `CheckBox IsChecked="True"` и `Checked`, `TextBox Text="…"` и `TextChanged`.

Решения: объявить зависимый элемент раньше; проверять поле на `null` и задать начальное состояние после `InitializeComponent`; заменить обработчик привязкой ([модуль 05](../05-data-binding/basics.ru.md)).

## Ресурсы: StaticResource и DynamicResource

`StaticResource` ищет ресурс один раз во время загрузки, поэтому ресурс должен быть объявлен **раньше** использования. `DynamicResource` запоминает ключ и ищет значение во время работы, в том числе повторно, когда словарь меняется. Опыт ниже это проверяет, заодно показывая загрузку XAML из строки.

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

- XAML без `x:Class` можно загрузить `XamlReader.Parse`; обработчики событий в нём указать нельзя.
- Все ошибки загрузки приходят как `XamlParseException`, причина — во внутреннем исключении.
- Ресурс по умолчанию общий; `x:Shared="False"` создаёт новый объект при каждом обращении и работает только в скомпилированных словарях.
- `XamlWriter.Save` сериализует объект обратно в XAML, но привязки и обработчики при этом не сохраняются полностью.

> ⚠️ Загружать XAML из недоверенного источника нельзя: разметка создаёт произвольные типы и через `ObjectDataProvider` может вызывать методы, то есть выполнять код.

## Ошибки сборки и ошибки запуска

| Ошибка в разметке | Когда обнаружится |
|---|---|
| `<Button Colour="Red" />` | сборка: `MC3072`, свойства нет |
| `<Button/><Button/>` прямо в `Window` | сборка: `MC3089` |
| `<Button Width="wide" />` | сборка проходит, при запуске `XamlParseException` |
| ошибка в пути привязки | нет исключения: сообщение в окне вывода отладчика |

Поэтому успешная сборка не гарантирует, что окно откроется: каждое окно стоит хотя бы раз открыть, лучше — тестом.

## Свой конвертер типов и расширение разметки

Конвертер типов позволяет задавать собственный тип строкой, расширение разметки — вычислять значение.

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

`ProvideValue` вызывается во время загрузки и получает через `serviceProvider` целевой объект. Суффикс `Extension` в разметке опускается. `x:Array` создаёт массив, а тип `String` берётся из пространства имён, объявленного с `assembly=System.Runtime`.

## Логическое и визуальное деревья

Разметка описывает логическое дерево. Для отрисовки элемент управления разворачивается в **визуальное дерево** по своему шаблону ([модуль 10](../10-templates/basics.ru.md)).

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

До компоновки визуальных потомков у кнопки нет: шаблон ещё не применён. Подписка на `Initialized` из конструктора после `InitializeComponent` опоздала — событие уже прошло, поэтому его строки нет в выводе.

## Лучшие практики

- `x:Name` — только элементам, к которым нужен доступ из кода или разметки.
- Повторяющиеся значения — в ресурсы, общие для приложения — в `App.xaml` или отдельный словарь.
- `StaticResource` по умолчанию, `DynamicResource` — только когда ресурс меняется во время работы.

## Частые ошибки

- ❌ Обращаться в обработчике к элементу, объявленному ниже → ✅ задавать начальное состояние после `InitializeComponent`.
- ❌ Ждать исключения при опечатке в привязке → ✅ читать окно вывода отладчика.
- ❌ `XamlReader` для файла от пользователя → ✅ формат данных (JSON) и готовые шаблоны.

## Сравнение с другими треками

Как и HTML в [React](../../../react/overview.ru.md) с JSX, XAML описывает дерево, но не заменяет код: это запись объектов. В [Unity](../../../unity/modules/06-ui/basics.ru.md) UI Toolkit использует похожую XML-разметку UXML.

## Связанные материалы

- [03 · Компоновка](../03-layout/advanced.ru.md)
- [01 · Первое приложение](../01-first-app/advanced.ru.md)

## Источники

- [Object lifetime events](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/object-lifetime-events)
- [Trees in WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/trees-in-wpf)
- [XAML security considerations](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/security-considerations)
