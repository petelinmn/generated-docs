---
title: "Компоновка: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как устроен проход

Родитель вызывает у элемента `Measure(availableSize)`. Метод учитывает `Visibility`, `Margin`, `Width`, `MinWidth`, `MaxWidth`, `LayoutTransform` и вызывает `MeasureOverride`, где элемент измеряет потомков и возвращает желаемый размер. Он сохраняется в `DesiredSize` (вместе с `Margin`). Затем родитель вызывает `Arrange(rect)`, а элемент — `ArrangeOverride(finalSize)`. Сначала измеряется всё дерево, затем расставляется.

Проход не выполняется сразу после изменения свойства: элемент помечается недействительным (`InvalidateMeasure`, `InvalidateArrange`), а диспетчер выполняет компоновку позже, один раз на все изменения. `UpdateLayout()` заставляет сделать это немедленно; в циклах он дорог.

## Своя панель

Панель наследуется от `Panel` и переопределяет оба метода.

`LoggingPanel.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

/// <summary>Stacks children vertically and logs both layout passes.</summary>
public class LoggingPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        Console.WriteLine($"{Name} measure: available = {availableSize}");
        double width = 0, height = 0;

        foreach (UIElement child in InternalChildren)
        {
            child.Measure(new Size(availableSize.Width, double.PositiveInfinity));
            width = Math.Max(width, child.DesiredSize.Width);
            height += child.DesiredSize.Height;
        }

        Console.WriteLine($"{Name} measure: desired = {width},{height}");
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Console.WriteLine($"{Name} arrange: final = {finalSize}");
        double y = 0;

        foreach (UIElement child in InternalChildren)
        {
            child.Arrange(new Rect(0, y, finalSize.Width, child.DesiredSize.Height));
            y += child.DesiredSize.Height;
        }

        return finalSize;
    }
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" SizeToContent="WidthAndHeight">
    <Grid Width="300" Height="200">
        <local:LoggingPanel x:Name="Lines" VerticalAlignment="Top">
            <Border Width="120" Height="30" />
            <Border Width="200" Height="40" Margin="0,10" />
        </local:LoggingPanel>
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
            Console.WriteLine("--- child becomes taller");
            ((FrameworkElement)Lines.Children[0]).Height = 50;
            UpdateLayout();
            Console.WriteLine($"Panel height: {Lines.ActualHeight}");
        };
    }

}
```

```text
Lines measure: available = 300,200
Lines measure: desired = 200,90
Lines arrange: final = 300,90
--- child becomes taller
Lines measure: available = 300,200
Lines measure: desired = 200,110
Lines arrange: final = 300,110
Panel height: 110
```

- Панель получила доступный размер 300×200, а попросила 200×90: ширина самого широкого ребёнка и сумма высот с отступами.
- В `Arrange` пришла ширина 300: по горизонтали панель растянута.
- Изменение высоты потомка само сделало компоновку панели недействительной.
- Правила: каждому ребёнку вызвать и `Measure`, и `Arrange`; из `MeasureOverride` не возвращать бесконечность, даже если она пришла в `availableSize`; свойства, влияющие на компоновку, объявлять с флагом `AffectsMeasure` ([модуль 07](../07-dependency-properties/basics.ru.md)).

## Справочник

| Свойство | По умолчанию | Смысл |
|---|---|---|
| `Width`, `Height` | `NaN` (`Auto`) | явный размер |
| `MinWidth`, `MaxWidth` | `0`, ∞ | границы; при конфликте побеждает `MinWidth` |
| `Margin` | `0` | внешний отступ |
| `HorizontalAlignment`, `VerticalAlignment` | `Stretch` | положение в выделенном месте |
| `UseLayoutRounding` | `False` | округление размеров до целых пикселей устройства |
| `SnapsToDevicePixels` | `False` | выравнивание краёв при отрисовке |
| `ClipToBounds` | `False` | обрезать потомков по границам |
| `Window.SizeToContent` | `Manual` | окно по содержимому |

Конфликт `Width` с границами: сначала применяется `MaxWidth`, затем `MinWidth`, поэтому `MinWidth` сильнее. При дробном масштабе экрана тонкие линии могут размываться; `UseLayoutRounding="True"` на корне окна это исправляет.

## Подвохи

