---
title: "Layout: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How a pass works

The parent calls `Measure(availableSize)` on an element. The method accounts for `Visibility`, `Margin`, `Width`, `MinWidth`, `MaxWidth`, `LayoutTransform` and calls `MeasureOverride`, where the element measures its children and returns the desired size. It is stored in `DesiredSize` (including `Margin`). Then the parent calls `Arrange(rect)` and the element `ArrangeOverride(finalSize)`. The whole tree is measured first, then arranged.

A pass does not run immediately after a property change: the element is marked invalid (`InvalidateMeasure`, `InvalidateArrange`), and the dispatcher runs layout later, once for all changes. `UpdateLayout()` forces it at once; it is expensive in loops.

## A custom panel

A panel derives from `Panel` and overrides both methods.

`LoggingPanel.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

/// <summary>Stacks children vertically and logs both layout passes.</summary>
public class LoggingPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        Console.WriteLine($"{Name} measure: available = {availableSize}");
        double width = 0, height = 0;

        foreach (UIElement child in InternalChildren)
        {
            child.Measure(new Size(availableSize.Width, double.PositiveInfinity));
            width = Math.Max(width, child.DesiredSize.Width);
            height += child.DesiredSize.Height;
        }

        Console.WriteLine($"{Name} measure: desired = {width},{height}");
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Console.WriteLine($"{Name} arrange: final = {finalSize}");
        double y = 0;

        foreach (UIElement child in InternalChildren)
        {
            child.Arrange(new Rect(0, y, finalSize.Width, child.DesiredSize.Height));
            y += child.DesiredSize.Height;
        }

        return finalSize;
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid Width="300" Height="200">
        <local:LoggingPanel x:Name="Lines" VerticalAlignment="Top">
            <Border Width="120" Height="30" />
            <Border Width="200" Height="40" Margin="0,10" />
        </local:LoggingPanel>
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
            Console.WriteLine("--- child becomes taller");
            ((FrameworkElement)Lines.Children[0]).Height = 50;
            UpdateLayout();
            Console.WriteLine($"Panel height: {Lines.ActualHeight}");
        };
    }

}
```

```text
Lines measure: available = 300,200
Lines measure: desired = 200,90
Lines arrange: final = 300,90
--- child becomes taller
Lines measure: available = 300,200
Lines measure: desired = 200,110
Lines arrange: final = 300,110
Panel height: 110
```

- The panel got an available size of 300×200 and asked for 200×90: the width of the widest child and the sum of heights with margins.
- `Arrange` received width 300: the panel is stretched horizontally.
- Changing a child's height invalidated the panel layout by itself.
- Rules: call both `Measure` and `Arrange` for every child; never return infinity from `MeasureOverride`, even if it arrives in `availableSize`; declare layout-affecting properties with the `AffectsMeasure` flag ([module 07](../07-dependency-properties/basics.en.md)).

## Reference

| Property | Default | Meaning |
|---|---|---|
| `Width`, `Height` | `NaN` (`Auto`) | explicit size |
| `MinWidth`, `MaxWidth` | `0`, ∞ | bounds; `MinWidth` wins a conflict |
| `Margin` | `0` | outer space |
| `HorizontalAlignment`, `VerticalAlignment` | `Stretch` | position inside the slot |
| `UseLayoutRounding` | `False` | round sizes to whole device pixels |
| `SnapsToDevicePixels` | `False` | align edges when rendering |
| `ClipToBounds` | `False` | clip children to bounds |
| `Window.SizeToContent` | `Manual` | size the window to content |

`Width` versus bounds: `MaxWidth` is applied first, then `MinWidth`, so `MinWidth` is stronger. At fractional display scales thin lines may blur; `UseLayoutRounding="True"` on the window root fixes it.

## Pitfalls

