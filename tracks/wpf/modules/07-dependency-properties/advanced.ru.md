---
title: "Свойства зависимости: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свойства зависимости: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Приоритеты значений и наследование

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style x:Key="Accent" TargetType="Button">
            <Setter Property="Width" Value="100" />
            <Style.Triggers>
                <Trigger Property="Tag" Value="urgent">
                    <Setter Property="Width" Value="200" />
                </Trigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <StackPanel x:Name="Root" TextElement.FontSize="20">
        <Button x:Name="PayButton" Style="{StaticResource Accent}" Content="Pay" />
        <TextBlock x:Name="Note" Text="inherited size" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Show("style setter");
            PayButton.Tag = "urgent";
            Show("style trigger");
            PayButton.Width = 150;
            Show("local value");
            PayButton.SetCurrentValue(WidthProperty, 170.0);
            Show("SetCurrentValue");
            PayButton.ClearValue(WidthProperty);
            Show("ClearValue");

            var source = DependencyPropertyHelper.GetValueSource(Note, TextBlock.FontSizeProperty);
            Console.WriteLine($"TextBlock.FontSize = {Note.FontSize}, source = {source.BaseValueSource}");
        };
    }

    private void Show(string step)
    {
        var source = DependencyPropertyHelper.GetValueSource(PayButton, WidthProperty);
        Console.WriteLine($"{step,-16} Width = {PayButton.Width,-4} source = {source.BaseValueSource}, current = {source.IsCurrent}");
    }
}
```

```text
style setter     Width = 100  source = Style, current = False
style trigger    Width = 200  source = StyleTrigger, current = False
local value      Width = 150  source = Local, current = False
SetCurrentValue  Width = 170  source = Local, current = True
ClearValue       Width = 200  source = StyleTrigger, current = False
TextBlock.FontSize = 20, source = Inherited
```

- Локальное значение (из кода или атрибута) сильнее стиля и его триггеров: после `Width = 150` триггер больше не действует.
- `SetCurrentValue` меняет действующее значение, не меняя его источник (`IsCurrent = True`): привязки и стили не разрушаются.
- `ClearValue` убирает локальное значение, и возвращается триггер.
- `TextElement.FontSize` задан на панели и **унаследован** текстом.

## Присоединённые свойства и общее значение по умолчанию

Своё присоединённое свойство объявляют через `RegisterAttached` с парой методов `GetX` и `SetX`. С флагом `Inherits` оно распространяется по дереву.

`Audit.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public static class Audit
{
    public static readonly DependencyProperty ScreenProperty = DependencyProperty.RegisterAttached(
        "Screen", typeof(string), typeof(Audit),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.Inherits));

    public static string GetScreen(DependencyObject element) => (string)element.GetValue(ScreenProperty);

    public static void SetScreen(DependencyObject element, string value) => element.SetValue(ScreenProperty, value);
}

public class TagList : DependencyObject
{
    // Pitfall: the default value is one object shared by all instances
    public static readonly DependencyProperty TagsProperty = DependencyProperty.Register(
        nameof(Tags), typeof(List<string>), typeof(TagList), new PropertyMetadata(new List<string>()));

    public List<string> Tags => (List<string>)GetValue(TagsProperty);
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="Root" local:Audit.Screen="orders">
        <TextBox x:Name="CustomerBox" local:Audit.Screen="card" />
        <TextBox x:Name="CommentBox" />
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
            Console.WriteLine($"Customer box: {Audit.GetScreen(CustomerBox)}");
            Console.WriteLine($"Comment box: {Audit.GetScreen(CommentBox)}");

            var first = new TagList();
            var second = new TagList();
            first.Tags.Add("urgent");
            Console.WriteLine($"Second list: {string.Join(", ", second.Tags)}");
        };
    }
}
```

```text
Customer box: card
Comment box: orders
Second list: urgent
```

Вторая строка показывает наследование: поле без своего значения берёт значение панели. Третья — подвох: значение по умолчанию создаётся **один раз** и общее для всех объектов, поэтому добавление в первый список видно во втором. Коллекцию задают в конструкторе: `SetValue(TagsProperty, new List<string>())`.

Присоединённые свойства служат основой «поведений»: обратный вызов получает элемент и может подписаться на его события, добавляя поведение из разметки без наследования.

## Лучшие практики

- Для программной смены значения в самом элементе использовать `SetCurrentValue`.
- Свойства только для чтения регистрировать через `RegisterReadOnly`.
- Флаги `AffectsMeasure`, `AffectsRender` задавать вместо ручного `InvalidateVisual`.

## Частые ошибки

- ❌ Присваивать своё свойство изнутри элемента обычным сеттером → ✅ это локальное значение, оно перебьёт стиль.
- ❌ Изменяемый объект значением по умолчанию → ✅ задавать в конструкторе.
- ❌ Ждать, что триггер стиля изменит свойство с локальным значением → ✅ перенести значение в сеттер стиля.

## Сравнение с другими треками

Приоритеты напоминают каскад CSS: локальное значение похоже на атрибут `style`, а стиль — на правило таблицы стилей.

## Связанные материалы

- [09 · Ресурсы, стили, триггеры](../09-resources-styles-triggers/basics.ru.md)
- [15 · Свои элементы управления](../15-custom-controls/advanced.ru.md)

## Источники

- [Dependency property value precedence](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-value-precedence)
- [Attached properties overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/attached-properties-overview)
