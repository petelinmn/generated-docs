---
title: "Привязка данных: продвинутая теория"
lang: ru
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

# Привязка данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конвертеры, запасные значения и источники

**Конвертер** (`IValueConverter`) преобразует значение по пути от источника к цели (`Convert`) и обратно (`ConvertBack`). Пример ниже собирает остальные инструменты привязки и включает вывод ошибок привязки в консоль.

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

| Инструмент | Когда срабатывает |
|---|---|
| `TargetNullValue` | путь найден, значение `null` |
| `FallbackValue` | значение получить не удалось (например, нет свойства) |
| `ElementName` | источник — другой элемент по имени |
| `RelativeSource Self` | источник — сам элемент |
| `RelativeSource AncestorType` | ближайший предок заданного типа |
| `Source={StaticResource …}` | объект из ресурсов |
| `MultiBinding` | несколько источников и `StringFormat` или `IMultiValueConverter` |

## Ошибки привязки

Опечатка в пути (`Custmer`) не бросает исключения: элемент остаётся пустым, а в окне вывода отладчика появляется `System.Windows.Data Error: 40`. Без отладчика сообщение некуда вывести, поэтому пример подключает `ConsoleTraceListener`. Для привязки с `FallbackValue` на уровне `Error` сообщения в этом выводе нет: запасное значение считается обработкой случая. В разработке помогает разметка `d:DataContext="{d:DesignInstance local:OrderCard}"`: редактор подсказывает имена и подчёркивает опечатки.

## Культура и формат

`StringFormat=d` дал `12/29/2026`: привязка использует `Language` элемента, по умолчанию `en-US`. `ConverterCulture=de-DE` меняет культуру одной привязки. Для всего приложения культуру интерфейса задают один раз в начале запуска:

```csharp
FrameworkElement.LanguageProperty.OverrideMetadata(
    typeof(FrameworkElement),
    new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
```

## Когда привязка пропадает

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

Без `INotifyPropertyChanged` интерфейс не узнаёт об изменении, пока его не попросят (`UpdateTarget`). Прямое присваивание `CustomerText.Text = "Vera"` **удалило** одностороннюю привязку: локальное значение заменило её. Чтобы задать значение, не разрывая привязку, используют `SetCurrentValue`.

## Лучшие практики

- Логику отображения, нужную не только одному окну, держать в модели, а конвертеры — маленькими и без состояния.
- Уровень трассировки привязки включить в отладочной сборке и относиться к ошибкам 40 как к дефектам.
- `Delay=300` на поле поиска, чтобы не фильтровать на каждую клавишу.

## Частые ошибки

- ❌ Присваивать значение свойству с привязкой → ✅ менять источник или `SetCurrentValue`.
- ❌ Конвертер, бросающий исключение → ✅ вернуть `DependencyProperty.UnsetValue` или `Binding.DoNothing`.
- ❌ Ждать формата культуры Windows → ✅ задать `Language` или `ConverterCulture`.

## Сравнение с другими треками

[RxJS](../../../rxjs/overview.ru.md) и сигналы [Angular](../../../angular/overview.ru.md) решают ту же задачу распространения изменений, но подписку описывают кодом.

## Связанные материалы

- [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md)
- [12 · Проверка ввода](../12-validation/basics.ru.md)

## Источники

- [Binding declarations](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/binding-declarations-overview)
- [IValueConverter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.ivalueconverter)
