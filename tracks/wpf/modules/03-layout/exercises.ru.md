---
title: "Упражнения: компоновка"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 03-layout
part: 1
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: компоновка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Кнопка в углу

**Задача:** в `Grid` 400×200 поставьте кнопку 100×30 в правый нижний угол с отступом 10.

**Ожидаемый результат:**

```text
Corner   x=290  y=160  width=100  height=30
```

<details><summary>Подсказка</summary>

`HorizontalAlignment`, `VerticalAlignment`, `Margin`.

</details>

<details><summary>Решение</summary>

```xml
<Button x:Name="Corner" Content="Save" Width="100" Height="30" Margin="0,0,10,10"
        HorizontalAlignment="Right" VerticalAlignment="Bottom" />
```

400 − 100 − 10 = 290, 200 − 30 − 10 = 160.

</details>

## 2. 🟡 Каркас окна

**Задача:** в `DockPanel` 400×200: панель инструментов 30 сверху и состояние 20 снизу на всю ширину, меню 100 слева, остальное — содержимое.

**Ожидаемый результат:**

```text
Toolbar  x=0    y=0    width=400  height=30
Status   x=0    y=180  width=400  height=20
Menu     x=0    y=30   width=100  height=150
Content  x=100  y=30   width=300  height=150
```

<details><summary>Подсказка</summary>

Порядок объявления.

</details>

<details><summary>Решение</summary>

```xml
<DockPanel x:Name="Root" Width="400" Height="200">
    <Border x:Name="Toolbar" DockPanel.Dock="Top" Height="30" />
    <Border x:Name="Status" DockPanel.Dock="Bottom" Height="20" />
    <Border x:Name="Menu" DockPanel.Dock="Left" Width="100" />
    <Border x:Name="Content" />
</DockPanel>
```

Последний элемент заполняет остаток.

</details>

## 3. 🔴 Своя панель

**Задача:** напишите панель, которая ставит элементы друг под другом во всю свою ширину; два `Border` 120×30 и 200×40 (отступ сверху и снизу 10) дают желаемый размер 200,90.

**Ожидаемый результат:**

```text
Lines measure: desired = 200,90
```

<details><summary>Подсказка</summary>

`MeasureOverride`, `ArrangeOverride`, `InternalChildren`.

</details>

<details><summary>Решение</summary>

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

Высоты складываются, ширина берётся наибольшая; `Margin` уже входит в `DesiredSize`.

</details>

