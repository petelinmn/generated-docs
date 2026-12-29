---
title: "Упражнения: Свойства зависимости"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Свойства зависимости

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Оценка с ограничением

**Задача:** элемент `RatingControl` со свойством `Value`, не превышающим `Maximum`, показывает звёздочки.

**Ожидаемый результат:**

```text
Asked for 9, got 5
```

<details><summary>Подсказка</summary>

Обратный вызов приведения.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class RatingControl : TextBlock
{
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(5, OnMaximumChanged));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(RatingControl),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValueRange),
        value => (int)value >= 0);

    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static object CoerceValueRange(DependencyObject d, object baseValue) =>
        Math.Min((int)baseValue, ((RatingControl)d).Maximum);

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Console.WriteLine($"Value changed: {e.OldValue} -> {e.NewValue}");
        ((RatingControl)d).Text = new string('*', (int)e.NewValue);
    }

    private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        d.CoerceValue(ValueProperty);
}
```

</details>

## 2. 🟡 Присоединённое свойство

**Задача:** `local:Audit.Screen` наследуется дочерними элементами.

**Ожидаемый результат:**

```text
Comment box: orders
```

<details><summary>Подсказка</summary>

`RegisterAttached`, `Inherits`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Windows;

namespace OrderDesk;

public static class Audit
{
    public static readonly DependencyProperty ScreenProperty = DependencyProperty.RegisterAttached(
        "Screen", typeof(string), typeof(Audit),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.Inherits));

    public static string GetScreen(DependencyObject element) => (string)element.GetValue(ScreenProperty);

    public static void SetScreen(DependencyObject element, string value) => element.SetValue(ScreenProperty, value);
}

public class TagList : DependencyObject
{
    // Pitfall: the default value is one object shared by all instances
    public static readonly DependencyProperty TagsProperty = DependencyProperty.Register(
        nameof(Tags), typeof(List<string>), typeof(TagList), new PropertyMetadata(new List<string>()));

    public List<string> Tags => (List<string>)GetValue(TagsProperty);
}
```

</details>

## 3. 🔴 Исправить общий список

**Задача:** у каждого `TagList` должен быть свой список.

**Ожидаемый результат:**

```text
Second list: 
```

<details><summary>Подсказка</summary>

Конструктор.

</details>

<details><summary>Решение</summary>

```csharp
public TagList() => SetValue(TagsProperty, new List<string>());
```

</details>
