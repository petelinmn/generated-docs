---
title: "Рисование GDI+: базовая теория"
lang: ru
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

# Рисование GDI+: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [11 · Свои элементы управления](../11-custom-controls/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Руководитель хочет видеть в **OrderDesk** столбики продаж по городам. Готовой диаграммы среди стандартных элементов нет. После модуля можно нарисовать свой элемент и понимать, когда и почему он перерисовывается.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Как происходит рисование

Windows не хранит картинку окна за программу. Когда часть окна нужно показать заново, программа получает сообщение, и вызывается `OnPaint` с объектом **`Graphics`** — «холстом» для этой области. Изменились данные — вызывают `Invalidate()`: область помечается устаревшей и будет перерисована, когда очередь сообщений освободится.

```mermaid
flowchart LR
    D["data changed"] --> I["Invalidate()"] --> Q["paint message"] --> P["OnPaint(Graphics)"]
    W["window uncovered or resized"] --> Q
```

Как доска, которую стирают и пишут заново по конспекту: конспект — ваши данные.

## Диаграмма продаж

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

- Сто вызовов `Invalidate` не нарисовали ничего: они только помечают область. `Update` выполнил одну отрисовку за все сразу.
- `OnPaint` строит картинку целиком из `_values`.
- `SolidBrush` создан в `using`: он держит неуправляемый ресурс.
- `DoubleBuffered = true` — сначала рисуют в память, потом переносят на экран, без мерцания.
- `ResizeRedraw = true` перерисовывает весь элемент при изменении размера.
- `DrawToBitmap` рисует элемент в картинку — так проверяют результат без глаз.

## Инструменты рисования

| Объект | Для чего |
|---|---|
| `Pen` | линии и контуры |
| `Brush` (`SolidBrush`, `LinearGradientBrush`) | заливка |
| `Font` + `TextRenderer` | текст |
| `Pens`, `Brushes`, `SystemBrushes` | готовые общие объекты, их не освобождают |

## Когда использовать

| Способ | Подходит | Не подходит, лучше взять |
|---|---|---|
| GDI+ в `OnPaint` | простые диаграммы и индикаторы | сложная 2D/3D графика — Direct2D, SkiaSharp, WPF |
| библиотека диаграмм | оси, легенды, масштаб | одна полоска индикатора |
| `PictureBox` с готовой картинкой | статичное изображение | картинка, зависящая от размера окна |

## Попробуйте сами

<details><summary>Убрать <code>Invalidate()</code> из <code>SetValues</code>. Что будет на экране после смены данных?</summary>

Старая картинка — пока окно не перерисуют по другой причине.

</details>

<details><summary>Нарисовать линию через <code>CreateGraphics()</code> в обработчике щелчка и свернуть окно. Что станет с линией?</summary>

Исчезнет после перерисовки: система о ней не знает.

</details>

## Ошибки новичка

- ❌ Рисовать через `CreateGraphics` вне `OnPaint` → ✅ `Invalidate` и `OnPaint`.
- ❌ Освобождать `e.Graphics` → ✅ он принадлежит системе.
- ❌ Грузить файлы или считать в `OnPaint` → ✅ готовить данные заранее.

## Итоги

- Картинку строят в `OnPaint` из данных.
- `Invalidate` только просит перерисовать.
- Свои перья и кисти освобождают.
- Двойная буферизация убирает мерцание.

**Дальше:** на мониторе с масштабом 150 % или в тёмной теме нарисованное может выглядеть плохо — [13 · DPI и темы оформления](../13-dpi-and-theming/basics.ru.md).

## Связанные материалы

- [11 · Свои элементы управления](../11-custom-controls/basics.ru.md)

## Источники

- [Graphics and drawing](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/graphics-and-drawing-in-windows-forms)
- [Control.Invalidate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.invalidate)
