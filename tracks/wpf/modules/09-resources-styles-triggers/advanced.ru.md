---
title: "Ресурсы, стили, триггеры: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Ресурсы, стили, триггеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Словари ресурсов и смена темы

Ресурсы приложения удобно разложить по файлам `ResourceDictionary` и подключить через `MergedDictionaries`. Замена словаря во время работы меняет тему — но только там, где ресурс взят через `DynamicResource`.

`App.xaml`:

```xml
<Application x:Class="OrderDesk.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="Themes/Light.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

`Themes/Light.xaml`:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <SolidColorBrush x:Key="PanelBrush" Color="White" />
</ResourceDictionary>
```

`Themes/Dark.xaml` отличается только цветом `Black`.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <Border x:Name="Live" Background="{DynamicResource PanelBrush}" Height="20" />
        <Border x:Name="Once" Background="{StaticResource PanelBrush}" Height="20" />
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
            Console.WriteLine($"Light: dynamic={Live.Background}, static={Once.Background}");

            var dark = new ResourceDictionary { Source = new Uri("Themes/Dark.xaml", UriKind.Relative) };
            Application.Current.Resources.MergedDictionaries[0] = dark;

            Console.WriteLine($"Dark:  dynamic={Live.Background}, static={Once.Background}");
        };
    }
}
```

```text
Light: dynamic=#FFFFFFFF, static=#FFFFFFFF
Dark:  dynamic=#FF000000, static=#FFFFFFFF
```

`Once` остался белым: `StaticResource` прочитал значение один раз. При одинаковых ключах в объединённых словарях побеждает подключённый **позже**, а ресурсы самого словаря сильнее объединённых.

## Область неявного стиля

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style TargetType="TextBlock">
            <Setter Property="Foreground" Value="Red" />
        </Style>
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="Own" Text="own" />
        <Button x:Name="Button" Content="in a button" />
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
            Console.WriteLine($"TextBlock in the window: {Own.Foreground}");
            Console.WriteLine($"TextBlock inside the button: {Find(Button)!.Foreground}");
        };
    }

    private static TextBlock? Find(DependencyObject node)
    {
        if (node is TextBlock text)
        {
            return text;
        }

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            if (Find(VisualTreeHelper.GetChild(node, i)) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
```

```text
TextBlock in the window: #FFFF0000
TextBlock inside the button: #FF000000
```

Неявный стиль `TextBlock` из ресурсов окна не проникает внутрь шаблона кнопки: для типов, не являющихся `Control`, поиск неявного стиля останавливается на границе шаблона. Такой же стиль в `Application.Resources` подействовал бы и внутри шаблонов — частая причина «красного текста везде».

## Fluent

С .NET 9 в WPF есть тема в стиле Windows 11. Включается свойством `ThemeMode` у приложения или окна: `Light`, `Dark`, `System`; по умолчанию `None` — прежний вид. В .NET 10 добавлены стили ещё для ряда элементов, но API из кода остаётся экспериментальным: компилятор выдаёт ошибку `WPF0001`, пока предупреждение не отключено в проекте (`<NoWarn>WPF0001</NoWarn>`).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Button x:Name="Save" Content="Save" Margin="20" />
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
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"Before: dictionaries={Application.Current.Resources.MergedDictionaries.Count}");
            Application.Current.ThemeMode = ThemeMode.Dark;
            UpdateLayout();
            Console.WriteLine($"Dark:   dictionaries={Application.Current.Resources.MergedDictionaries.Count}");
            foreach (var d in Application.Current.Resources.MergedDictionaries)
            {
                Console.WriteLine($"        {d.Source?.OriginalString.Split('/')[^1]}");
            }
        };
    }
}
```

```text
Before: dictionaries=0
Dark:   dictionaries=1
        Fluent.Dark.xaml
```

Присваивание `ThemeMode` само подключило словарь `Fluent.Dark.xaml`. В разметке то же задаётся атрибутом `ThemeMode="System"` на `Application`. Свои стили без `BasedOn` полностью заменяют стиль темы, и элемент возвращается к старому виду.

## Лучшие практики

- Цвета и кисти — в отдельных словарях темы, стили ссылаются на них через `DynamicResource`.
- Неявные стили `TextBlock` не класть в `Application.Resources`.
- Уважать системную тему высокой контрастности: использовать `SystemColors` с `DynamicResource`.

## Частые ошибки

- ❌ `StaticResource` для того, что меняется с темой → ✅ `DynamicResource`.
- ❌ Свой стиль с Fluent без `BasedOn` → ✅ наследовать стиль темы.
- ❌ Один огромный `App.xaml` → ✅ словари по назначению.

## Сравнение с другими треками

Неявный стиль похож на селектор по тегу в CSS, ключевой — на класс, но каскада из нескольких классов у WPF нет: у элемента один `Style`.

## Связанные материалы

- [10 · Шаблоны](../10-templates/advanced.ru.md)

## Источники

- [Merged resource dictionaries](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/systems/xaml-resources-merged-dictionaries)
- [What's new in WPF for .NET 9](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net90)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
