---
title: "GDI+ drawing: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# GDI+ drawing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Resources, transforms, text

There are GDI+ objects (`Pen`, `Brush`, `Graphics`) and system GDI objects (`HBITMAP`, `HICON`, `HFONT`). A process has a limit of the latter, 10,000 by default. `Graphics` can shift and rotate the coordinate system; `Save` and `Restore` bring the previous state back.

`MainForm.cs`:

```csharp
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace OrderDesk;

public class MainForm : Form
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, int kind);

    private static int GdiObjects() => GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle, 0);

    private readonly List<Pen> _kept = [];

    public MainForm()
    {
        Text = "Order desk";

        Shown += (_, _) =>
        {
            var start = GdiObjects();
            for (var i = 0; i < 500; i++) _kept.Add(new Pen(Color.Black));
            using (var g = CreateGraphics())
                foreach (var pen in _kept) g.DrawLine(pen, 0, 0, 10, 10);
            Console.WriteLine($"500 pens alive, GDI+ pens are not GDI handles: growth under 100 = {GdiObjects() - start < 100}");
            foreach (var pen in _kept) pen.Dispose();

            start = GdiObjects();
            var icons = new List<IntPtr>();
            using var bitmap = new Bitmap(16, 16);
            for (var i = 0; i < 500; i++) icons.Add(bitmap.GetHbitmap());
            Console.WriteLine($"500 GetHbitmap: growth at least 500 = {GdiObjects() - start >= 500}");
            foreach (var handle in icons) DeleteObject(handle);
            Console.WriteLine($"after DeleteObject: growth under 100 = {GdiObjects() - start < 100}");

            using var image = new Bitmap(100, 40);
            using (var g = Graphics.FromImage(image))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                TextRenderer.DrawText(g, "Order", Font, new Point(0, 0), Color.Black);
                var state = g.Save();
                g.TranslateTransform(50, 0);
                g.FillRectangle(Brushes.Red, 0, 0, 10, 10);
                g.Restore(state);
                g.FillRectangle(Brushes.Blue, 0, 20, 10, 10);
            }
            Console.WriteLine($"red at x=55: {image.GetPixel(55, 5).Name}, blue at x=5: {image.GetPixel(5, 25).Name}");
            var size = TextRenderer.MeasureText("Order", Font);
            Console.WriteLine($"measured text is wider than high: {size.Width > size.Height}");
        };
    }

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr handle);
}
```

```text
500 pens alive, GDI+ pens are not GDI handles: growth under 100 = True
500 GetHbitmap: growth at least 500 = True
after DeleteObject: growth under 100 = True
red at x=55: ffff0000, blue at x=5: ff0000ff
measured text is wider than high: True
```

- 500 live pens did not raise the GDI object count: they are GDI+ objects in memory. They still must be disposed.
- `GetHbitmap` creates a GDI object the garbage collector will not free: `DeleteObject` is needed. Same with `GetHicon` and `DestroyIcon`.
- The red square is shifted by 50 pixels, after `Restore` the blue one is drawn unshifted.
- `TextRenderer` draws text with GDI — the same way standard controls do.

## Best practices

- Objects needed on every paint may be created once and disposed in the control's `Dispose`.
- Take colors from `SystemColors` or `BackColor`/`ForeColor`.
- `Invalidate(rectangle)` — only the changed area.
- Draw by `ClientSize` and DPI, not in fixed pixels.

## Common mistakes

- ❌ `new Font(...)` in `OnPaint` without `using`.
- ❌ Disposing `Brushes.Red` or shared system objects.
- ❌ `Refresh` in a loop instead of `Invalidate`.

## Comparison with other tracks

GDI+ is immediate mode: draw and forget. WPF is retained mode: shape objects live in a tree and the system repaints them.

## Related materials

- [16 · Performance and resources](../16-performance-and-resources/basics.en.md)

## Sources

- [GDI Objects](https://learn.microsoft.com/en-us/windows/win32/sysinfo/gdi-objects)
- [TextRenderer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.textrenderer)
