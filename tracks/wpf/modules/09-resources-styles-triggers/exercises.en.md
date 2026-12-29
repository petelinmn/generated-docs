---
title: "Exercises: Resources, styles, triggers"
lang: en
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

# Exercises: Resources, styles, triggers

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A primary button style

**Task:** a common button style (margin 4, `MinWidth` 100) and a bold `Primary` style inheriting it.

**Expected result:**

```text
Save    MinWidth=100  Margin=4  Bold
```

<details><summary>Hint</summary>

`BasedOn="{StaticResource {x:Type Button}}"`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Order color

**Task:** a paid order is green, an unpaid overdue one red.

**Expected result:**

```text
paid             status=#FF008000
```

<details><summary>Hint</summary>

`DataTrigger`, `MultiDataTrigger`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Theme switching

**Task:** switch the light dictionary to the dark one at run time.

**Expected result:**

```text
Dark:  dynamic=#FF000000
```

<details><summary>Hint</summary>

`MergedDictionaries`, `DynamicResource`.

</details>

<details><summary>Solution</summary>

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
