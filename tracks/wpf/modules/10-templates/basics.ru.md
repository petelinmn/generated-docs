---
title: "Шаблоны: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Элементы и содержимое](../04-controls-and-content/basics.ru.md), [09 · Стили и триггеры](../09-resources-styles-triggers/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Дизайнер просит для **OrderDesk** круглую кнопку, а список заказов вместо строк `OrderDesk.Order` должен показывать имя и сумму. Стиль меняет только значения свойств. Структуру — из чего элемент состоит на экране — задаёт **шаблон**.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Два вида шаблонов

Элементы управления WPF **не имеют своего вида** (lookless): `Button` — это поведение (нажатие, команда, фокус), а вид берётся из шаблона темы. Его можно заменить целиком.

```mermaid
flowchart LR
    B["Button (behavior)"] -->|Template| CT["ControlTemplate:<br>how the control looks"]
    B -->|Content = Order| DT["DataTemplate:<br>how the data looks"]
```

| Шаблон | Отвечает на вопрос | Где назначается |
|---|---|---|
| `ControlTemplate` | как выглядит элемент управления | `Control.Template` |
| `DataTemplate` | как выглядит объект данных | `ContentTemplate`, `ItemTemplate` или ресурс с `DataType` |

## ControlTemplate

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="Pill" TargetType="Button">
            <Border x:Name="Box" CornerRadius="12" Padding="{TemplateBinding Padding}"
                    Background="{TemplateBinding Background}">
                <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center" />
            </Border>
            <ControlTemplate.Triggers>
                <Trigger Property="IsEnabled" Value="False">
                    <Setter TargetName="Box" Property="Opacity" Value="0.4" />
                </Trigger>
            </ControlTemplate.Triggers>
        </ControlTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <Button x:Name="Save" Content="Save" Padding="8,2" Background="LightGreen"
                Template="{StaticResource Pill}" />
        <Button x:Name="Off" Content="Disabled" Template="{StaticResource Pill}" IsEnabled="False" />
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
            foreach (var button in new[] { Save, Off })
            {
                var box = (Border)button.Template.FindName("Box", button);
                Console.WriteLine($"{button.Content,-9} root={VisualTreeHelper.GetChild(button, 0).GetType().Name}, " +
                                  $"background={box.Background}, padding={box.Padding}, opacity={box.Opacity}");
            }
        };
    }
}
```

```text
Save      root=Border, background=#FF90EE90, padding=8,2,8,2, opacity=1
Disabled  root=Border, background=#FFDDDDDD, padding=1,1,1,1, opacity=0.4
```

- `TemplateBinding` связывает свойство внутри шаблона со свойством самого элемента: зелёный фон и отступ `8,2`, заданные на кнопке `Save`, дошли до `Border`. Без него они бы ни на что не влияли.
- `ContentPresenter` — место, куда подставляется `Content`. Без него кнопка осталась бы без подписи.
- Корень визуального дерева кнопки — теперь наш `Border`.
- Старые эффекты (подсветка при наведении, рамка фокуса) исчезли вместе с шаблоном темы. Всё нужное описывают заново триггерами; здесь — только `IsEnabled`.

## DataTemplate

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <DataTemplate DataType="{x:Type local:Order}">
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="{Binding Customer}" Width="80" />
                <TextBlock Text="{Binding Total, StringFormat=N2}" />
            </StackPanel>
        </DataTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <ItemsControl x:Name="List" />
        <ContentControl x:Name="Single" />
        <ContentControl x:Name="Unknown" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public record Order(string Customer, decimal Total);

public record Note(string Text);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        List.ItemsSource = new[] { new Order("Anna", 120m), new Order("Boris", 75.5m) };
        Single.Content = new Order("Vera", 10m);
        Unknown.Content = new Note("call back");
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"List:    {string.Join(" | ", Texts(List))}");
            Console.WriteLine($"Single:  {string.Join(" | ", Texts(Single))}");
            Console.WriteLine($"Unknown: {string.Join(" | ", Texts(Unknown))}");
        };
    }

    private static IEnumerable<string> Texts(DependencyObject root)
    {
        if (root is TextBlock text)
            yield return text.Text;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            foreach (var t in Texts(VisualTreeHelper.GetChild(root, i)))
                yield return t;
    }
}
```

```text
List:    Anna | 120.00 | Boris | 75.50
Single:  Vera | 10.00
Unknown: Note { Text = call back }
```

Шаблон с `DataType` и без ключа — **неявный**: WPF применяет его везде, где показывается `Order`, — и в списке, и в `ContentControl`. Для `Note` шаблона нет, поэтому показан результат `ToString()`. Внутри шаблона [`DataContext`](../05-data-binding/basics.ru.md) — сам объект, и привязки пишутся от него.

## Когда использовать

| Задача | Средство |
|---|---|
| другой цвет, отступ | [стиль](../09-resources-styles-triggers/basics.ru.md) |
| другая форма или структура элемента | `ControlTemplate` |
| показать объект данных | `DataTemplate` |
| своё поведение и свойства | [свой элемент](../15-custom-controls/basics.ru.md) |

## Попробуйте сами

<details><summary>Убрать <code>ContentPresenter</code> из шаблона кнопки. Что изменится?</summary>

Подписи исчезнут: `Content` некуда вывести. Нажатия работают как прежде.

</details>

<details><summary>Добавить <code>x:Key="OrderRow"</code> шаблону <code>Order</code>. Что покажет список?</summary>

Строки `Order { Customer = Anna, Total = 120 }`: шаблон перестал быть неявным, его надо назначить через `ItemTemplate="{StaticResource OrderRow}"`.

</details>

## Ошибки новичка

- ❌ Фиксированные цвета в шаблоне → ✅ `TemplateBinding`.
- ❌ `ControlTemplate` ради цвета → ✅ стиль.
- ❌ Забытые состояния наведения, фокуса, отключения → ✅ триггеры на каждое.

## Итоги

- `ControlTemplate` задаёт структуру элемента, `DataTemplate` — вид данных.
- `TemplateBinding` и `ContentPresenter` связывают шаблон с элементом.
- `DataTemplate` с `DataType` без ключа применяется сам.
- Заменив шаблон, берёшь на себя и визуальные состояния.

**Дальше:** списки с тысячами заказов, сортировка и фильтр — [11 · Списки и коллекции](../11-items-and-collections/basics.ru.md).

## Связанные материалы

- [04 · Элементы и содержимое](../04-controls-and-content/basics.ru.md)

## Источники

- [Styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/styles-templates-overview)
- [Data templating overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/data-templating-overview)
