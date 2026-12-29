---
title: "Компоновка: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · XAML](../02-xaml/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператор **OrderDesk** растягивает окно, меняет масштаб экрана, открывает заказ с длинным комментарием — и форма не должна разъезжаться. Для этого элементы в WPF не ставят по координатам, а отдают **панелям**, которые сами считают размеры и положение. Из [модуля 02](../02-xaml/basics.ru.md) известны элементы и присоединённые свойства; после этого модуля можно собрать окно, которое правильно меняет размер.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). Каждый пример заменяет файлы `MainWindow`. Окно с `SizeToContent="WidthAndHeight"` подстраивается под содержимое, а фиксированный размер корневой панели делает числа в выводе одинаковыми на любом компьютере.

Размеры задаются в **аппаратно-независимых единицах**: 1 единица = 1/96 дюйма. При масштабе экрана 100% это один пиксель, при 150% — полтора.

## Два прохода компоновки

Компоновка похожа на рассадку гостей. Сначала распорядитель спрашивает каждого, сколько места ему нужно (**Measure**). Потом, зная размер зала, выдаёт каждому конкретное место (**Arrange**). Желаемый размер — просьба, а окончательный прямоугольник назначает родитель.

```mermaid
flowchart TD
    P["Панель (родитель)"] -->|"Measure: доступный размер"| C["Дочерний элемент"]
    C -->|DesiredSize| P
    P -->|"Arrange: прямоугольник"| C
    C -->|"ActualWidth, ActualHeight"| R["отрисовка"]
```

Поэтому `Width` — это то, что задано, а `ActualWidth` — то, что получилось. До первого прохода `ActualWidth` равно 0.

## Выравнивание и отступы

Внутри выделенного места элемент располагают `HorizontalAlignment` и `VerticalAlignment` (по умолчанию `Stretch` — растянуть), а `Margin` отступает от краёв снаружи. `Padding` — отступ внутри элемента до его содержимого.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid x:Name="Root" Width="400" Height="200">
        <Button x:Name="Stretch" Content="Save" Height="30" VerticalAlignment="Top" />
        <Button x:Name="Left" Content="Save" Width="100" Height="30" Margin="10,40,0,0"
                HorizontalAlignment="Left" VerticalAlignment="Top" />
        <Button x:Name="Center" Content="Save" Width="100" Height="30" />
        <Button x:Name="Corner" Content="Save" Width="100" Height="30" Margin="0,0,10,10"
                HorizontalAlignment="Right" VerticalAlignment="Bottom" />
    </Grid>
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
        Console.WriteLine($"Before layout: width={Stretch.ActualWidth}");
        ContentRendered += (_, _) =>
        {
            foreach (FrameworkElement child in Root.Children)
            {
                Report(child, Root);
            }
        };
    }

    private void Report(FrameworkElement element, FrameworkElement root)
    {
        Point p = element.TranslatePoint(new Point(0, 0), root);
        Console.WriteLine($"{element.Name,-8} x={p.X,-4} y={p.Y,-4} width={element.ActualWidth,-4} height={element.ActualHeight}");
    }
}
```

```text
Before layout: width=0
Stretch  x=0    y=0    width=400  height=30
Left     x=10   y=40   width=100  height=30
Center   x=150  y=85   width=100  height=30
Corner   x=290  y=160  width=100  height=30
```

- До компоновки ширина кнопки равна 0: в конструкторе размеры ещё неизвестны.
- `Stretch` растянута на всю ширину 400: у неё не задана `Width`.
- `Left` прижата к левому верхнему углу и сдвинута отступом `10,40,0,0` (слева, сверху, справа, снизу).
- `Center` — в центре: `(400 − 100) / 2 = 150`, `(200 − 30) / 2 = 85`. Явная `Width` при выравнивании `Stretch` тоже приводит к центрированию.
- `Corner` отступает на 10 от правого и нижнего краёв.

## Grid: строки и столбцы

`Grid` — основная панель форм. Размер строки или столбца задаётся тремя способами:

| Значение | Размер |
|---|---|
| `100` | ровно 100 единиц |
| `Auto` | по самому большому содержимому |
| `*`, `2*` | остаток, поделённый в указанной пропорции |

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid x:Name="Root" Width="600" Height="200">
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="100" />
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition Width="*" />
            <ColumnDefinition Width="2*" />
        </Grid.ColumnDefinitions>
        <Border x:Name="Fixed" Grid.Column="0" />
        <Border x:Name="Auto" Grid.Column="1"><Border Width="80" /></Border>
        <Border x:Name="Star" Grid.Column="2" />
        <Border x:Name="Double" Grid.Column="3" />
    </Grid>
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
            Console.WriteLine(string.Join(", ", Root.ColumnDefinitions.Select(c => $"{c.Width} -> {c.ActualWidth}")));
        };
    }

}
```

```text
100 -> 100, Auto -> 80, * -> 140, 2* -> 280
```

Из 600 единиц фиксированный столбец занял 100, `Auto` — 80 по ширине содержимого, а остаток 420 разделился как 1 : 2. Ячейка выбирается присоединёнными свойствами `Grid.Row` и `Grid.Column`, объединение — `Grid.RowSpan` и `Grid.ColumnSpan`. Для формы «подпись — поле» берут столбцы `Auto` и `*`. С .NET 10 есть краткая запись: `<Grid ColumnDefinitions="Auto,*" RowDefinitions="Auto,Auto">`.

