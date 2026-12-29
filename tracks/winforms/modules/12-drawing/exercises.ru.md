---
title: "Упражнения: Рисование GDI+"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Рисование GDI+

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Диаграмма

**Задача:** элемент со столбиками по массиву значений.

**Ожидаемый результат:**

```text
after 100 Invalidate: new paints=0
after Update: new paints=1
left bar, bottom:  SteelBlue
left bar, top:     White
right bar, top:    SteelBlue
```

<details><summary>Подсказка</summary>

`OnPaint`, `Invalidate`, `DrawToBitmap`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Ресурсы GDI

**Задача:** измерьте число объектов GDI при создании `HBITMAP` и после освобождения.

**Ожидаемый результат:**

```text
500 pens alive, GDI+ pens are not GDI handles: growth under 100 = True
500 GetHbitmap: growth at least 500 = True
after DeleteObject: growth under 100 = True
red at x=55: ffff0000, blue at x=5: ff0000ff
measured text is wider than high: True
```

<details><summary>Подсказка</summary>

`GetGuiResources`, `DeleteObject`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Подписи

**Задача:** добавьте к столбикам значения, чтобы они читались при любом размере окна.

<details><summary>Подсказка</summary>

`TextRenderer.MeasureText`.

</details>

<details><summary>Решение</summary>

Измерьте текст и рисуйте внутри столбика только если он помещается, иначе над ним. Ресурсы и размеры берите из `Font` и `ClientSize`, а не задавайте числами.

</details>
