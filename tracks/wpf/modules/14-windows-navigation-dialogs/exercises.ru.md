---
title: "Упражнения: Окна, навигация и диалоги"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Окна, навигация и диалоги

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Диалог заказа

**Задача:** диалог с полем имени, кнопками OK и Cancel, реагирующими на Enter и Esc.

**Ожидаемый результат:**

```text
Ok: ShowDialog=True, name=Anna
```

<details><summary>Подсказка</summary>

`IsDefault`, `IsCancel`, `DialogResult`.

</details>

<details><summary>Решение</summary>

```xml
<Window x:Class="OrderDesk.OrderDialog"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order" SizeToContent="WidthAndHeight" WindowStartupLocation="CenterOwner"
        ShowInTaskbar="False">
    <StackPanel Margin="12" MinWidth="200">
        <TextBox x:Name="Customer" />
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
            <Button x:Name="Ok" Content="OK" IsDefault="True" Click="Ok_Click" MinWidth="70" />
            <Button x:Name="Cancel" Content="Cancel" IsCancel="True" MinWidth="70" Margin="8,0,0,0" />
        </StackPanel>
    </StackPanel>
</Window>
```
```csharp
using System.Windows;

namespace OrderDesk;

public partial class OrderDialog : Window
{
    public OrderDialog() => InitializeComponent();

    public string CustomerName => Customer.Text;

    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
```

</details>

## 2. 🟡 Несохранённые данные

**Задача:** не закрывать окно, пока данные не сохранены.

**Ожидаемый результат:**

```text
after first Close: visible=True
```

<details><summary>Подсказка</summary>

`Closing`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private bool _unsaved = true;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
        Closed += (_, _) => Console.WriteLine("Closed");
        ContentRendered += (_, _) =>
        {
            Close();
            Console.WriteLine($"after first Close: visible={IsVisible}");
            _unsaved = false;
            Close();
        };
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        e.Cancel = _unsaved;
        Console.WriteLine($"Closing, cancel={e.Cancel}");
    }
}
```

</details>

## 3. 🔴 Две страницы

**Задача:** перейдите на страницу деталей и назад.

**Ожидаемый результат:**

```text
navigated: Details, CanGoBack=True
```

<details><summary>Подсказка</summary>

`Frame.Navigate`, `GoBack`, `Navigated`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace OrderDesk;

public class ListPage : Page
{
    public ListPage() => Title = "Orders";
}

public class DetailsPage : Page
{
    public DetailsPage() => Title = "Details";
}

public partial class MainWindow : Window
{
    private readonly Queue<Action> _steps = new();

    public MainWindow()
    {
        InitializeComponent();
        Host.Navigated += (_, e) =>
        {
            Console.WriteLine($"navigated: {((Page)e.Content).Title}, CanGoBack={Host.CanGoBack}");
            if (_steps.TryDequeue(out var next))
                Dispatcher.BeginInvoke(next);
        };
        _steps.Enqueue(() => Host.Navigate(new DetailsPage()));
        _steps.Enqueue(() => Host.GoBack());
        Host.Navigate(new ListPage());
    }
}
```

</details>
