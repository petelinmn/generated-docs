---
title: "Упражнения: XAML"
lang: ru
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

# Упражнения: XAML

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Из разметки в код

**Задача:** постройте в конструкторе окна `StackPanel` с отступом `16,8`, жирным заголовком заказа и кнопкой «Pay», не описывая их в XAML; задайте кнопке `Grid.Row` равным 1 и прочитайте его обратно.

**Ожидаемый результат:**

```text
Margin: 16,8,16,8; Grid.Row on button: 1
```

<details><summary>Подсказка</summary>

`Thickness`, `Children.Add`, `Grid.SetRow`.

</details>

<details><summary>Решение</summary>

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

Присоединённое свойство задаётся статическим методом объявившего класса.

</details>

## 2. 🟡 Конвертер типов

**Задача:** сделайте так, чтобы `<local:Order Total="99.90 EUR" />` создавал заказ с суммой типа `Money(Amount, Currency)`.

**Ожидаемый результат:**

```text
Total: Money { Amount = 99.90, Currency = EUR }
```

<details><summary>Подсказка</summary>

Наследник `TypeConverter` и атрибут `[TypeConverter]` на типе.

</details>

<details><summary>Решение</summary>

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

Разбор числа идёт с инвариантной культурой, чтобы разметка не зависела от настроек Windows.

</details>

## 3. 🟡 Падение при загрузке

**Задача:** ползунок `Minimum="5" Maximum="50"` с обработчиком `ValueChanged` и подписью под ним роняет приложение. Исправьте так, чтобы окно открывалось и показывало начальную скидку.

**Ожидаемый результат:**

```text
Window loaded, discount = 5%
```

<details><summary>Подсказка</summary>

Порядок объявления элементов и начальное состояние после `InitializeComponent`.

</details>

<details><summary>Решение</summary>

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

Подпись объявляется в разметке выше ползунка, а начальное значение выставляется вызовом того же метода.

</details>