## DockPanel: окно из полос

`DockPanel` прижимает элементы к краям по очереди; последнему достаётся остаток (`LastChildFill`, по умолчанию `True`).

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <DockPanel x:Name="Root" Width="400" Height="200">
        <Border x:Name="Toolbar" DockPanel.Dock="Top" Height="30" />
        <Border x:Name="Status" DockPanel.Dock="Bottom" Height="20" />
        <Border x:Name="Menu" DockPanel.Dock="Left" Width="100" />
        <Border x:Name="Content" />
    </DockPanel>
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
            foreach (FrameworkElement child in Root.Children)
            {
                Report(child, Root);
            }
        };
    }

    private void Report(FrameworkElement element, FrameworkElement root)
    {
        Point p = element.TranslatePoint(new Point(0, 0), root);
        Console.WriteLine($"{element.Name,-8} x={p.X,-4} y={p.Y,-4} width={element.ActualWidth,-4} height={element.ActualHeight}");
    }
}
```

```text
Toolbar  x=0    y=0    width=400  height=30
Status   x=0    y=180  width=400  height=20
Menu     x=0    y=30   width=100  height=150
Content  x=100  y=30   width=300  height=150
```

Порядок важен: панели инструментов и состояния заняли всю ширину, потому что объявлены раньше меню.

## StackPanel и списки

`StackPanel` ставит элементы в ряд и вдоль направления даёт им **неограниченное** место: каждый получает столько, сколько просит. Для кнопок это удобно, для списка — нет.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid Width="600" Height="200">
        <Grid.ColumnDefinitions>
            <ColumnDefinition />
            <ColumnDefinition />
        </Grid.ColumnDefinitions>
        <StackPanel>
            <ListBox x:Name="InStack" />
        </StackPanel>
        <Grid Grid.Column="1">
            <ListBox x:Name="InGrid" />
        </Grid>
    </Grid>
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
        InStack.ItemsSource = Enumerable.Range(1, 1000).Select(i => $"ORD-{i}").ToList();
        InGrid.ItemsSource = InStack.ItemsSource;

        ContentRendered += (_, _) =>
        {
            Report(InStack);
            Report(InGrid);
        };
    }

    private static void Report(ListBox list)
    {
        int containers = Enumerable.Range(0, list.Items.Count)
            .Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);
        Console.WriteLine($"{list.Name}: height={list.ActualHeight:F0}, item containers created={containers}");
    }
}
```

```text
InStack: height=19964, item containers created=1000
InGrid: height=200, item containers created=10
```

Список в `StackPanel` вырос до высоты всех тысячи строк: прокрутки нет, лишнее обрезано окном, и созданы все тысяча элементов. В `Grid` список получил 200 единиц, прокручивается и создал только видимые 10 строк.

## Когда использовать

| Панель | Подходит | Не подходит |
|---|---|---|
| `Grid` | формы, общий каркас окна | число элементов заранее неизвестно |
| `StackPanel` | ряд кнопок, несколько полей | списки и всё, что должно прокручиваться |
| `DockPanel` | меню, панель инструментов, строка состояния | сетка «подпись — поле» |
| `WrapPanel` | метки и плитки с переносом | строгое выравнивание по столбцам |
| `UniformGrid` | одинаковые ячейки (клавиатура) | разные размеры |
| `Canvas` | рисование по координатам | обычные формы |

В [HTML и CSS](../../../blazor/overview.ru.md) близкие идеи — flexbox и grid; в WinForms чаще задают координаты и `Anchor`.

## Попробуйте сами

<details>
<summary>В примере Grid сделать общую ширину 390 вместо 600. Какими станут столбцы?</summary>

100, 80, 70 и 140: остаток 210 делится как 1 : 2.

</details>

<details>
<summary>В примере DockPanel переставить Menu в начало. Что изменится?</summary>

Меню займёт всю высоту 200, а панели инструментов и состояния станут шириной 300 справа от него.

</details>

## Ошибки новичка

- ❌ Расставлять элементы отступами `Margin="237,115,0,0"` → ✅ строки и столбцы `Grid`.
- ❌ Список внутри `StackPanel` → ✅ ячейка `Grid` со `*`.
- ❌ Читать `ActualWidth` в конструкторе → ✅ в `Loaded` или `SizeChanged`.
- ❌ Фиксированные размеры у всего → ✅ `Auto` и `*`, чтобы выдерживать перевод и крупный шрифт.

## Итоги

- Панель сначала измеряет дочерние элементы, затем расставляет их.
- `Width` — запрос, `ActualWidth` — результат после компоновки.
- `Grid` делит место на `фиксированное`, `Auto` и `*`.
- `StackPanel` не ограничивает размер вдоль направления, поэтому прокрутка внутри него не работает.

**Дальше:** какие элементы кладут в эти панели и как у них устроено содержимое — [04 · Элементы и содержимое](../04-controls-and-content/basics.ru.md).

## Связанные материалы

- [Windows Forms: компоновка](../../../winforms/modules/03-layout/basics.ru.md)
- [02 · XAML](../02-xaml/basics.ru.md)
- [UI в Unity](../../../unity/modules/06-ui/basics.ru.md)

## Источники

- [Layout](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/layout)
- [Panels overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/panels-overview)
- [Alignment, margins, and padding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/alignment-margins-and-padding-overview)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
