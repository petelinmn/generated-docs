---
title: "Exercises: Dependency properties"
lang: en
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

# Exercises: Dependency properties

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A clamped rating

**Task:** a `RatingControl` element whose `Value` does not exceed `Maximum` and shows asterisks.

**Expected result:**

```text
Asked for 9, got 5
```

<details><summary>Hint</summary>

The coerce callback.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 An attached property

**Task:** `local:Audit.Screen` is inherited by child elements.

**Expected result:**

```text
Comment box: orders
```

<details><summary>Hint</summary>

`RegisterAttached`, `Inherits`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Fix the shared list

**Task:** each `TagList` must have its own list.

**Expected result:**

```text
Second list: 
```

<details><summary>Hint</summary>

The constructor.

</details>

<details><summary>Solution</summary>

```csharp
public TagList() => SetValue(TagsProperty, new List<string>());
```

</details>
