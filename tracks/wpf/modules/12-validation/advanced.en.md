---
title: "Validation: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Exceptions and a custom error look

`ValidatesOnExceptions=True` turns a setter exception into a validation error. `Validation.ErrorTemplate` defines the look: the template is drawn over the control in the adorner layer, and `AdornedElementPlaceholder` marks the place of the control itself.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Window.Resources>
        <Style TargetType="TextBox">
            <Setter Property="Validation.ErrorTemplate">
                <Setter.Value>
                    <ControlTemplate>
                        <StackPanel>
                            <Border BorderBrush="Red" BorderThickness="1">
                                <AdornedElementPlaceholder x:Name="Target" />
                            </Border>
                            <TextBlock Foreground="Red" Text="{Binding [0].ErrorContent}" />
                        </StackPanel>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
            <Style.Triggers>
                <Trigger Property="Validation.HasError" Value="True">
                    <Setter Property="ToolTip"
                            Value="{Binding RelativeSource={RelativeSource Self}, Path=(Validation.Errors)[0].ErrorContent}" />
                </Trigger>
            </Style.Triggers>
        </Style>
    </Window.Resources>
    <TextBox x:Name="Quantity" Margin="8" Height="24" VerticalAlignment="Top"
             Text="{Binding Quantity, ValidatesOnExceptions=True, UpdateSourceTrigger=PropertyChanged}" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public class Order
{
    private int _quantity = 1;

    public int Quantity
    {
        get => _quantity;
        set => _quantity = value > 0 ? value : throw new ArgumentException("Quantity must be positive");
    }
}

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new Order();
        ContentRendered += (_, _) =>
        {
            Quantity.Text = "0";
            Console.WriteLine($"HasError={Validation.GetHasError(Quantity)}");
            Console.WriteLine($"ToolTip={Quantity.ToolTip}");
        };
    }
}
```

```text
HasError=True
ToolTip=Quantity must be positive
```

The tooltip is taken from `Validation.Errors`. The data context of the error template is the list of errors, so `{Binding [0].ErrorContent}` reads the first one.

## BindingGroup

When a rule spans several fields, group them in a `BindingGroup` and check together on save.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <StackPanel Margin="8">
        <StackPanel.BindingGroup>
            <BindingGroup x:Name="Form">
                <BindingGroup.ValidationRules>
                    <local:DeliveryRule ValidationStep="ConvertedProposedValue" />
                </BindingGroup.ValidationRules>
            </BindingGroup>
        </StackPanel.BindingGroup>
        <TextBox x:Name="Quantity" Text="{Binding Quantity}" />
        <CheckBox x:Name="Express" Content="Express" IsChecked="{Binding Express}" />
    </StackPanel>
</Window>
```

`MainWindow.xaml.cs`:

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

```text
10, express=True: Express delivery: at most 5 items; model=1, False
3, express=True: saved; model=3, True
```

Until `CommitEdit` passes, **none** of the group's fields is written to the model. `GetValue` reads the proposed value, not the one in the model.

## Asynchronous validation

`INotifyDataErrorInfo` allows errors that appear later: the view model starts a request and on the answer updates the list and raises `ErrorsChanged` on the UI thread. Discard a stale answer: the value may have changed while the request ran.

## Best practices

- Business rules in the view model or model, format rules in the binding.
- Show the error text, not just a border.
- Check everything again on the server.

## Common mistakes

- ❌ The `ErrorTemplate` is invisible without an `AdornerDecorator` in a custom window or dialog template.
- ❌ `ErrorsChanged` from a background thread.
- ❌ Expecting validation on form load: a rule runs on input by default (`ValidatesOnTargetUpdated=False`).

## Comparison with other tracks

The server has the same layers: [ASP.NET Core](../../../aspnet-core/overview.en.md) validates a request no matter what the client checked.

## Related materials

- [13 · Threading and async](../13-threading-and-async/advanced.en.md)

## Sources

- [Validation.ErrorTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.validation.errortemplate)
- [BindingGroup](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.bindinggroup)
