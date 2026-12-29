---
title: "Resources, styles, triggers: advanced"
lang: en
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

# Resources, styles, triggers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Resource dictionaries and theme switching

Application resources are conveniently split into `ResourceDictionary` files and attached through `MergedDictionaries`. Replacing a dictionary at run time changes the theme — but only where the resource is taken with `DynamicResource`.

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

`Themes/Dark.xaml` differs only by the color `Black`.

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

`Once` stayed white: `StaticResource` read the value once. With equal keys in merged dictionaries the one attached **later** wins, and a dictionary's own resources beat merged ones.

## The scope of an implicit style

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

An implicit `TextBlock` style from window resources does not get inside the button template: for types that are not a `Control`, implicit style lookup stops at the template boundary. The same style in `Application.Resources` would apply inside templates too — a common cause of "red text everywhere".

## Fluent

Since .NET 9 WPF has a Windows 11 style theme. It is enabled with the `ThemeMode` property of the application or a window: `Light`, `Dark`, `System`; the default `None` keeps the old look. .NET 10 added styles for more controls, but the code API is still experimental: the compiler reports `WPF0001` until it is suppressed in the project (`<NoWarn>WPF0001</NoWarn>`).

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

Assigning `ThemeMode` attached the `Fluent.Dark.xaml` dictionary by itself. In markup the same is the `ThemeMode="System"` attribute on `Application`. Your styles without `BasedOn` replace the theme style entirely, and the control returns to the old look.

## Best practices

- Colors and brushes in separate theme dictionaries, styles refer to them with `DynamicResource`.
- Do not put implicit `TextBlock` styles into `Application.Resources`.
- Respect the system high contrast theme: use `SystemColors` with `DynamicResource`.

## Common mistakes

- ❌ `StaticResource` for theme-dependent values → ✅ `DynamicResource`.
- ❌ Your style with Fluent without `BasedOn` → ✅ inherit the theme style.
- ❌ One huge `App.xaml` → ✅ dictionaries by purpose.

## Comparison with other tracks

An implicit style is like a CSS tag selector and a keyed one like a class, but WPF has no cascade of several classes: an element has one `Style`.

## Related materials

- [10 · Templates](../10-templates/advanced.en.md)

## Sources

- [Merged resource dictionaries](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/systems/xaml-resources-merged-dictionaries)
- [What's new in WPF for .NET 9](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net90)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
