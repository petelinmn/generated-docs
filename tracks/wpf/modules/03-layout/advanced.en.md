---
title: "Layout: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Visibility and transforms

`Visibility` has three values: `Visible`, `Hidden` (invisible but takes room) and `Collapsed` (invisible and takes no room). Transforms also come in two kinds: `RenderTransform` is applied after layout, `LayoutTransform` takes part in it.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel x:Name="Root" Width="300" Height="300">
        <Border x:Name="A" Height="40" />
        <Border x:Name="B" Height="40" />
        <Border x:Name="C" Height="40" />
    </StackPanel>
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
        ContentRendered += (_, _) =>
        {
            Show("all visible");
            A.Visibility = Visibility.Hidden;
            Show("A hidden");
            A.Visibility = Visibility.Collapsed;
            Show("A collapsed");
            A.Visibility = Visibility.Visible;

            A.RenderTransform = new System.Windows.Media.ScaleTransform(1, 2);
            Show("A RenderTransform x2");
            A.RenderTransform = null;
            A.LayoutTransform = new System.Windows.Media.ScaleTransform(1, 2);
            Show("A LayoutTransform x2");
        };
    }

    private void Show(string title)
    {
        UpdateLayout();
        double y = B.TranslatePoint(new Point(0, 0), Root).Y;
        Console.WriteLine($"{title,-22} B.y={y,-3} A.ActualHeight={A.ActualHeight} A.DesiredSize={A.DesiredSize}");
    }
}
```

```text
all visible            B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A hidden               B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A collapsed            B.y=0   A.ActualHeight=0 A.DesiredSize=0,0
A RenderTransform x2   B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A LayoutTransform x2   B.y=80  A.ActualHeight=40 A.DesiredSize=0,80
```

`B` moves only with `Collapsed` and `LayoutTransform`. `RenderTransform` stretched the picture of `A` over its neighbour without changing sizes, so it is cheaper and fits animation.

## Shared sizes and Canvas

Columns of different `Grid` panels can be aligned to the widest one: a common `SharedSizeGroup` plus `Grid.IsSharedSizeScope="True"` on a common ancestor. `Canvas` places elements by coordinates and gets no size from its content.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel Grid.IsSharedSizeScope="True" Width="400">
        <Grid x:Name="First">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto" SharedSizeGroup="Label" />
                <ColumnDefinition />
            </Grid.ColumnDefinitions>
            <TextBlock Text="Id" />
        </Grid>
        <Grid x:Name="Second">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto" SharedSizeGroup="Label" />
                <ColumnDefinition />
            </Grid.ColumnDefinitions>
            <Border Width="150" Height="10" HorizontalAlignment="Left" />
        </Grid>
        <Canvas x:Name="Free" Background="White">
            <Border x:Name="Badge" Canvas.Left="500" Width="50" Height="50" Background="Red" />
        </Canvas>
    </StackPanel>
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
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"Label columns: {First.ColumnDefinitions[0].ActualWidth} and {Second.ColumnDefinitions[0].ActualWidth}");
            Console.WriteLine($"Canvas: {Free.ActualWidth}x{Free.ActualHeight}, badge {Badge.ActualWidth}x{Badge.ActualHeight}");
        };
    }

}
```

```text
Label columns: 150 and 150
Canvas: 400x0, badge 50x50
```

The column with the `Id` label got width 150 — by the content of the second grid. The `Canvas` has height 0, yet the badge on it is visible outside its bounds: `Canvas` does not clip children unless `ClipToBounds="True"` is set.

## Scrolling and text wrapping

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel Width="300" Height="200">
        <ScrollViewer x:Name="Scroll">
            <Border Height="1000" />
        </ScrollViewer>
        <StackPanel Orientation="Horizontal">
            <TextBlock x:Name="InRow" TextWrapping="Wrap" Text="A long delivery comment that does not fit into three hundred units of width at all" />
        </StackPanel>
        <TextBlock x:Name="InColumn" TextWrapping="Wrap" Text="A long delivery comment that does not fit into three hundred units of width at all" />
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
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"ScrollViewer: viewport={Scroll.ViewportHeight}, scrollable={Scroll.ScrollableHeight}");
            Console.WriteLine($"Wrap in horizontal StackPanel: width={InRow.ActualWidth > 300}, one line={InRow.ActualHeight < 20}");
            Console.WriteLine($"Wrap in vertical StackPanel: width<=300 {InColumn.ActualWidth <= 300}, one line={InColumn.ActualHeight < 20}");
        };
    }
}
```

```text
ScrollViewer: viewport=1000, scrollable=0
Wrap in horizontal StackPanel: width=True, one line=True
Wrap in vertical StackPanel: width<=300 True, one line=False
```

The window height is 200, but the `ScrollViewer` in a `StackPanel` got the whole content height (1000), so there is nothing to scroll. Text with `TextWrapping="Wrap"` in a horizontal `StackPanel` does not wrap: the width there is unlimited. The same happens in an `Auto` column. One rule: wrapping and scrolling work only when the size is bounded.

## List virtualization

`ListBox`, `ListView` and `DataGrid` create elements only for visible rows (`VirtualizingStackPanel`). Virtualization is lost with unlimited height (as in the [basic example](basics.en.md#stackpanel-and-lists)), an outer `ScrollViewer`, or replacing the list panel with `StackPanel` or `WrapPanel`. More in [module 11](../11-items-and-collections/advanced.en.md).

## Best practices

- One `Grid` for the window skeleton instead of many nested `StackPanel`s.
- `MinWidth` and `MaxWidth` instead of a rigid `Width`.
- A `GridSplitter` in its own `Auto` column so the user can change proportions.
- Check the window at 150% scale and with long strings.

## Common mistakes

- ❌ A `ScrollViewer` around a list → ✅ the list scrolls itself.
- ❌ `Hidden` where the room must be released → ✅ `Collapsed`.
- ❌ Animating `Width` or `LayoutTransform` → ✅ `RenderTransform` where possible.

## Comparison with other tracks

`Grid` with `*` is close to CSS Grid with the `fr` unit, `StackPanel` to flexbox without shrinking. [Unity UI Toolkit](../../../unity/modules/06-ui/basics.en.md) builds layout on the flexbox model.

## Related materials

- [02 · XAML: advanced](../02-xaml/advanced.en.md)
- [01 · First application](../01-first-app/advanced.en.md)

## Sources

- [Panels overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview)
- [Optimizing performance: controls](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-controls)
- [Transforms overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/transforms-overview)
