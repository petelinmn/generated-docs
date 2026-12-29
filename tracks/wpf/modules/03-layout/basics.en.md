---
title: "Layout: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · XAML](../02-xaml/basics.en.md) · **Time:** ~1 h

## What this module is about

The **OrderDesk** operator resizes the window, changes the display scale, opens an order with a long comment — and the form must not fall apart. For that reason WPF elements are not placed by coordinates but handed to **panels**, which compute sizes and positions. Elements and attached properties are known from [module 02](../02-xaml/basics.en.md); after this module you can build a window that resizes properly.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). Each example replaces the `MainWindow` files. A window with `SizeToContent="WidthAndHeight"` adapts to its content, and the fixed size of the root panel makes the numbers in the output the same on any computer.

Sizes are given in **device-independent units**: 1 unit = 1/96 inch. At 100% display scale it is one pixel, at 150% one and a half.

## Two layout passes

Layout resembles seating guests. First the host asks each how much room they need (**Measure**). Then, knowing the size of the hall, gives each a specific place (**Arrange**). The desired size is a request; the parent assigns the final rectangle.

```mermaid
flowchart TD
    P["Panel (parent)"] -->|"Measure: available size"| C["Child element"]
    C -->|DesiredSize| P
    P -->|"Arrange: rectangle"| C
    C -->|"ActualWidth, ActualHeight"| R["rendering"]
```

So `Width` is what was set and `ActualWidth` is what came out. Before the first pass `ActualWidth` is 0.

## Alignment and margins

Inside its slot an element is positioned by `HorizontalAlignment` and `VerticalAlignment` (`Stretch` by default), and `Margin` keeps a distance outside it. `Padding` is the space inside the element before its content.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid x:Name="Root" Width="400" Height="200">
        <Button x:Name="Stretch" Content="Save" Height="30" VerticalAlignment="Top" />
        <Button x:Name="Left" Content="Save" Width="100" Height="30" Margin="10,40,0,0"
                HorizontalAlignment="Left" VerticalAlignment="Top" />
        <Button x:Name="Center" Content="Save" Width="100" Height="30" />
        <Button x:Name="Corner" Content="Save" Width="100" Height="30" Margin="0,0,10,10"
                HorizontalAlignment="Right" VerticalAlignment="Bottom" />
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
        Console.WriteLine($"Before layout: width={Stretch.ActualWidth}");
        ContentRendered += (_, _) =>
        {
            foreach (FrameworkElement child in Root.Children)
            {
                Report(child, Root);
            }
        };
    }

    private void Report(FrameworkElement element, FrameworkElement root)
    {
        Point p = element.TranslatePoint(new Point(0, 0), root);
        Console.WriteLine($"{element.Name,-8} x={p.X,-4} y={p.Y,-4} width={element.ActualWidth,-4} height={element.ActualHeight}");
    }
}
```

```text
Before layout: width=0
Stretch  x=0    y=0    width=400  height=30
Left     x=10   y=40   width=100  height=30
Center   x=150  y=85   width=100  height=30
Corner   x=290  y=160  width=100  height=30
```

- Before layout the button width is 0: sizes are unknown in the constructor.
- `Stretch` spans the whole width 400: it has no `Width`.
- `Left` sits in the top left corner, shifted by the margin `10,40,0,0` (left, top, right, bottom).
- `Center` is in the middle: `(400 − 100) / 2 = 150`, `(200 − 30) / 2 = 85`. An explicit `Width` with `Stretch` alignment also leads to centring.
- `Corner` keeps 10 from the right and bottom edges.

## Grid: rows and columns

`Grid` is the main panel for forms. A row or column is sized in three ways:

| Value | Size |
|---|---|
| `100` | exactly 100 units |
| `Auto` | by the largest content |
| `*`, `2*` | the remainder, split in the given proportion |

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid x:Name="Root" Width="600" Height="200">
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="100" />
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition Width="*" />
            <ColumnDefinition Width="2*" />
        </Grid.ColumnDefinitions>
        <Border x:Name="Fixed" Grid.Column="0" />
        <Border x:Name="Auto" Grid.Column="1"><Border Width="80" /></Border>
        <Border x:Name="Star" Grid.Column="2" />
        <Border x:Name="Double" Grid.Column="3" />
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
        ContentRendered += (_, _) =>
        {
            Console.WriteLine(string.Join(", ", Root.ColumnDefinitions.Select(c => $"{c.Width} -> {c.ActualWidth}")));
        };
    }

}
```

```text
100 -> 100, Auto -> 80, * -> 140, 2* -> 280
```

Of 600 units the fixed column took 100, `Auto` took 80 for its content, and the remaining 420 split 1 : 2. A cell is chosen with the attached properties `Grid.Row` and `Grid.Column`, spanning with `Grid.RowSpan` and `Grid.ColumnSpan`. A "label — field" form uses `Auto` and `*` columns. Since .NET 10 there is a shorthand: `<Grid ColumnDefinitions="Auto,*" RowDefinitions="Auto,Auto">`.

