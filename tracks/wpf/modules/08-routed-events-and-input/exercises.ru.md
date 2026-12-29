---
title: "Упражнения: События и ввод"
lang: ru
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

# Упражнения: События и ввод

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Панель действий

**Задача:** один обработчик на панели печатает действие из `Tag` нажатой кнопки.

**Ожидаемый результат:**

```text
Toolbar: sender = StackPanel, source = PayButton, action = pay
```

<details><summary>Подсказка</summary>

`Button.Click`, `e.Source`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Только цифры

**Задача:** поле количества не принимает буквы с клавиатуры.

**Ожидаемый результат:**

```text
Quantity box: 42
```

<details><summary>Подсказка</summary>

`PreviewTextInput`, `Handled`.

</details>

<details><summary>Решение</summary>

```csharp
private void OnQuantityInput(object sender, TextCompositionEventArgs e) =>
    e.Handled = !e.Text.All(char.IsAsciiDigit);
```

</details>

## 3. 🔴 Своё событие

**Задача:** строка заказа поднимает всплывающее событие `Approved`, которое ловит список.

**Ожидаемый результат:**

```text
parent handler: ORD-1001
```

<details><summary>Подсказка</summary>

`EventManager.RegisterRoutedEvent`.

</details>

<details><summary>Решение</summary>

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
