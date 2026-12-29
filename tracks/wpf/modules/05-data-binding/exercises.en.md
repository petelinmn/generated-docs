---
title: "Exercises: Data binding"
lang: en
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

# Exercises: Data binding

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A computed caption

**Task:** an order model with `Customer`, `Total` and `Summary`; the caption updates when either changes.

**Expected result:**

```text
Anna: 250.00 EUR
```

<details><summary>Hint</summary>

The setters must report `Summary` too.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Color by status

**Task:** a paid order is written in green, an unpaid one in red.

**Expected result:**

```text
Status: ORD-1001, brush #FF008000
```

<details><summary>Hint</summary>

`IValueConverter`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Find the silent error

**Task:** make the application print binding errors to the console.

**Expected result:**

```text
System.Windows.Data Error: 40 : BindingExpression path error: 'Custmer' property not found ...
```

<details><summary>Hint</summary>

`PresentationTraceSources.DataBindingSource`.

</details>

<details><summary>Solution</summary>

Call before `InitializeComponent`:

```csharp
PresentationTraceSources.Refresh();
PresentationTraceSources.DataBindingSource.Listeners.Add(new ConsoleTraceListener());
PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
```

</details>
