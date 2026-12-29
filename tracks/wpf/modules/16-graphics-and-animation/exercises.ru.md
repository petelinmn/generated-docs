---
title: "Упражнения: Графика и анимация"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Графика и анимация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Анимация ширины

**Задача:** расширьте прямоугольник и затем верните управление коду.

**Ожидаемый результат:**

```text
removed:  Width=80
```

<details><summary>Подсказка</summary>

`BeginAnimation(..., null)`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Столбики продаж

**Задача:** элемент, рисующий столбики по массиву значений.

**Ожидаемый результат:**

```text
renders=2
```

<details><summary>Подсказка</summary>

`OnRender`, `AffectsRender`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;
using System.Windows.Media;

namespace OrderDesk;

public class SalesChart : FrameworkElement
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(double[]), typeof(SalesChart),
        new FrameworkPropertyMetadata(Array.Empty<double>(), FrameworkPropertyMetadataOptions.AffectsRender));

    public double[] Values
    {
        get => (double[])GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public int Renders { get; private set; }

    protected override void OnRender(DrawingContext context)
    {
        Renders++;
        if (Values.Length == 0) return;
        var width = ActualWidth / Values.Length;
        var max = Values.Max();
        for (var i = 0; i < Values.Length; i++)
        {
            var height = ActualHeight * Values[i] / max;
            context.DrawRectangle(Brushes.SteelBlue, null,
                new Rect(i * width, ActualHeight - height, width - 2, height));
        }
    }
}
```

</details>

## 3. 🔴 Проверить пиксель

**Задача:** убедитесь кодом, что последний столбец нарисован нужным цветом.

**Ожидаемый результат:**

```text
pixel BGRA = 180,130,70,255
```

<details><summary>Подсказка</summary>

`RenderTargetBitmap`, `CopyPixels`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Chart.Values = [10, 20, 5];
        ContentRendered += async (_, _) =>
        {
            Console.WriteLine($"renders={Chart.Renders}, visual children={VisualTreeHelper.GetChildrenCount(Chart)}");
            Chart.Values = [1, 2, 3];
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Background);
            Console.WriteLine($"renders={Chart.Renders}");

            var bitmap = new RenderTargetBitmap(200, 100, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(Chart);
            var pixel = new byte[4];
            bitmap.CopyPixels(new Int32Rect(150, 90, 1, 1), pixel, 4, 0);
            Console.WriteLine($"pixel BGRA = {string.Join(',', pixel)}");
        };
    }
}
```

</details>
