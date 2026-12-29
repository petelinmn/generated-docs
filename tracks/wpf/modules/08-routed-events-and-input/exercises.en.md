---
title: "Exercises: Events and input"
lang: en
track: wpf
kind: module
doc: exercises
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Events and input

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 An action bar

**Task:** one handler on a panel prints the action from the `Tag` of the pressed button.

**Expected result:**

```text
Toolbar: sender = StackPanel, source = PayButton, action = pay
```

<details><summary>Hint</summary>

`Button.Click`, `e.Source`.

</details>

<details><summary>Solution</summary>

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel x:Name="Toolbar" Button.Click="OnToolbarClick">
        <Button x:Name="PayButton" Content="Pay" Tag="pay" />
        <Button x:Name="ShipButton" Content="Ship" Tag="ship" />
    </StackPanel>
</Window>
```

```csharp
private void OnToolbarClick(object sender, RoutedEventArgs e)
{
    var button = (Button)e.OriginalSource;
    Console.WriteLine($"Toolbar: sender = {sender.GetType().Name}, source = {button.Name}, action = {button.Tag}");
}
```

</details>

## 2. 🟡 Digits only

**Task:** a quantity box does not accept letters from the keyboard.

**Expected result:**

```text
Quantity box: 42
```

<details><summary>Hint</summary>

`PreviewTextInput`, `Handled`.

</details>

<details><summary>Solution</summary>

```csharp
private void OnQuantityInput(object sender, TextCompositionEventArgs e) =>
    e.Handled = !e.Text.All(char.IsAsciiDigit);
```

</details>

## 3. 🔴 Your own event

**Task:** an order row raises a bubbling `Approved` event caught by the list.

**Expected result:**

```text
parent handler: ORD-1001
```

<details><summary>Hint</summary>

`EventManager.RegisterRoutedEvent`.

</details>

<details><summary>Solution</summary>

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class OrderRow : TextBlock
{
    public static readonly RoutedEvent ApprovedEvent = EventManager.RegisterRoutedEvent(
        "Approved", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(OrderRow));

    static OrderRow() =>
        EventManager.RegisterClassHandler(typeof(OrderRow), ApprovedEvent,
            new RoutedEventHandler((_, _) => Console.WriteLine("class handler")));

    public event RoutedEventHandler Approved
    {
        add => AddHandler(ApprovedEvent, value);
        remove => RemoveHandler(ApprovedEvent, value);
    }

    public void Approve() => RaiseEvent(new RoutedEventArgs(ApprovedEvent, this));
}
```

</details>
