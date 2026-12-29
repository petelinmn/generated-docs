---
title: "Компоновка: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Visibility и преобразования

У `Visibility` три значения: `Visible`, `Hidden` (не виден, но место занимает) и `Collapsed` (не виден и места не занимает). Преобразования тоже бывают двух видов: `RenderTransform` применяется после компоновки, `LayoutTransform` участвует в ней.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel x:Name="Root" Width="300" Height="300">
        <Border x:Name="A" Height="40" />
        <Border x:Name="B" Height="40" />
        <Border x:Name="C" Height="40" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            Show("all visible");
            A.Visibility = Visibility.Hidden;
            Show("A hidden");
            A.Visibility = Visibility.Collapsed;
            Show("A collapsed");
            A.Visibility = Visibility.Visible;

            A.RenderTransform = new System.Windows.Media.ScaleTransform(1, 2);
            Show("A RenderTransform x2");
            A.RenderTransform = null;
            A.LayoutTransform = new System.Windows.Media.ScaleTransform(1, 2);
            Show("A LayoutTransform x2");
        };
    }

    private void Show(string title)
    {
        UpdateLayout();
        double y = B.TranslatePoint(new Point(0, 0), Root).Y;
        Console.WriteLine($"{title,-22} B.y={y,-3} A.ActualHeight={A.ActualHeight} A.DesiredSize={A.DesiredSize}");
    }
}
```

```text
all visible            B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A hidden               B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A collapsed            B.y=0   A.ActualHeight=0 A.DesiredSize=0,0
A RenderTransform x2   B.y=40  A.ActualHeight=40 A.DesiredSize=0,40
A LayoutTransform x2   B.y=80  A.ActualHeight=40 A.DesiredSize=0,80
```

`B` сдвигается только при `Collapsed` и `LayoutTransform`. `RenderTransform` растянул картинку `A` поверх соседа, не меняя размеров, поэтому он дешевле и годится для анимации.

## Общие размеры и Canvas

Столбцы разных `Grid` можно выровнять по самому широкому: общий `SharedSizeGroup` и `Grid.IsSharedSizeScope="True"` на общем предке. `Canvas` расставляет элементы по координатам и сам не получает размера от содержимого.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel Grid.IsSharedSizeScope="True" Width="400">
        <Grid x:Name="First">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto" SharedSizeGroup="Label" />
                <ColumnDefinition />
            </Grid.ColumnDefinitions>
            <TextBlock Text="Id" />
        </Grid>
        <Grid x:Name="Second">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto" SharedSizeGroup="Label" />
                <ColumnDefinition />
            </Grid.ColumnDefinitions>
            <Border Width="150" Height="10" HorizontalAlignment="Left" />
        </Grid>
        <Canvas x:Name="Free" Background="White">
            <Border x:Name="Badge" Canvas.Left="500" Width="50" Height="50" Background="Red" />
        </Canvas>
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"Label columns: {First.ColumnDefinitions[0].ActualWidth} and {Second.ColumnDefinitions[0].ActualWidth}");
            Console.WriteLine($"Canvas: {Free.ActualWidth}x{Free.ActualHeight}, badge {Badge.ActualWidth}x{Badge.ActualHeight}");
        };
    }

}
```

```text
Label columns: 150 and 150
Canvas: 400x0, badge 50x50
```

Столбец с подписью `Id` получил ширину 150 — по содержимому второй сетки. `Canvas` имеет высоту 0, а значок на нём виден за его пределами: `Canvas` не обрезает дочерние элементы, пока не задано `ClipToBounds="True"`.

## Прокрутка и перенос текста

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <StackPanel Width="300" Height="200">
        <ScrollViewer x:Name="Scroll">
            <Border Height="1000" />
        </ScrollViewer>
        <StackPanel Orientation="Horizontal">
            <TextBlock x:Name="InRow" TextWrapping="Wrap" Text="A long delivery comment that does not fit into three hundred units of width at all" />
        </StackPanel>
        <TextBlock x:Name="InColumn" TextWrapping="Wrap" Text="A long delivery comment that does not fit into three hundred units of width at all" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            Console.WriteLine($"ScrollViewer: viewport={Scroll.ViewportHeight}, scrollable={Scroll.ScrollableHeight}");
            Console.WriteLine($"Wrap in horizontal StackPanel: width={InRow.ActualWidth > 300}, one line={InRow.ActualHeight < 20}");
            Console.WriteLine($"Wrap in vertical StackPanel: width<=300 {InColumn.ActualWidth <= 300}, one line={InColumn.ActualHeight < 20}");
        };
    }
}
```

```text
ScrollViewer: viewport=1000, scrollable=0
Wrap in horizontal StackPanel: width=True, one line=True
Wrap in vertical StackPanel: width<=300 True, one line=False
```

Высота окна 200, а `ScrollViewer` в `StackPanel` получил всю высоту содержимого (1000), и прокручивать нечего. Текст с `TextWrapping="Wrap"` в горизонтальной `StackPanel` не переносится: ширина там не ограничена. То же происходит в столбце `Auto`. Правило одно: перенос и прокрутка работают, только если размер ограничен сверху.

## Виртуализация списков

`ListBox`, `ListView` и `DataGrid` создают элементы только для видимых строк (`VirtualizingStackPanel`). Виртуализацию отключают: неограниченная высота (как в [базовом примере](basics.ru.md#stackpanel-и-списки)), внешний `ScrollViewer`, замена панели списка на `StackPanel` или `WrapPanel`. Подробнее — в [модуле 11](../11-items-and-collections/advanced.ru.md).

## Лучшие практики

- Один `Grid` на каркас окна вместо многих вложенных `StackPanel`.
- `MinWidth` и `MaxWidth` вместо жёсткой `Width`.
- `GridSplitter` в отдельном столбце `Auto`, чтобы пользователь менял пропорции.
- Проверять окно при масштабе 150% и с длинными строками.

## Частые ошибки

- ❌ `ScrollViewer` вокруг списка → ✅ у списка есть своя прокрутка.
- ❌ `Hidden` там, где нужно убрать место → ✅ `Collapsed`.
- ❌ Анимировать `Width` или `LayoutTransform` → ✅ по возможности `RenderTransform`.

## Сравнение с другими треками

`Grid` со `*` близок к CSS Grid с единицей `fr`, `StackPanel` — к flexbox без сжатия. В [Unity UI Toolkit](../../../unity/modules/06-ui/basics.ru.md) компоновка построена на модели flexbox.

## Связанные материалы

- [02 · XAML: продвинутая](../02-xaml/advanced.ru.md)
- [01 · Первое приложение](../01-first-app/advanced.ru.md)

## Источники

- [Panels overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview)
- [Optimizing performance: controls](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-controls)
- [Transforms overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/transforms-overview)