1. **Infinite room.** `StackPanel`, `Auto`, `ScrollViewer`, `Canvas` measure children with an infinite size: wrapping and scrolling inside do not work.
2. **`ActualWidth` = 0** in the constructor and for collapsed elements.
3. **A `Canvas` without a size** shows its children but has zero size and does not take part in stretching neighbours.
4. **`*` inside an infinite size** behaves like `Auto`: there is nothing to split.
5. **`Hidden` takes room**, `Collapsed` does not.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| nested `StackPanel`s | quick to write | deep tree, no alignment |
| one `Grid` | flat tree | row and column numbers need upkeep |
| custom panel | exact algorithm, fewer elements | your own code and tests |

## Code review

A change from a PR: two order lists side by side. The markup under review is the first column of the example from the [basics](basics.en.md#stackpanel-and-lists):

```xml
<StackPanel>
    <ListBox x:Name="InStack" />
</StackPanel>
```

| Where | Severity | Comment |
|---|---|---|
| `ListBox` in `StackPanel` | high | no scrolling, rows beyond the window edge are unreachable |
| same | high | virtualization is off: 1000 containers instead of 10 |

The fix:

```xml
<Grid Grid.Column="1">
    <ListBox x:Name="InGrid" />
</Grid>
```

```text
InStack: height=19964, item containers created=1000
InGrid: height=200, item containers created=10
```

## Code review checklist

- No lists or `ScrollViewer` inside `StackPanel` or `Auto` rows.
- Placement is done by panels, not large margins.
- No rigid sizes on elements with text.
- Long text wraps or is trimmed (`TextTrimming`) deliberately.
- A custom panel calls `Measure` and `Arrange` for every child.
- `UpdateLayout()` is not called in a loop.

## Interview questions

**1. Name the two layout passes.**

<details><summary>Answer</summary>

Measure collects desired sizes, Arrange assigns rectangles.

</details>

**2. How do `Width`, `DesiredSize` and `ActualWidth` differ?**

<details><summary>Answer</summary>

The set value; the request after Measure including `Margin`; the final size after Arrange without `Margin`.

</details>

**3. Trick: why does a `ScrollViewer` not scroll?**

<details><summary>Answer</summary>

The parent gave it infinite room along the scrolling axis, so it grew to its content.

</details>

**4. How does `*` work?**

<details><summary>Answer</summary>

What remains after fixed and `Auto` is split in proportion to the weights.

</details>

**5. How do you align columns of two different `Grid`s?**

<details><summary>Answer</summary>

`SharedSizeGroup` and `Grid.IsSharedSizeScope` on a common ancestor.

</details>

**6. `RenderTransform` vs `LayoutTransform`?**

<details><summary>Answer</summary>

The first only draws differently, the second changes sizes and triggers layout.

</details>

**7. What do you override in a custom panel?**

<details><summary>Answer</summary>

`MeasureOverride`, `ArrangeOverride`.

</details>

**8. Trick: may `MeasureOverride` return infinity?**

<details><summary>Answer</summary>

No: it is an exception. Infinity is allowed only in the incoming `availableSize`.

</details>

**9. When does layout run after a property change?**

<details><summary>Answer</summary>

Later, through the dispatcher, once for all accumulated changes; `UpdateLayout` runs it immediately.

</details>

**10. What is virtualization and when is it lost?**

<details><summary>Answer</summary>

Creating elements only for visible rows; lost with unlimited height, outer scrolling, or a replaced panel.

</details>

## Cheat sheet

```text
Grid: fixed | Auto | *
StackPanel/Auto/ScrollViewer/Canvas -> infinite size for children
Hidden keeps room, Collapsed does not
RenderTransform: cheap, no layout; LayoutTransform: layout
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)
- [02 · XAML: expert](../02-xaml/expert.en.md)

## Sources

- [Layout](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/layout)
- [FrameworkElement.MeasureOverride](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement.measureoverride)
- [UIElement.UseLayoutRounding](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement.uselayoutrounding)
