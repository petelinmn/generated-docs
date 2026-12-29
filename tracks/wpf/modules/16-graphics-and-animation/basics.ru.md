---
title: "Графика и анимация: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Графика и анимация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Компоновка](../03-layout/basics.ru.md), [07 · Свойства зависимости](../07-dependency-properties/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Руководитель хочет в **OrderDesk** график продаж, а новый заказ — плавно выезжающим. WPF умеет и рисовать векторную графику, и анимировать свойства без таймеров.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Фигуры и анимация

Графика WPF **векторная** и **удерживаемая** (retained): вы описываете объекты, а система сама перерисовывает их. Фигуры (`Rectangle`, `Ellipse`, `Path`) — обычные элементы с событиями и компоновкой. **Геометрия** (`Path.Data`) описывает контур мини-языком: `M` — переместиться, `L` — линия, `Z` — замкнуть.

**Анимация** меняет свойство зависимости во времени: задают конечное значение и длительность, а не кадры.

```mermaid
flowchart LR
    B["base value"] --> A["animation"] --> V["effective value<br>shown on screen"]
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Canvas>
        <Rectangle x:Name="Box" Width="50" Height="20" Fill="SteelBlue" Canvas.Left="10" Canvas.Top="10">
            <Rectangle.RenderTransform>
                <TranslateTransform x:Name="Move" />
            </Rectangle.RenderTransform>
        </Rectangle>
        <Path x:Name="Arrow" Stroke="Black" Data="M 0,0 L 40,0 40,30 Z" Canvas.Top="60" />
    </Canvas>
</Window>
```

`MainWindow.xaml.cs`:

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

```text
path bounds: 0,0,40,30, frozen: True
held:     Width=200, base=80
removed:  Width=80
ease-out at 0.5 = 0.875
completed: X=0
```

- Геометрия из разметки [заморожена](../07-dependency-properties/advanced.ru.md) (`IsFrozen`) — менять её нельзя, зато она дешёвая.
- После конца анимация по умолчанию **удерживает** значение (`FillBehavior.HoldEnd`): присваивание `Width = 80` изменило только базовое значение, на экране осталось 200.
- `BeginAnimation(..., null)` снимает анимацию, и проявляется базовое значение.
- С `FillBehavior.Stop` свойство после окончания вернулось к базовому 0 (строка `completed` печатается позже строки про easing: анимация асинхронна).
- Функция замедления `CubicEase` на половине времени проходит 87,5% пути.

## Когда использовать

| Задача | Средство |
|---|---|
| значки, простые схемы | `Path`, фигуры |
| тысячи точек | `OnRender` или `DrawingVisual` |
| пиксели | `WriteableBitmap` |
| плавные переходы | анимации и `Storyboard` |
| готовые диаграммы с осями | сторонняя библиотека |

Для перемещения и масштаба анимируют `RenderTransform`, а не `Margin` или `Width`: трансформация не запускает компоновку.

## Попробуйте сами

<details><summary>Заменить <code>CubicEase</code> на <code>EaseIn</code>. Что выведет последняя строка easing?</summary>

`0.125`: в начале движение медленное.

</details>

<details><summary>Почему <code>Width = 80</code> «не работает» после анимации?</summary>

Анимированное значение сильнее локального, пока анимацию не снимут.

</details>

## Ошибки новичка

- ❌ Присваивать свойство после анимации → ✅ снять анимацию или `FillBehavior.Stop` с заранее заданным базовым значением.
- ❌ Анимировать `Margin` → ✅ `TranslateTransform`.
- ❌ Таймер, двигающий элемент → ✅ анимация.

## Итоги

- Графика векторная, объекты перерисовывает система.
- Анимация перекрывает базовое значение.
- Трансформации дешевле изменения размеров.

**Дальше:** список тормозит, а память растёт — [17 · Производительность](../17-performance/basics.ru.md).

## Связанные материалы

- [Windows Forms: рисование GDI+](../../../winforms/modules/12-drawing/basics.ru.md)
- [07 · Свойства зависимости: приоритеты](../07-dependency-properties/advanced.ru.md)

## Источники

- [Shapes and basic drawing](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/shapes-and-basic-drawing-in-wpf-overview)
- [Animation overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/animation-overview)
