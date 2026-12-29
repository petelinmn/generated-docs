---
title: "GDI+ drawing: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# GDI+ drawing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

`Invalidate` adds a rectangle to the window's update region. When the queue has no other messages, Windows sends `WM_PAINT`; several marks merge into one paint. `OnPaintBackground` paints the background and corresponds to `WM_ERASEBKGND`.

```mermaid
sequenceDiagram
    participant C as code
    participant W as Windows
    participant Ctl as control
    C->>W: Invalidate (mark)
    W->>Ctl: WM_PAINT
    Ctl->>Ctl: OnPaintBackground
    Ctl->>Ctl: OnPaint
```

## Reference

| Method | Action |
|---|---|
| `Invalidate()` | mark the area |
| `Update()` | perform the pending paint now |
| `Refresh()` | `Invalidate` + `Update` for the control and children |

| `ControlStyles` | |
|---|---|
| `OptimizedDoubleBuffer` | buffered drawing |
| `AllPaintingInWmPaint` | no separate background erase |
| `UserPaint` | the control paints itself |
| `ResizeRedraw` | full repaint on resize |

## Pitfalls

1. `Invalidate` does not paint at once.
2. What is drawn outside `OnPaint` is lost.
3. An exception in `OnPaint` may leave a red cross where the control was.
4. `GetHbitmap` and `GetHicon` need manual release.
5. `DoubleBuffered` on a form does not affect child controls.
6. `DrawString` and `TextRenderer` give different text widths: measure with what you draw with.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| cache a picture in a `Bitmap` | cheap repaint of complex graphics | memory and cache invalidation |
| draw every time | simple and always current | costly for complex pictures |

## Code review checklist

- Own GDI+ objects are in `using` or disposed in `Dispose`.
- Shared `Brushes`/`Pens` are not disposed.
- No I/O in `OnPaint` and no property changes that cause another paint.
- Data changes are followed by `Invalidate`.
- Handles from `GetHbitmap`/`GetHicon` are released.

## Interview questions

**1. `Invalidate` versus `Refresh`?**

<details><summary>Answer</summary>

The first marks, the second repaints immediately.

</details>

**2. Why draw in `OnPaint`?**

<details><summary>Answer</summary>

The system calls it whenever the picture must be restored.

</details>

**3. What is double buffering?**

<details><summary>Answer</summary>

Drawing into memory and copying the finished frame.

</details>

**4. Must `e.Graphics` be disposed?**

<details><summary>Answer</summary>

No, the caller owns it.

</details>

**5. Trick: a hundred `Invalidate` calls — a hundred paints?**

<details><summary>Answer</summary>

No, they merge.

</details>

**6. What does `DeleteObject` release?**

<details><summary>Answer</summary>

A system GDI object such as an `HBITMAP`.

</details>

**7. How many GDI objects may a process have?**

<details><summary>Answer</summary>

10,000 by default.

</details>

**8. How do you test drawing?**

<details><summary>Answer</summary>

`DrawToBitmap` + `GetPixel`.

</details>

**9. Trick: the form is `DoubleBuffered` but a panel flickers. Why?**

<details><summary>Answer</summary>

The setting does not propagate to children.

</details>

**10. `Graphics.DrawString` or `TextRenderer.DrawText`?**

<details><summary>Answer</summary>

`TextRenderer` to look like standard controls; `DrawString` for transforms and printing.

</details>

## Cheat sheet

```text
protected override void OnPaint(PaintEventArgs e) { using var pen = new Pen(Color.Black); e.Graphics.DrawLine(pen, 0, 0, 10, 10); }
data changed -> Invalidate(); DoubleBuffered = true
```

## Related materials

- [11 · Custom controls](../11-custom-controls/expert.en.md)

## Sources

- [Double buffered graphics](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/double-buffered-graphics)
- [ControlStyles](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.controlstyles)
