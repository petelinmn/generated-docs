---
title: "Рисование GDI+: продвинутая теория"
lang: ru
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

# Рисование GDI+: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ресурсы, преобразования, текст

Различают объекты GDI+ (`Pen`, `Brush`, `Graphics`) и системные объекты GDI (`HBITMAP`, `HICON`, `HFONT`). Число вторых у процесса ограничено, по умолчанию — 10 000. `Graphics` умеет сдвигать и поворачивать систему координат; `Save` и `Restore` возвращают прежнее состояние.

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

- 500 живых перьев не увеличили число объектов GDI: это объекты GDI+ в памяти. Освобождать их всё равно нужно.
- `GetHbitmap` создаёт объект GDI, который сборщик мусора не освободит: нужен `DeleteObject`. То же с `GetHicon` и `DestroyIcon`.
- Красный квадрат сдвинут на 50 пикселей, после `Restore` синий нарисован без сдвига.
- `TextRenderer` рисует текст средствами GDI — так же, как стандартные элементы.

## Лучшие практики

- Объекты, нужные на каждой отрисовке, можно создать один раз и освободить в `Dispose` элемента.
- Цвета брать из `SystemColors` или свойств `BackColor`/`ForeColor`.
- `Invalidate(rectangle)` — только изменившуюся область.
- Рисовать с учётом `ClientSize` и DPI, а не в фиксированных пикселях.

## Частые ошибки

- ❌ `new Font(...)` в `OnPaint` без `using`.
- ❌ Освобождать `Brushes.Red` или `SystemFonts`, которыми владеет система.
- ❌ `Refresh` в цикле вместо `Invalidate`.

## Сравнение с другими треками

GDI+ — немедленный режим: нарисовал и забыл. WPF — сохраняемый: объекты фигур живут в дереве, и перерисовывает их система.

## Связанные материалы

- [16 · Производительность и ресурсы](../16-performance-and-resources/basics.ru.md)

## Источники

- [GDI Objects](https://learn.microsoft.com/en-us/windows/win32/sysinfo/gdi-objects)
- [TextRenderer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.textrenderer)
