---
title: "Exercises: Templates"
lang: en
track: wpf
kind: module
doc: exercises
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Templates

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A rounded button

**Task:** a rounded button template that respects `Background` and `Padding`.

**Expected result:**

```text
root=Border
```

<details><summary>Hint</summary>

`TemplateBinding`, `ContentPresenter`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 An order row

**Task:** show a name and a total in a list without assigning `ItemTemplate`.

**Expected result:**

```text
List:    Anna | 120.00 | Boris | 75.50
```

<details><summary>Hint</summary>

`DataTemplate DataType`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Large orders

**Task:** orders above 1000 are shown with another template.

**Expected result:**

```text
VIP: Boris (Bold)
```

<details><summary>Hint</summary>

`DataTemplateSelector`.

</details>

<details><summary>Solution</summary>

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

</details>
