---
title: "Упражнения: Ресурсы, стили, триггеры"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Ресурсы, стили, триггеры

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Основной стиль кнопки

**Задача:** общий стиль кнопок (отступ 4, `MinWidth` 100) и наследующий его жирный стиль `Primary`.

**Ожидаемый результат:**

```text
Save    MinWidth=100  Margin=4  Bold
```

<details><summary>Подсказка</summary>

`BasedOn="{StaticResource {x:Type Button}}"`.

</details>

<details><summary>Решение</summary>

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style TargetType="Button">
            <Setter Property="Margin" Value="4" />
            <Setter Property="MinWidth" Value="100" />
        </Style>
        <Style x:Key="Primary" TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
        <Style x:Key="Lonely" TargetType="Button">
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
    </Window.Resources>
    <StackPanel>
        <Button x:Name="Plain" Content="Cancel" />
        <Button x:Name="Save" Content="Save" Style="{StaticResource Primary}" />
        <Button x:Name="NoBase" Content="Delete" Style="{StaticResource Lonely}" />
        <ToggleButton x:Name="Toggle" Content="Pin" />
    </StackPanel>
</Window>
```

</details>

## 2. 🟡 Цвет заказа

**Задача:** оплаченный заказ зелёный, неоплаченный просроченный — красный.

**Ожидаемый результат:**

```text
paid             status=#FF008000
```

<details><summary>Подсказка</summary>

`DataTrigger`, `MultiDataTrigger`.

</details>

<details><summary>Решение</summary>

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style x:Key="Status" TargetType="TextBlock">
            <Setter Property="Foreground" Value="Black" />
            <Style.Triggers>
                <DataTrigger Binding="{Binding Paid}" Value="True">
                    <Setter Property="Foreground" Value="Green" />
                </DataTrigger>
                <MultiDataTrigger>
                    <MultiDataTrigger.Conditions>
                        <Condition Binding="{Binding Paid}" Value="False" />
                        <Condition Binding="{Binding Overdue}" Value="True" />
                    </MultiDataTrigger.Conditions>
                    <Setter Property="Foreground" Value="Red" />
                </MultiDataTrigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="Status" Text="ORD-1001" Style="{StaticResource Status}" />
        <TextBlock x:Name="Fixed" Text="ORD-1001" Style="{StaticResource Status}" Foreground="Gray" />
    </StackPanel>
</Window>
```

</details>

## 3. 🔴 Смена темы

**Задача:** переключите светлый словарь на тёмный во время работы.

**Ожидаемый результат:**

```text
Dark:  dynamic=#FF000000
```

<details><summary>Подсказка</summary>

`MergedDictionaries`, `DynamicResource`.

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

</details>
