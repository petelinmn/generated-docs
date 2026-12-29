---
title: "Упражнения: Проверка ввода"
lang: ru
track: wpf
kind: module
doc: exercises
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Проверка ввода

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Положительное число

**Задача:** правило «только положительное целое» для поля количества.

**Ожидаемый результат:**

```text
input '-2': model=5, Enter a positive number
```

<details><summary>Подсказка</summary>

`ValidationRule`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class Order
{
    public int Quantity { get; set; } = 1;
}

public class PositiveRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo) =>
        int.TryParse((string)value, out var n) && n > 0
            ? ValidationResult.ValidResult
            : new ValidationResult(false, "Enter a positive number");
}

public partial class MainWindow : Window
{
    private readonly Order _order = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _order;
        ContentRendered += (_, _) =>
        {
            foreach (var input in new[] { "5", "-2", "abc" })
            {
                Quantity.Text = input;
                var error = Validation.GetHasError(Quantity)
                    ? Validation.GetErrors(Quantity)[0].ErrorContent
                    : "ok";
                Console.WriteLine($"input '{input}': model={_order.Quantity}, {error}");
            }
        };
    }
}
```

</details>

## 2. 🟡 Ошибки view model

**Задача:** имя клиента обязательно; реализуйте `INotifyDataErrorInfo`.

**Ожидаемый результат:**

```text
Customer '': model.Customer=''; Name is required
```

<details><summary>Подсказка</summary>

`ErrorsChanged`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class OrderViewModel : INotifyDataErrorInfo
{
    private readonly Dictionary<string, string> _errors = [];
    private string _customer = "Anna";

    public string Customer
    {
        get => _customer;
        set
        {
            _customer = value;
            SetError(nameof(Customer), string.IsNullOrWhiteSpace(value) ? "Name is required" : null);
        }
    }

    public int Quantity { get; set; } = 1;

    public bool HasErrors => _errors.Count > 0;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public IEnumerable GetErrors(string? propertyName) =>
        propertyName is not null && _errors.TryGetValue(propertyName, out var e) ? new[] { e } : [];

    private void SetError(string property, string? error)
    {
        if (error is null) _errors.Remove(property);
        else _errors[property] = error;
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(property));
    }
}

public partial class MainWindow : Window
{
    private readonly OrderViewModel _model = new();

    public MainWindow()
    {
        System.Globalization.CultureInfo.CurrentUICulture = new("en-US");
        InitializeComponent();
        DataContext = _model;
        ContentRendered += (_, _) =>
        {
            Customer.Text = "";
            Report(Customer, $"model.Customer='{_model.Customer}'");
            Customer.Text = "Boris";
            Report(Customer, $"model.Customer='{_model.Customer}'");
            Quantity.Text = "abc";
            Report(Quantity, $"model.Quantity={_model.Quantity}, model.HasErrors={_model.HasErrors}");
        };
    }

    private static void Report(TextBox box, string model) =>
        Console.WriteLine($"{box.Name} '{box.Text}': {model}; " +
                          (Validation.GetHasError(box) ? Validation.GetErrors(box)[0].ErrorContent : "ok"));
}
```

</details>

## 3. 🔴 Два поля

**Задача:** при срочной доставке не больше 5 штук; не записывайте ничего при ошибке.

**Ожидаемый результат:**

```text
10, express=True: Express delivery: at most 5 items; model=1, False
```

<details><summary>Подсказка</summary>

`BindingGroup`.

</details>

<details><summary>Решение</summary>

```csharp
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace OrderDesk;

public class Order
{
    public int Quantity { get; set; } = 1;
    public bool Express { get; set; }
}

public class DeliveryRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        var group = (BindingGroup)value;
        var order = group.Items[0];
        var quantity = (int)group.GetValue(order, nameof(Order.Quantity));
        var express = (bool)group.GetValue(order, nameof(Order.Express));
        return express && quantity > 5
            ? new ValidationResult(false, "Express delivery: at most 5 items")
            : ValidationResult.ValidResult;
    }
}

public partial class MainWindow : Window
{
    private readonly Order _order = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _order;
        ContentRendered += (_, _) =>
        {
            Save("10", true);
            Save("3", true);
        };
    }

    private void Save(string quantity, bool express)
    {
        Form.BeginEdit();
        Quantity.Text = quantity;
        Express.IsChecked = express;
        var ok = Form.CommitEdit();
        var error = ok ? "saved" : Form.ValidationErrors[0].ErrorContent;
        Console.WriteLine($"{quantity}, express={express}: {error}; model={_order.Quantity}, {_order.Express}");
    }
}
```

</details>
