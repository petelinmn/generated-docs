---
title: "Exercises: layout"
lang: en
track: wpf
kind: module
doc: exercises
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: layout

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A button in the corner

**Task:** in a 400×200 `Grid` put a 100×30 button in the bottom right corner with a margin of 10.

**Expected result:**

```text
Corner   x=290  y=160  width=100  height=30
```

<details><summary>Hint</summary>

`HorizontalAlignment`, `VerticalAlignment`, `Margin`.

</details>

<details><summary>Solution</summary>

```xml
<Button x:Name="Corner" Content="Save" Width="100" Height="30" Margin="0,0,10,10"
        HorizontalAlignment="Right" VerticalAlignment="Bottom" />
```

400 − 100 − 10 = 290, 200 − 30 − 10 = 160.

</details>

## 2. 🟡 Window skeleton

**Task:** in a 400×200 `DockPanel`: a 30-high toolbar on top and a 20-high status bar at the bottom across the full width, a 100-wide menu on the left, the rest is content.

**Expected result:**

```text
Toolbar  x=0    y=0    width=400  height=30
Status   x=0    y=180  width=400  height=20
Menu     x=0    y=30   width=100  height=150
Content  x=100  y=30   width=300  height=150
```

<details><summary>Hint</summary>

The declaration order.

</details>

<details><summary>Solution</summary>

```xml
<DockPanel x:Name="Root" Width="400" Height="200">
    <Border x:Name="Toolbar" DockPanel.Dock="Top" Height="30" />
    <Border x:Name="Status" DockPanel.Dock="Bottom" Height="20" />
    <Border x:Name="Menu" DockPanel.Dock="Left" Width="100" />
    <Border x:Name="Content" />
</DockPanel>
```

The last element fills the rest.

</details>

## 3. 🔴 Custom panel

**Task:** write a panel that stacks elements vertically across its full width; two `Border`s 120×30 and 200×40 (10 margin top and bottom) give a desired size of 200,90.

**Expected result:**

```text
Lines measure: desired = 200,90
```

<details><summary>Hint</summary>

`MeasureOverride`, `ArrangeOverride`, `InternalChildren`.

</details>

<details><summary>Solution</summary>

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

Heights add up, the width is the largest; `Margin` is already part of `DesiredSize`.

</details>