1. **Бесконечное место.** `StackPanel`, `Auto`, `ScrollViewer`, `Canvas` измеряют потомков с бесконечным размером: перенос и прокрутка внутри не срабатывают.
2. **`ActualWidth` = 0** в конструкторе и у свёрнутых элементов.
3. **`Canvas` без размера** показывает потомков, но сам имеет нулевой размер и не участвует в растяжении соседей.
4. **`*` внутри бесконечного размера** ведёт себя как `Auto`: делить нечего.
5. **`Hidden` занимает место**, `Collapsed` — нет.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| вложенные `StackPanel` | быстро написать | глубокое дерево, нет выравнивания |
| один `Grid` | плоское дерево | номера строк и столбцов надо поддерживать |
| своя панель | точный алгоритм, меньше элементов | код и тесты свои |

## Code review

Изменение из PR: два списка заказов рядом. Разметка на ревью — первый столбец примера из [базовой теории](basics.ru.md#stackpanel-и-списки):

```xml
<StackPanel>
    <ListBox x:Name="InStack" />
</StackPanel>
```

| Где | Важность | Замечание |
|---|---|---|
| `ListBox` в `StackPanel` | высокая | нет прокрутки, строки за краем окна недоступны |
| то же | высокая | виртуализация отключена: 1000 контейнеров вместо 10 |

Исправление:

```xml
<Grid Grid.Column="1">
    <ListBox x:Name="InGrid" />
</Grid>
```

```text
InStack: height=19964, item containers created=1000
InGrid: height=200, item containers created=10
```

## Чек-лист code review

- Нет списков и `ScrollViewer` внутри `StackPanel` и строк `Auto`.
- Расположение задано панелями, а не большими отступами.
- Нет жёстких размеров у элементов с текстом.
- Длинный текст переносится или обрезается (`TextTrimming`) осознанно.
- В своей панели вызваны `Measure` и `Arrange` для всех потомков.
- `UpdateLayout()` не вызывается в цикле.

## Вопросы с собеседований

**1. Назовите два прохода компоновки.**

<details><summary>Ответ</summary>

Measure — сбор желаемых размеров, Arrange — назначение прямоугольников.

</details>

**2. Чем `Width`, `DesiredSize` и `ActualWidth` различаются?**

<details><summary>Ответ</summary>

Заданное значение; запрос после Measure с учётом `Margin`; итоговый размер после Arrange без `Margin`.

</details>

**3. Подвох: почему `ScrollViewer` не прокручивает?**

<details><summary>Ответ</summary>

Родитель дал ему бесконечное место вдоль прокрутки, и он вырос по содержимому.

</details>

**4. Как работает `*`?**

<details><summary>Ответ</summary>

Остаток после фиксированных и `Auto` делится пропорционально коэффициентам.

</details>

**5. Как выровнять столбцы двух разных `Grid`?**

<details><summary>Ответ</summary>

`SharedSizeGroup` и `Grid.IsSharedSizeScope` на общем предке.

</details>

**6. `RenderTransform` против `LayoutTransform`?**

<details><summary>Ответ</summary>

Первый только рисует иначе, второй меняет размеры и вызывает компоновку.

</details>

**7. Что переопределить в своей панели?**

<details><summary>Ответ</summary>

`MeasureOverride`, `ArrangeOverride`.

</details>

**8. Подвох: можно ли вернуть из `MeasureOverride` бесконечность?**

<details><summary>Ответ</summary>

Нет: это исключение. Бесконечность допустима только во входном `availableSize`.

</details>

**9. Когда выполняется компоновка после изменения свойства?**

<details><summary>Ответ</summary>

Позже, через диспетчер, один раз для всех накопленных изменений; `UpdateLayout` — немедленно.

</details>

**10. Что такое виртуализация и когда она пропадает?**

<details><summary>Ответ</summary>

Создание элементов только для видимых строк; пропадает при неограниченной высоте, внешней прокрутке, замене панели.

</details>

## Шпаргалка

```text
Grid: fixed | Auto | *
StackPanel/Auto/ScrollViewer/Canvas -> infinite size for children
Hidden keeps room, Collapsed does not
RenderTransform: cheap, no layout; LayoutTransform: layout
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)
- [02 · XAML: экспертная](../02-xaml/expert.ru.md)

## Источники

- [Layout](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/layout)
- [FrameworkElement.MeasureOverride](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement.measureoverride)
- [UIElement.UseLayoutRounding](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement.uselayoutrounding)
