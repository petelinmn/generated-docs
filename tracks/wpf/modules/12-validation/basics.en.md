---
title: "Validation: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Data binding](../05-data-binding/basics.en.md), [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md) · **Time:** ~1 h

## What this module is about

The **OrderDesk** operator types `-2` or `abc` into the quantity field. Without validation the application either silently keeps the old value or saves a wrong one. The error must be kept out of the model and shown to the user.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Where to check

Validation is built into [binding](../05-data-binding/basics.en.md): a value travels from the control to the model through several steps and can be rejected at each.

```mermaid
flowchart LR
    T["text"] --> R["ValidationRule"] --> C["type conversion"] --> S["property setter"] --> M["model"]
```

## ValidationRule

A rule is a class with a `Validate` method attached to a particular binding.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <TextBox x:Name="Quantity">
            <TextBox.Text>
                <Binding Path="Quantity" UpdateSourceTrigger="PropertyChanged">
                    <Binding.ValidationRules>
                        <local:PositiveRule />
                    </Binding.ValidationRules>
                </Binding>
            </TextBox.Text>
        </TextBox>
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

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

```text
input '5': model=5, ok
input '-2': model=5, Enter a positive number
input 'abc': model=5, Enter a positive number
```

The bad values `-2` and `abc` never reached the model: it keeps the last valid `5` while the screen shows the typed text. `Validation.GetHasError` and `GetErrors` report the problem; by default WPF draws a red border around the field.

## INotifyDataErrorInfo

In [MVVM](../06-mvvm-and-commands/basics.en.md) rules belong to the view model: they can be unit tested and span several fields. The view model implements `INotifyDataErrorInfo`: it returns errors by property name and announces changes.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <TextBox x:Name="Customer" Text="{Binding Customer, UpdateSourceTrigger=PropertyChanged}" />
        <TextBox x:Name="Quantity" Text="{Binding Quantity, UpdateSourceTrigger=PropertyChanged}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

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

```text
Customer '': model.Customer=''; Name is required
Customer 'Boris': model.Customer='Boris'; ok
Quantity 'abc': model.Quantity=1, model.HasErrors=False; Value 'abc' could not be converted.
```

The binding subscribes to `ErrorsChanged` itself (`ValidatesOnNotifyDataErrors` is `True` by default). The empty name **was written** to the model and marked as an error at the same time: this approach does not forbid a value but reports it, so saving is blocked by `HasErrors`. For `abc` conversion to `int` failed: the setter was not called and `HasErrors` is `False` although the screen shows an error. The message comes from WPF in the UI language (the example sets `en-US`).

## When to use

| Approach | Fits | Does not fit |
|---|---|---|
| `ValidationRule` | input format of one field | business rules |
| `INotifyDataErrorInfo` | view model rules, related fields, async checks | one-off input without a model |
| an exception from a setter | a simple model | complex forms |

## Try it yourself

<details><summary>Remove <code>UpdateSourceTrigger=PropertyChanged</code>. When does the error appear?</summary>

Only when focus leaves the field: `TextBox.Text` defaults to `LostFocus`.

</details>

<details><summary>How do you disable "Save" while the view model has errors?</summary>

The command's `CanExecute` returns `!HasErrors` and is re-queried on `ErrorsChanged`. Conversion errors are invisible there: they are caught at the view level.

</details>

## Beginner mistakes

- ❌ Checking in a button handler with a `MessageBox` → ✅ validation in the binding.
- ❌ Treating `HasErrors == false` as enough → ✅ account for conversion errors.
- ❌ A rule without a message → ✅ say what to fix.

## Summary

- `ValidationRule` keeps a value out of the model.
- `INotifyDataErrorInfo` reports errors about a value already in the model.
- Binding errors are read through `Validation`.

**Next:** checking a customer name goes to a server and takes seconds — [13 · Threading and async](../13-threading-and-async/basics.en.md).

## Related materials

- [06 · MVVM and commands](../06-mvvm-and-commands/advanced.en.md)

## Sources

- [Data binding overview: data validation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/#data-validation)
- [INotifyDataErrorInfo](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifydataerrorinfo)
