---
title: "Шаблоны: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Шаблоны: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Выбор шаблона

Когда вид зависит не от типа, а от значения, пишут `DataTemplateSelector`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <DataTemplate x:Key="Normal">
            <TextBlock Text="{Binding Customer}" />
        </DataTemplate>
        <DataTemplate x:Key="Big">
            <TextBlock Text="{Binding Customer, StringFormat=VIP: {0}}" FontWeight="Bold" />
        </DataTemplate>
        <local:TotalTemplateSelector x:Key="ByTotal" Normal="{StaticResource Normal}" Big="{StaticResource Big}" />
    </Window.Resources>
    <ItemsControl x:Name="List" ItemTemplateSelector="{StaticResource ByTotal}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public record Order(string Customer, decimal Total);

public class TotalTemplateSelector : DataTemplateSelector
{
    public DataTemplate? Normal { get; set; }
    public DataTemplate? Big { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container) =>
        item is Order { Total: > 1000 } ? Big : Normal;
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        List.ItemsSource = new[] { new Order("Anna", 120m), new Order("Boris", 5000m) };
        ContentRendered += (_, _) =>
        {
            foreach (var order in List.Items)
            {
                var presenter = (ContentPresenter)List.ItemContainerGenerator.ContainerFromItem(order);
                var text = (TextBlock)VisualTreeHelper.GetChild(presenter, 0);
                Console.WriteLine($"{text.Text} ({text.FontWeight})");
            }
        };
    }
}
```

```text
Anna (Normal)
VIP: Boris (Bold)
```

Селектор вызывается при создании представления объекта. Если сумма изменится потом, шаблон не выберется заново: для меняющихся значений берут `DataTrigger` внутри одного шаблона.

## Именованные части

Некоторые элементы ищут в шаблоне детали по именам `PART_…` и работают с ними из кода. `TextBox` выводит текст в `PART_ContentHost`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="NoHost" TargetType="TextBox">
            <Border BorderBrush="Gray" BorderThickness="1" />
        </ControlTemplate>
        <ControlTemplate x:Key="WithHost" TargetType="TextBox">
            <Border BorderBrush="Gray" BorderThickness="1">
                <ScrollViewer x:Name="PART_ContentHost" />
            </Border>
        </ControlTemplate>
    </Window.Resources>
    <StackPanel Margin="8">
        <TextBox x:Name="Broken" Text="Anna" Height="24" Template="{StaticResource NoHost}" />
        <TextBox x:Name="Fixed" Text="Anna" Height="24" Template="{StaticResource WithHost}" />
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
            foreach (var box in new[] { Broken, Fixed })
            {
                var host = box.Template.FindName("PART_ContentHost", box) as ScrollViewer;
                Console.WriteLine($"{box.Name,-7} Text={box.Text}, content host: {host?.Content?.GetType().Name ?? "none"}");
            }
        };
    }
}
```

```text
Broken  Text=Anna, content host: none
Fixed   Text=Anna, content host: TextBoxView
```

Первое поле пустое на экране, хотя `Text` равен `Anna`, и ошибки нет. Перед заменой шаблона смотрят, какие части и состояния ожидает элемент: они перечислены на странице «styles and templates» этого элемента в документации. `FindName` ищет в пространстве имён шаблона, поэтому обычное `this.Box` не работает.

## Визуальные состояния

Вместо триггеров шаблон может описать **визуальные состояния** (`VisualStateManager`): элемент сам переходит в `Normal`, `MouseOver`, `Pressed`, `Disabled`, а шаблон задаёт анимацию каждого.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <ControlTemplate x:Key="Stateful" TargetType="Button">
            <Border x:Name="Box" Background="LightGray">
                <VisualStateManager.VisualStateGroups>
                    <VisualStateGroup x:Name="CommonStates">
                        <VisualState x:Name="Normal" />
                        <VisualState x:Name="Disabled">
                            <Storyboard>
                                <DoubleAnimation Storyboard.TargetName="Box" Storyboard.TargetProperty="Opacity"
                                                 To="0.3" Duration="0" />
                            </Storyboard>
                        </VisualState>
                    </VisualStateGroup>
                </VisualStateManager.VisualStateGroups>
                <ContentPresenter />
            </Border>
        </ControlTemplate>
    </Window.Resources>
    <Button x:Name="Save" Content="Save" Template="{StaticResource Stateful}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            var box = (Border)Save.Template.FindName("Box", Save);
            Console.WriteLine($"Enabled:  opacity={box.Opacity}");
            Save.IsEnabled = false;
            await Task.Delay(300);
            Console.WriteLine($"Disabled: opacity={box.Opacity}");
        };
    }
}
```

```text
Enabled:  opacity=1
Disabled: opacity=0.30000000000000004
```

Отключение кнопки перевело её в состояние `Disabled`, и анимация снизила прозрачность (`0.3` с погрешностью `double`). Триггеры проще для мгновенных изменений, состояния удобнее для переходов с анимацией и для дизайнерских инструментов.

## Лучшие практики

- Начинать с копии шаблона темы, а не с пустого.
- Сохранять `PART_`-имена и все состояния.
- Шаблоны данных держать рядом с тем, что они показывают, общие — в словарях.

## Частые ошибки

- ❌ Шаблон без `PART_ContentHost` у `TextBox`.
- ❌ Селектор для значения, которое меняется.
- ❌ `x:Name` из шаблона в code-behind окна.

## Сравнение с другими треками

`DataTemplate` решает ту же задачу, что функция-компонент строки списка в [React](../../../react/overview.ru.md); `ControlTemplate` ближе к headless-компонентам, где поведение отделено от разметки.

## Связанные материалы

- [15 · Свои элементы](../15-custom-controls/advanced.ru.md)

## Источники

- [TextBox styles and templates](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/textbox-styles-and-templates)
- [DataTemplateSelector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.datatemplateselector)
- [VisualStateManager](https://learn.microsoft.com/en-us/dotnet/api/system.windows.visualstatemanager)
