---
title: "Graphics and animation: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Graphics and animation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Layout](../03-layout/basics.en.md), [07 · Dependency properties](../07-dependency-properties/basics.en.md) · **Time:** ~1 h

## What this module is about

The manager wants a sales chart in **OrderDesk** and new orders sliding in smoothly. WPF can both draw vector graphics and animate properties without timers.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Shapes and animation

WPF graphics are **vector** and **retained**: you describe objects and the system repaints them itself. Shapes (`Rectangle`, `Ellipse`, `Path`) are ordinary elements with events and layout. A **geometry** (`Path.Data`) describes an outline in a mini-language: `M` move, `L` line, `Z` close.

An **animation** changes a dependency property over time: you give a target value and a duration, not frames.

```mermaid
flowchart LR
    B["base value"] --> A["animation"] --> V["effective value<br>shown on screen"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Canvas>
        <Rectangle x:Name="Box" Width="50" Height="20" Fill="SteelBlue" Canvas.Left="10" Canvas.Top="10">
            <Rectangle.RenderTransform>
                <TranslateTransform x:Name="Move" />
            </Rectangle.RenderTransform>
        </Rectangle>
        <Path x:Name="Arrow" Stroke="Black" Data="M 0,0 L 40,0 40,30 Z" Canvas.Top="60" />
    </Canvas>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += async (_, _) =>
        {
            Console.WriteLine($"path bounds: {Arrow.Data.Bounds}, frozen: {Arrow.Data.IsFrozen}");

            var grow = new DoubleAnimation(200, TimeSpan.FromMilliseconds(200));
            Box.BeginAnimation(WidthProperty, grow);
            await Task.Delay(600);
            Box.Width = 80;
            Console.WriteLine($"held:     Width={Box.Width}, base={Box.GetAnimationBaseValue(WidthProperty)}");
            Box.BeginAnimation(WidthProperty, null);
            Console.WriteLine($"removed:  Width={Box.Width}");

            var slide = new DoubleAnimation(0, 100, TimeSpan.FromMilliseconds(200))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop,
            };
            slide.Completed += (_, _) => Console.WriteLine($"completed: X={Move.X}");
            Move.BeginAnimation(TranslateTransform.XProperty, slide);

            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            Console.WriteLine($"ease-out at 0.5 = {ease.Ease(0.5)}");
        };
    }
}
```

```text
path bounds: 0,0,40,30, frozen: True
held:     Width=200, base=80
removed:  Width=80
ease-out at 0.5 = 0.875
completed: X=0
```

- Geometry from markup is [frozen](../07-dependency-properties/advanced.en.md) (`IsFrozen`) — it cannot be changed but is cheap.
- After finishing, an animation by default **holds** the value (`FillBehavior.HoldEnd`): assigning `Width = 80` changed only the base value, the screen kept 200.
- `BeginAnimation(..., null)` removes the animation and the base value shows.
- With `FillBehavior.Stop` the property returned to the base 0 (the `completed` line prints after the easing line: the animation is asynchronous).
- The `CubicEase` easing function covers 87.5% of the way at half time.

## When to use

| Task | Tool |
|---|---|
| icons, simple diagrams | `Path`, shapes |
| thousands of points | `OnRender` or `DrawingVisual` |
| pixels | `WriteableBitmap` |
| smooth transitions | animations and `Storyboard` |
| ready charts with axes | a third-party library |

To move and scale animate a `RenderTransform`, not `Margin` or `Width`: a transform does not trigger layout.

## Try it yourself

<details><summary>Change <code>CubicEase</code> to <code>EaseIn</code>. What does the easing line print?</summary>

`0.125`: the motion starts slowly.

</details>

<details><summary>Why does <code>Width = 80</code> "not work" after an animation?</summary>

An animated value beats a local one until the animation is removed.

</details>

## Beginner mistakes

- ❌ Assigning a property after an animation → ✅ remove the animation or use `FillBehavior.Stop` with the base value set beforehand.
- ❌ Animating `Margin` → ✅ a `TranslateTransform`.
- ❌ A timer moving an element → ✅ an animation.

## Summary

- Graphics are vector; the system repaints objects.
- An animation overrides the base value.
- Transforms are cheaper than size changes.

**Next:** the list lags and memory grows — [17 · Performance](../17-performance/basics.en.md).

## Related materials

- [Windows Forms: GDI+ drawing](../../../winforms/modules/12-drawing/basics.en.md)
- [07 · Dependency properties: precedence](../07-dependency-properties/advanced.en.md)

## Sources

- [Shapes and basic drawing](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/shapes-and-basic-drawing-in-wpf-overview)
- [Animation overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/animation-overview)
