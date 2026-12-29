---
title: "Exercises: XAML"
lang: en
track: wpf
kind: module
doc: exercises
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: XAML

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 From markup to code

**Task:** build in the window constructor a `StackPanel` with margin `16,8`, a bold order title and a "Pay" button without describing them in XAML; set `Grid.Row` to 1 on the button and read it back.

**Expected result:**

```text
Margin: 16,8,16,8; Grid.Row on button: 1
```

<details><summary>Hint</summary>

`Thickness`, `Children.Add`, `Grid.SetRow`.

</details>

<details><summary>Solution</summary>

```csharp
var title = new TextBlock { Text = "Order ORD-1001", FontSize = 18, FontWeight = FontWeights.Bold };

var root = new StackPanel { Margin = new Thickness(16, 8, 16, 8), Background = Brushes.WhiteSmoke };
root.Children.Add(title);

var pay = new Button { Content = "Pay" };
Grid.SetRow(pay, 1); // attached property: stored on the button, defined by Grid
root.Children.Add(pay);

Content = root;
Console.WriteLine($"Margin: {root.Margin}; Grid.Row on button: {Grid.GetRow(pay)}");
```

An attached property is set with a static method of the declaring class.

</details>

## 2. 🟡 Type converter

**Task:** make `<local:Order Total="99.90 EUR" />` create an order with a total of type `Money(Amount, Currency)`.

**Expected result:**

```text
Total: Money { Amount = 99.90, Currency = EUR }
```

<details><summary>Hint</summary>

A `TypeConverter` subclass and the `[TypeConverter]` attribute on the type.

</details>

<details><summary>Solution</summary>

```csharp
[TypeConverter(typeof(MoneyConverter))]
public record Money(decimal Amount, string Currency);

/// <summary>Lets XAML set a Money property from a string such as "99.90 EUR".</summary>
public class MoneyConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is not string text)
        {
            return base.ConvertFrom(context, culture, value);
        }

        string[] parts = text.Split(' ', 2);
        return new Money(decimal.Parse(parts[0], CultureInfo.InvariantCulture), parts[1]);
    }
}
```

The number is parsed with the invariant culture, so markup does not depend on Windows settings.

</details>

## 3. 🟡 Crash during loading

**Task:** a slider `Minimum="5" Maximum="50"` with a `ValueChanged` handler and a caption below it crashes the application. Fix it so the window opens and shows the initial discount.

**Expected result:**

```text
Window loaded, discount = 5%
```

<details><summary>Hint</summary>

The declaration order of elements and the initial state after `InitializeComponent`.

</details>

<details><summary>Solution</summary>

```csharp
public MainWindow()
{
    InitializeComponent();
    ShowDiscount(DiscountSlider.Value);
    Console.WriteLine($"Window loaded, discount = {DiscountText.Text}");
}

private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
    ShowDiscount(e.NewValue);

private void ShowDiscount(double percent) =>
    DiscountText.Text = string.Format(CultureInfo.InvariantCulture, "{0:F0}%", percent);
```

The caption is declared above the slider in markup, and the initial value is set by calling the same method.

</details>

