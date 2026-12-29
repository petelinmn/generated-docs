---
title: "Items and collections: advanced"
lang: en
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

# Items and collections: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What a list consists of

For each object an `ItemsControl` creates a **container** (`ListBoxItem`, `ContentPresenter` and so on) and lays the containers out with a panel. Both parts are configurable: `ItemsPanel` and `ItemContainerStyle`.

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

`CollectionViewSource` declares a sorted view right in markup; it is a separate view that does not affect other lists of the same collection.

## Virtualization

**Virtualization** means creating containers for visible rows only. `ListBox`, `ListView` and `DataGrid` have it on by default.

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

Without virtualization all 2000 containers were created. Virtualization is lost by: replacing `ItemsPanel` with a non-virtualizing panel, putting the list inside a `ScrollViewer` or `StackPanel` (infinite height, see [layout](../03-layout/advanced.en.md)), adding item containers directly. `VirtualizingPanel.VirtualizationMode="Recycling"` reuses containers instead of creating new ones.

## Changes from a background thread

A collection bound to a list cannot be modified from another thread by default.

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

`EnableCollectionSynchronization` tells WPF which lock guards the collection; the writing code must take the same lock. It has to be called on the UI thread before background changes start. More about threads in [13 · Threading and async](../13-threading-and-async/basics.en.md).

## Best practices

- Do not break virtualization in long lists.
- Wrap a batch of view changes in `using (view.DeferRefresh())`.
- For re-sorting on property changes use `ICollectionViewLiveShaping` (`IsLiveSorting`, `IsLiveFiltering`).

## Common mistakes

- ❌ A list inside a `ScrollViewer`.
- ❌ Looking for the container of an invisible row: it is `null`.
- ❌ Keeping state in row controls while containers are recycled.

## Comparison with other tracks

Container recycling solves the same task as windowed lists on the web and `<Virtualize>` in [Blazor](../../../blazor/overview.en.md).

## Related materials

- [17 · Performance](../17-performance/advanced.en.md)

## Sources

- [Optimize control performance](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-controls)
- [BindingOperations.EnableCollectionSynchronization](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.bindingoperations.enablecollectionsynchronization)
