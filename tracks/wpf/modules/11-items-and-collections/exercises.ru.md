---
title: "Упражнения: Списки и коллекции"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Списки и коллекции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Сортировка и фильтр

**Задача:** отсортируйте заказы по имени и скройте заказы дешевле 100.

**Ожидаемый результат:**

```text
filtered Anna, Gleb, Vera  (list: 3)
```

<details><summary>Подсказка</summary>

`SortDescription`, `Filter`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace OrderDesk;

public record Order(string Customer, decimal Total, string City);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var orders = new ObservableCollection<Order>
        {
            new("Vera", 300m, "Kazan"), new("Anna", 1200m, "Moscow"),
            new("Boris", 75m, "Kazan"), new("Gleb", 500m, "Moscow"),
        };
        var view = CollectionViewSource.GetDefaultView(orders);
        List.ItemsSource = orders;
        Show("source", view);
        view.SortDescriptions.Add(new SortDescription(nameof(Order.Customer), ListSortDirection.Ascending));
        Show("sorted", view);
        view.Filter = o => ((Order)o).Total >= 100;
        Show("filtered", view);
        orders.Add(new Order("Boris Jr", 900m, "Kazan"));
        Show("added", view);
        Console.WriteLine($"collection order: {string.Join(", ", orders.Select(o => o.Customer))}");
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Order.City)));
        foreach (CollectionViewGroup group in view.Groups)
            Console.WriteLine($"group {group.Name}: {group.ItemCount}");
    }

    private void Show(string step, ICollectionView view) =>
        Console.WriteLine($"{step,-8} {string.Join(", ", view.Cast<Order>().Select(o => o.Customer))}" +
                          $"  (list: {List.Items.Count})");
}
```

</details>

## 2. 🟡 Плитка заказов

**Задача:** разложите заказы в `WrapPanel` с отступами и сортировкой по убыванию суммы из разметки.

**Ожидаемый результат:**

```text
first: Boris
```

<details><summary>Подсказка</summary>

`CollectionViewSource`, `ItemsPanel`.

</details>

<details><summary>Решение</summary>

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <CollectionViewSource x:Key="Sorted" Source="{Binding}">
            <CollectionViewSource.SortDescriptions>
                <scm:SortDescription xmlns:scm="clr-namespace:System.ComponentModel;assembly=WindowsBase"
                                     PropertyName="Total" Direction="Descending" />
            </CollectionViewSource.SortDescriptions>
        </CollectionViewSource>
    </Window.Resources>
    <ItemsControl x:Name="List" ItemsSource="{Binding Source={StaticResource Sorted}}">
        <ItemsControl.ItemsPanel>
            <ItemsPanelTemplate>
                <WrapPanel />
            </ItemsPanelTemplate>
        </ItemsControl.ItemsPanel>
        <ItemsControl.ItemContainerStyle>
            <Style>
                <Setter Property="FrameworkElement.Margin" Value="4" />
            </Style>
        </ItemsControl.ItemContainerStyle>
    </ItemsControl>
</Window>
```

</details>

## 3. 🔴 Фоновая загрузка

**Задача:** добавляйте строки из фонового потока без исключения.

**Ожидаемый результат:**

```text
with synchronization: added
```

<details><summary>Подсказка</summary>

`EnableCollectionSynchronization`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Data;

namespace OrderDesk;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _plain = [];
    private readonly ObservableCollection<string> _shared = [];
    private readonly object _gate = new();

    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            List.ItemsSource = _plain;
            await Add("without synchronization", _plain);

            BindingOperations.EnableCollectionSynchronization(_shared, _gate);
            List.ItemsSource = _shared;
            await Add("with synchronization", _shared);
            await Task.Delay(200);
            Console.WriteLine($"items in the list: {List.Items.Count}");
        };
    }

    private async Task Add(string title, ObservableCollection<string> target)
    {
        try
        {
            await Task.Run(() =>
            {
                lock (_gate)
                    target.Add("Order 1");
            });
            Console.WriteLine($"{title}: added");
        }
        catch (NotSupportedException e)
        {
            Console.WriteLine($"{title}: {e.GetType().Name}");
        }
    }
}
```

</details>
