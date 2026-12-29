---
title: "Exercises: Validation"
lang: en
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

# Exercises: Validation

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A positive number

**Task:** a "positive integer only" rule for the quantity field.

**Expected result:**

```text
input '-2': model=5, Enter a positive number
```

<details><summary>Hint</summary>

`ValidationRule`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 View model errors

**Task:** the customer name is required; implement `INotifyDataErrorInfo`.

**Expected result:**

```text
Customer '': model.Customer=''; Name is required
```

<details><summary>Hint</summary>

`ErrorsChanged`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Two fields

**Task:** express delivery allows at most 5 items; write nothing on error.

**Expected result:**

```text
10, express=True: Express delivery: at most 5 items; model=1, False
```

<details><summary>Hint</summary>

`BindingGroup`.

</details>

<details><summary>Solution</summary>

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