## DockPanel: a window made of strips

`DockPanel` docks elements to edges one after another; the last one gets the rest (`LastChildFill`, `True` by default).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <DockPanel x:Name="Root" Width="400" Height="200">
        <Border x:Name="Toolbar" DockPanel.Dock="Top" Height="30" />
        <Border x:Name="Status" DockPanel.Dock="Bottom" Height="20" />
        <Border x:Name="Menu" DockPanel.Dock="Left" Width="100" />
        <Border x:Name="Content" />
    </DockPanel>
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
            foreach (FrameworkElement child in Root.Children)
            {
                Report(child, Root);
            }
        };
    }

    private void Report(FrameworkElement element, FrameworkElement root)
    {
        Point p = element.TranslatePoint(new Point(0, 0), root);
        Console.WriteLine($"{element.Name,-8} x={p.X,-4} y={p.Y,-4} width={element.ActualWidth,-4} height={element.ActualHeight}");
    }
}
```

```text
Toolbar  x=0    y=0    width=400  height=30
Status   x=0    y=180  width=400  height=20
Menu     x=0    y=30   width=100  height=150
Content  x=100  y=30   width=300  height=150
```

Order matters: the toolbar and status bar took the full width because they are declared before the menu.

## StackPanel and lists

`StackPanel` puts elements in a row and gives them **unlimited** room along its direction: each gets as much as it asks. That suits buttons but not a list.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid Width="600" Height="200">
        <Grid.ColumnDefinitions>
            <ColumnDefinition />
            <ColumnDefinition />
        </Grid.ColumnDefinitions>
        <StackPanel>
            <ListBox x:Name="InStack" />
        </StackPanel>
        <Grid Grid.Column="1">
            <ListBox x:Name="InGrid" />
        </Grid>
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
        InStack.ItemsSource = Enumerable.Range(1, 1000).Select(i => $"ORD-{i}").ToList();
        InGrid.ItemsSource = InStack.ItemsSource;

        ContentRendered += (_, _) =>
        {
            Report(InStack);
            Report(InGrid);
        };
    }

    private static void Report(ListBox list)
    {
        int containers = Enumerable.Range(0, list.Items.Count)
            .Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);
        Console.WriteLine($"{list.Name}: height={list.ActualHeight:F0}, item containers created={containers}");
    }
}
```

```text
InStack: height=19964, item containers created=1000
InGrid: height=200, item containers created=10
```

The list in the `StackPanel` grew to the height of all thousand rows: there is no scrolling, the excess is clipped by the window, and all thousand items were created. In the `Grid` the list got 200 units, scrolls, and created only the 10 visible rows.

## When to use

| Panel | Fits | Does not fit |
|---|---|---|
| `Grid` | forms, the window skeleton | an unknown number of elements |
| `StackPanel` | a row of buttons, a few fields | lists and anything that must scroll |
| `DockPanel` | menu, toolbar, status bar | a \"label — field\" grid |
| `WrapPanel` | tags and tiles that wrap | strict column alignment |
| `UniformGrid` | equal cells (a keypad) | different sizes |
| `Canvas` | drawing by coordinates | ordinary forms |

[HTML and CSS](../../../blazor/overview.en.md) have the close ideas of flexbox and grid; WinForms more often uses coordinates and `Anchor`.

## Try it yourself

<details>
<summary>In the Grid example make the total width 390 instead of 600. What do the columns become?</summary>

100, 80, 70 and 140: the remaining 210 splits 1 : 2.

</details>

<details>
<summary>In the DockPanel example move Menu to the front. What changes?</summary>

The menu takes the full height 200, and the toolbar and status bar become 300 wide to its right.

</details>

## Beginner mistakes

- ❌ Placing elements with margins like `Margin="237,115,0,0"` → ✅ `Grid` rows and columns.
- ❌ A list inside a `StackPanel` → ✅ a `Grid` cell with `*`.
- ❌ Reading `ActualWidth` in the constructor → ✅ in `Loaded` or `SizeChanged`.
- ❌ Fixed sizes everywhere → ✅ `Auto` and `*`, to survive translation and larger fonts.

## Summary

- A panel first measures its children, then arranges them.
- `Width` is a request, `ActualWidth` the result after layout.
- `Grid` splits room into fixed, `Auto` and `*`.
- `StackPanel` does not limit size along its direction, so scrolling inside it does not work.

**Next:** which elements go into these panels and how their content works — [04 · Controls and content](../04-controls-and-content/basics.en.md).

## Related materials

- [Windows Forms: layout](../../../winforms/modules/03-layout/basics.en.md)
- [02 · XAML](../02-xaml/basics.en.md)
- [UI in Unity](../../../unity/modules/06-ui/basics.en.md)

## Sources

- [Layout](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/layout)
- [Panels overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview)
- [Alignment, margins, and padding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/alignment-margins-and-padding-overview)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
