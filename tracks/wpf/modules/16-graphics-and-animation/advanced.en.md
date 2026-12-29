---
title: "Graphics and animation: advanced"
lang: en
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

# Graphics and animation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Custom rendering

With thousands of shapes, separate elements are expensive. An element can draw everything itself in `OnRender`: `DrawingContext` calls are recorded into an instruction list that the system replays.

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

- No visual children: the whole chart is one element.
- `AffectsRender` repaints when `Values` changes. A change of the array **contents** goes unnoticed — call `InvalidateVisual()` or assign a new value.
- `RenderTargetBitmap` turns an element into a bitmap: this is how you export to an image and check drawing in tests. The pixel of the last bar is `SteelBlue` (BGRA 180,130,70).

If hit testing of individual objects is needed, use `DrawingVisual` — a light visual without layout or events; the host exposes them through `VisualChildrenCount` and `GetVisualChild`.

## Storyboard

A `Storyboard` groups animations and targets them by element name and property path; in markup triggers start them.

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

## Best practices

- Freeze brushes, pens and geometries created in code.
- Do not recreate them in every `OnRender`.
- Respect the system setting that disables animations (`SystemParameters.ClientAreaAnimation`).

## Common mistakes

- ❌ Animating a frozen object, such as a brush from theme resources.
- ❌ `InvalidateVisual` in a render loop without need.
- ❌ Endless animations of hidden elements.

## Comparison with other tracks

WPF retained graphics are closer to SVG and CSS animations than to `canvas`; the `canvas` analogue is `WriteableBitmap`.

## Related materials

- [15 · Custom controls](../15-custom-controls/advanced.en.md)

## Sources

- [Using DrawingVisual objects](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/using-drawingvisual-objects)
- [UIElement.OnRender](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.onrender)
- [Storyboards overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/storyboards-overview)
