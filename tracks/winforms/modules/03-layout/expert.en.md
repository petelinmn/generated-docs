---
title: "Layout: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How layout is computed

A size change, an added control or a property like `Dock` calls the container's `PerformLayout`. It raises `Layout`, and the layout engine (`LayoutEngine`) places the children: by default it applies `Dock` and `Anchor`, table and flow panels have their own. A control's preferred size comes from `GetPreferredSize`.

```mermaid
flowchart LR
    C["change"] --> P["PerformLayout"] --> E["LayoutEngine"] --> S["SetBounds of children"] --> N["nested containers"]
```

## Reference

| Property | Effect |
|---|---|
| `Anchor` | distances to edges |
| `Dock` | `Top`, `Bottom`, `Left`, `Right`, `Fill`, `None` |
| `Margin` | space around a control in flow and table panels |
| `Padding` | space inside a container |
| `AutoSize`, `AutoSizeMode` | size by content: `GrowOnly` or `GrowAndShrink` |
| `MinimumSize`, `MaximumSize` | limits |
| `TableLayoutPanel.SetColumnSpan` | a cell over several columns |
| `FlowLayoutPanel.FlowDirection`, `WrapContents` | direction and wrapping |

## Pitfalls

1. The docking order is the reverse of the order in `Controls`.
2. `Margin` has no effect with `Anchor` and `Dock` in an ordinary container.
3. Without `SuspendLayout` around `AutoScaleDimensions` forms built in code do not scale.
4. `AutoScaleMode.Font` depends on the form font: changing `Font` changes sizes.
5. `Anchor` inside a control whose size is not set yet remembers wrong distances.
6. Percentage rows in an `AutoSize` table have no "remainder" to split.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| coordinates + `Anchor` | exact, cheap | breaks with long captions |
| `TableLayoutPanel` | adapts to content | slower, verbose |
| `PerMonitorV2` | sharp everywhere | needs testing of custom drawing |

## Code review checklist

- The form stretches without manual recalculation.
- `MinimumSize` is set.
- No sizes fixed for a particular text.
- Bulk additions happen between `SuspendLayout` and `ResumeLayout`.
- `AutoScaleMode` and `AutoScaleDimensions` are set.
- Checked at 150% scaling.

## Interview questions

**1. `Anchor` vs `Dock`?**

<details><summary>Answer</summary>

Distances to edges versus sticking to an edge.

</details>

**2. In what order are controls docked?**

<details><summary>Answer</summary>

From the end of the `Controls` collection.

</details>

**3. Why `SuspendLayout`?**

<details><summary>Answer</summary>

To avoid recalculating after every change.

</details>

**4. What is DPI and 100%?**

<details><summary>Answer</summary>

Screen density; 96 DPI.

</details>

**5. `AutoScaleMode.Font` or `Dpi`?**

<details><summary>Answer</summary>

A factor from the font or from the density.

</details>

**6. The default DPI mode?**

<details><summary>Answer</summary>

`SystemAware`.

</details>

**7. What does `FixedPanel` do?**

<details><summary>Answer</summary>

Keeps the chosen half of a `SplitContainer` from stretching.

</details>

**8. Trick: `Fill` took the whole form and the bar is hidden. Why?**

<details><summary>Answer</summary>

It was added after the bar.

</details>

**9. How do you span two columns?**

<details><summary>Answer</summary>

`SetColumnSpan`.

</details>

**10. Trick: a form built in code does not scale at 125%. Why?**

<details><summary>Answer</summary>

`AutoScaleDimensions` and the mode are not set within `SuspendLayout`/`ResumeLayout`.

</details>

## Cheat sheet

```text
Fill first; bars after
SuspendLayout → AutoScaleDimensions=(96,96) + AutoScaleMode.Dpi → controls → ResumeLayout(false)
```

## Related materials

- [WPF: layout, expert](../../../wpf/modules/03-layout/expert.en.md)

## Sources

- [Control.PerformLayout](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.performlayout)
- [ContainerControl.AutoScaleMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.autoscalemode)
