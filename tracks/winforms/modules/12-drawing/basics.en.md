---
title: "GDI+ drawing: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# GDI+ drawing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [11 · Custom controls](../11-custom-controls/basics.en.md) · **Time:** ~1 h

## What this module is about

The manager wants sales bars by city in **OrderDesk**. There is no ready chart among the standard controls. After this module you can paint your own control and understand when and why it repaints.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## How painting happens

Windows does not keep a window's picture for the program. When part of a window must be shown again, the program gets a message and `OnPaint` is called with a **`Graphics`** object — the "canvas" for that area. When data changes you call `Invalidate()`: the area is marked stale and repainted when the message queue is free.

```mermaid
flowchart LR
    D["data changed"] --> I["Invalidate()"] --> Q["paint message"] --> P["OnPaint(Graphics)"]
    W["window uncovered or resized"] --> Q
```

Like a board wiped and rewritten from notes: the notes are your data.

## A sales chart

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class SalesChart : Control
{
    private int[] _values = [];
    public int Paints { get; private set; }

    public SalesChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetValues(params int[] values)
    {
        _values = values;
        Invalidate(); // asks for a repaint, does not paint
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Paints++;
        e.Graphics.Clear(Color.White);
        if (_values.Length == 0) return;

        var max = _values.Max();
        var width = ClientSize.Width / _values.Length;
        using var bar = new SolidBrush(Color.SteelBlue);
        for (var i = 0; i < _values.Length; i++)
        {
            var height = _values[i] * ClientSize.Height / max;
            e.Graphics.FillRectangle(bar, i * width + 4, ClientSize.Height - height, width - 8, height);
        }
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var chart = new SalesChart { Size = new Size(200, 100), Location = new Point(0, 0) };
        Controls.Add(chart);

        Shown += (_, _) =>
        {
            chart.Update();
            var before = chart.Paints;
            for (var i = 0; i < 100; i++) chart.SetValues(50, 100);
            Console.WriteLine($"after 100 Invalidate: new paints={chart.Paints - before}");
            chart.Update();
            Console.WriteLine($"after Update: new paints={chart.Paints - before}");

            using var image = new Bitmap(chart.Width, chart.Height);
            chart.DrawToBitmap(image, new Rectangle(Point.Empty, chart.Size));
            Console.WriteLine($"left bar, bottom:  {Name(image.GetPixel(50, 90))}");
            Console.WriteLine($"left bar, top:     {Name(image.GetPixel(50, 10))}");
            Console.WriteLine($"right bar, top:    {Name(image.GetPixel(150, 10))}");
        };

        static string Name(Color c) =>
            c.ToArgb() == Color.SteelBlue.ToArgb() ? "SteelBlue" :
            c.ToArgb() == Color.White.ToArgb() ? "White" : c.ToString();
    }
}
```

```text
after 100 Invalidate: new paints=0
after Update: new paints=1
left bar, bottom:  SteelBlue
left bar, top:     White
right bar, top:    SteelBlue
```

- A hundred `Invalidate` calls painted nothing: they only mark the area. `Update` did one paint for all of them.
- `OnPaint` builds the whole picture from `_values`.
- `SolidBrush` is in `using`: it holds an unmanaged resource.
- `DoubleBuffered = true` draws into memory first and then copies to the screen, without flicker.
- `ResizeRedraw = true` repaints the whole control on resize.
- `DrawToBitmap` paints a control into an image — a way to check the result without eyes.

## Drawing tools

| Object | For |
|---|---|
| `Pen` | lines and outlines |
| `Brush` (`SolidBrush`, `LinearGradientBrush`) | fills |
| `Font` + `TextRenderer` | text |
| `Pens`, `Brushes`, `SystemBrushes` | ready shared objects, never dispose them |

## When to use

| Way | Fits | Does not fit, use instead |
|---|---|---|
| GDI+ in `OnPaint` | simple charts and gauges | complex 2D/3D graphics — Direct2D, SkiaSharp, WPF |
| a charting library | axes, legends, zoom | a single indicator bar |
| a `PictureBox` with an image | a static picture | a picture that depends on window size |

## Try it yourself

<details><summary>Remove <code>Invalidate()</code> from <code>SetValues</code>. What is on screen after the data changes?</summary>

The old picture — until the window is repainted for another reason.

</details>

<details><summary>Draw a line with <code>CreateGraphics()</code> in a click handler and minimize the window. What happens to the line?</summary>

It disappears after a repaint: the system knows nothing of it.

</details>

## Beginner mistakes

- ❌ Drawing with `CreateGraphics` outside `OnPaint` → ✅ `Invalidate` and `OnPaint`.
- ❌ Disposing `e.Graphics` → ✅ it belongs to the system.
- ❌ Loading files or computing in `OnPaint` → ✅ prepare data beforehand.

## Summary

- The picture is built in `OnPaint` from data.
- `Invalidate` only asks for a repaint.
- Dispose your own pens and brushes.
- Double buffering removes flicker.

**Next:** on a 150% monitor or in a dark theme the drawing may look bad — [13 · DPI and theming](../13-dpi-and-theming/basics.en.md).

## Related materials

- [11 · Custom controls](../11-custom-controls/basics.en.md)

## Sources

- [Graphics and drawing](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/graphics-and-drawing-in-windows-forms)
- [Control.Invalidate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.invalidate)
