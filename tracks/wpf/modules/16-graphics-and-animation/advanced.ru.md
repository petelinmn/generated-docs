---
title: "Графика и анимация: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Графика и анимация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Свой рендеринг

Когда фигур тысячи, отдельные элементы дороги. Элемент может нарисовать всё сам в `OnRender`: вызовы `DrawingContext` записываются в список команд и воспроизводятся системой.

`SalesChart.cs`:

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

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel>
        <local:SalesChart x:Name="Chart" Width="200" Height="100" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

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

```text
renders=1, visual children=0
renders=2
pixel BGRA = 180,130,70,255
```

- Визуальных потомков нет: весь график — один элемент.
- `AffectsRender` перерисовывает при смене `Values`. Изменение **содержимого** массива так не заметят — нужен `InvalidateVisual()` или новое значение.
- `RenderTargetBitmap` превращает элемент в растр: так делают экспорт в картинку и проверяют рисунок тестом. Пиксель последнего столбца — цвет `SteelBlue` (BGRA 180,130,70).

Если нужна проверка попадания по отдельным объектам, берут `DrawingVisual` — лёгкий визуальный объект без компоновки и событий; хост отдаёт их через `VisualChildrenCount` и `GetVisualChild`.

## Storyboard

`Storyboard` объединяет анимации и адресует их по имени элемента и пути свойства; в разметке их запускают триггеры.

```xml
<Button.Triggers>
    <EventTrigger RoutedEvent="Button.Click">
        <BeginStoryboard>
            <Storyboard>
                <DoubleAnimation Storyboard.TargetProperty="Opacity" From="0.2" To="1" Duration="0:0:0.3" />
            </Storyboard>
        </BeginStoryboard>
    </EventTrigger>
</Button.Triggers>
```

## Лучшие практики

- Замораживать кисти, перья и геометрии, созданные в коде.
- Не создавать их заново в каждом `OnRender`.
- Уважать системную настройку отключения анимаций (`SystemParameters.ClientAreaAnimation`).

## Частые ошибки

- ❌ Анимация замороженного объекта, например кисти из ресурсов темы.
- ❌ `InvalidateVisual` в цикле рендера без нужды.
- ❌ Бесконечные анимации скрытых элементов.

## Сравнение с другими треками

Удерживаемая графика WPF ближе к SVG и CSS-анимациям, чем к `canvas`; аналог `canvas` — `WriteableBitmap`.

## Связанные материалы

- [15 · Свои элементы](../15-custom-controls/advanced.ru.md)

## Источники

- [Using DrawingVisual objects](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/using-drawingvisual-objects)
- [UIElement.OnRender](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.onrender)
- [Storyboards overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/storyboards-overview)
