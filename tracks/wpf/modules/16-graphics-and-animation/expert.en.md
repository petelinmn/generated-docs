---
title: "Graphics and animation: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Graphics and animation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it reaches the screen

WPF keeps a tree of visuals with drawing instruction lists. A separate **render thread** with the unmanaged `milcore` component turns them into DirectX calls. The UI thread only updates the tree, so part of the work runs in parallel with it; but property animation values are computed on the UI thread, and a blocked thread stops an animation.

```mermaid
flowchart LR
    U["UI thread: layout, OnRender,<br>animation clocks"] --> T["visual tree + instructions"] --> R["render thread (milcore)"] --> D["DirectX"]
```

`RenderCapability.Tier >> 16` reports the hardware acceleration tier: 0 none, 2 full. `CompositionTarget.Rendering` fires before each frame — for custom loops, and must be unsubscribed.

## Reference

| Type | Purpose |
|---|---|
| `Shape` | element with layout and events |
| `Geometry`, `StreamGeometry` | outline; `StreamGeometry` is the light one |
| `Drawing`, `DrawingImage` | graphics without elements, icons |
| `DrawingVisual` | light visual with hit testing |
| `Brush`: solid, gradient, image, visual, drawing | filling |
| `RenderTransform` / `LayoutTransform` | after / before layout |
| `DoubleAnimation`, `ColorAnimation`, `…UsingKeyFrames` | animation by type |
| `EasingFunction` | `CubicEase`, `BounceEase`, `ElasticEase`, … |

## Pitfalls

1. An animation holds the value after it ends.
2. A local assignment is invisible under an animation.
3. `LayoutTransform` triggers layout, `RenderTransform` does not.
4. Changing an array or list does not repaint an element.
5. A frozen object cannot be animated: use a copy (`Clone`).
6. An `Effect` (shadow, blur) over large areas is expensive.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `Shape` elements | simple, events | heavy in thousands |
| `OnRender` | one element | no events per object, full redraw |
| `DrawingVisual` | many objects cheaply | a host must be written |
| `WriteableBitmap` | pixel control | not vector |

## Code review checklist

- Drawing resources are frozen and reused.
- Transforms and opacity are animated, not sizes.
- `CompositionTarget.Rendering` subscriptions are removed.
- Value holding by animations is accounted for.
- Thousands of shapes are not elements.
- Graphics scale at high DPI.

## Interview questions

**1. What is retained mode?**

<details><summary>Answer</summary>

The system keeps the scene description and repaints itself.

</details>

**2. `Shape` vs `DrawingVisual`?**

<details><summary>Answer</summary>

An element with layout and events versus a light visual.

</details>

**3. What does `OnRender` do?**

<details><summary>Answer</summary>

Records drawing instructions.

</details>

**4. What is `FillBehavior`?**

<details><summary>Answer</summary>

Whether to hold the value after an animation.

</details>

**5. What is easing for?**

<details><summary>Answer</summary>

Non-uniform, natural motion.

</details>

**6. `RenderTransform` vs `LayoutTransform`?**

<details><summary>Answer</summary>

The latter takes part in layout.

</details>

**7. What is a render tier?**

<details><summary>Answer</summary>

The level of hardware acceleration.

</details>

**8. Trick: a property does not change after an animation.**

<details><summary>Answer</summary>

The animation holds it; remove with `BeginAnimation(p, null)`.

</details>

**9. How do you save an element to an image?**

<details><summary>Answer</summary>

`RenderTargetBitmap` and an encoder.

</details>

**10. Trick: does an animation run while the UI thread is busy?**

<details><summary>Answer</summary>

Property animations do not: the UI thread computes their values.

</details>

## Cheat sheet

```text
BeginAnimation(prop, anim) / (prop, null); FillBehavior.Stop
OnRender + AffectsRender; Freeze brushes and pens
```

## Related materials

- [17 · Performance: expert](../17-performance/expert.en.md)

## Sources

- [WPF graphics rendering overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/wpf-graphics-rendering-overview)
- [Graphics rendering tiers](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/graphics-rendering-tiers)
