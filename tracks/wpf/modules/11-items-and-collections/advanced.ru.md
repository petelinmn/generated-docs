---
title: "Списки и коллекции: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 11-items-and-collections
part: 2
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и коллекции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Из чего состоит список

Для каждого объекта `ItemsControl` создаёт **контейнер** (`ListBoxItem`, `ContentPresenter` и т. п.) и раскладывает контейнеры панелью. Настраиваются обе части: `ItemsPanel` и `ItemContainerStyle`.

`MainWindow.xaml`:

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

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OrderDesk;

public record Order(string Customer, decimal Total);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new[] { new Order("Anna", 120m), new Order("Boris", 900m) };
        ContentRendered += (_, _) =>
        {
            var first = (ContentPresenter)List.ItemContainerGenerator.ContainerFromIndex(0);
            Console.WriteLine($"panel: {VisualTreeHelper.GetParent(first).GetType().Name}");
            Console.WriteLine($"container: {first.GetType().Name}, margin={first.Margin}");
            Console.WriteLine($"first: {((Order)first.Content).Customer}");
        };
    }
}
```

```text
panel: WrapPanel
container: ContentPresenter, margin=4,4,4,4
first: Boris
```

`CollectionViewSource` объявляет отсортированное представление прямо в разметке; это отдельное представление, не меняющее другие списки той же коллекции.

## Виртуализация

**Виртуализация** — создавать контейнеры только для видимых строк. У `ListBox`, `ListView` и `DataGrid` она включена по умолчанию.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Grid ColumnDefinitions="*,*">
        <ListBox x:Name="Virtual" />
        <ListBox x:Name="Plain" Grid.Column="1" VirtualizingPanel.IsVirtualizing="False" />
    </Grid>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var items = Enumerable.Range(1, 2_000).Select(i => $"Order {i}").ToList();
        Virtual.ItemsSource = items;
        Plain.ItemsSource = items;
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"virtualizing: {Containers(Virtual) is > 0 and < 100}, containers < 100");
            Console.WriteLine($"disabled:     containers = {Containers(Plain)}");
        };
    }

    private static int Containers(ListBox list) =>
        Enumerable.Range(0, list.Items.Count).Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);
}
```

```text
virtualizing: True, containers < 100
disabled:     containers = 2000
```

Без виртуализации созданы все 2000 контейнеров. Виртуализацию отключают: замена `ItemsPanel` на невиртуализирующую панель, список внутри `ScrollViewer` или `StackPanel` (бесконечная высота, см. [компоновку](../03-layout/advanced.ru.md)), разнородные контейнеры, добавленные напрямую. `VirtualizingPanel.VirtualizationMode="Recycling"` переиспользует контейнеры вместо создания новых.

## Изменения из фонового потока

Коллекцией, привязанной к списку, по умолчанию нельзя управлять из другого потока.

`MainWindow.xaml.cs`:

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

```text
without synchronization: NotSupportedException
with synchronization: added
items in the list: 1
```

`EnableCollectionSynchronization` сообщает WPF, какой замок защищает коллекцию; тот же замок обязан брать и пишущий код. Вызывать его нужно в UI-потоке, до начала изменений из фона. Подробнее о потоках — [13 · Потоки и async](../13-threading-and-async/basics.ru.md).

## Лучшие практики

- Не ломать виртуализацию на длинных списках.
- Для пачки изменений пользоваться `using (view.DeferRefresh())`.
- Для пересортировки при изменении свойств — `ICollectionViewLiveShaping` (`IsLiveSorting`, `IsLiveFiltering`).

## Частые ошибки

- ❌ Список внутри `ScrollViewer`.
- ❌ Искать контейнер невидимой строки: он `null`.
- ❌ Хранить состояние в элементах строки при переиспользовании.

## Сравнение с другими треками

Переиспользование контейнеров решает ту же задачу, что оконные списки в вебе и `<Virtualize>` в [Blazor](../../../blazor/overview.ru.md).

## Связанные материалы

- [17 · Производительность](../17-performance/advanced.ru.md)

## Источники

- [Optimize control performance](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-controls)
- [BindingOperations.EnableCollectionSynchronization](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.bindingoperations.enablecollectionsynchronization)
