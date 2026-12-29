---
title: "Упражнения: Привязка данных"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Привязка данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Вычисляемая подпись

**Задача:** модель заказа с `Customer`, `Total` и `Summary`; подпись обновляется при изменении любого из двух.

**Ожидаемый результат:**

```text
Anna: 250.00 EUR
```

<details><summary>Подсказка</summary>

Сеттеры должны сообщать и о `Summary`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class OrderViewModel : INotifyPropertyChanged
{
    private string _customer = "Anna";
    private decimal _total = 100m;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Customer
    {
        get => _customer;
        set
        {
            if (Set(ref _customer, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public decimal Total
    {
        get => _total;
        set
        {
            if (Set(ref _total, value))
            {
                Notify(nameof(Summary));
            }
        }
    }

    public string Summary => FormattableString.Invariant($"{Customer}: {Total:F2} EUR");

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        Notify(name);
        return true;
    }

    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
```

</details>

## 2. 🟡 Цвет по статусу

**Задача:** оплаченный заказ пишется зелёным, неоплаченный — красным.

**Ожидаемый результат:**

```text
Status: ORD-1001, brush #FF008000
```

<details><summary>Подсказка</summary>

`IValueConverter`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace OrderDesk;

public class PaidToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Brushes.Green : Brushes.Red;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
```

```xml
<TextBlock Text="{Binding Number}" Foreground="{Binding Paid, Converter={StaticResource PaidBrush}}" />
```

</details>

## 3. 🔴 Найти молчаливую ошибку

**Задача:** заставьте приложение выводить ошибки привязки в консоль.

**Ожидаемый результат:**

```text
System.Windows.Data Error: 40 : BindingExpression path error: 'Custmer' property not found ...
```

<details><summary>Подсказка</summary>

`PresentationTraceSources.DataBindingSource`.

</details>

<details><summary>Решение</summary>

Вызовите до `InitializeComponent`:

```csharp
PresentationTraceSources.Refresh();
PresentationTraceSources.DataBindingSource.Listeners.Add(new ConsoleTraceListener());
PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
```

</details>
