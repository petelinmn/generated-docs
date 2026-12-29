---
title: "Проверка ввода: продвинутая теория"
lang: ru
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

# Проверка ввода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Исключения и свой вид ошибки

`ValidatesOnExceptions=True` превращает исключение сеттера в ошибку проверки. `Validation.ErrorTemplate` задаёт вид: шаблон рисуется поверх элемента в слое украшений (adorner layer), а `AdornedElementPlaceholder` обозначает место самого элемента.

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

Подсказка взята из `Validation.Errors`. Контекст данных шаблона ошибки — список ошибок, поэтому `{Binding [0].ErrorContent}` читает первую.

## BindingGroup

Когда правило касается нескольких полей сразу, их объединяют в `BindingGroup` и проверяют вместе при сохранении.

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

Пока `CommitEdit` не прошёл проверку, в модель не записано **ни одно** поле группы. `GetValue` читает предлагаемое значение, а не то, что в модели.

## Асинхронная проверка

`INotifyDataErrorInfo` допускает ошибки, появляющиеся позже: view model запускает запрос, а получив ответ, обновляет список и вызывает `ErrorsChanged` в UI-потоке. Устаревший ответ отбрасывают: пока шёл запрос, значение могли изменить.

## Лучшие практики

- Бизнес-правила — во view model или модели, формат — в правилах привязки.
- Показывать текст ошибки, а не только рамку.
- Проверять всё ещё раз на сервере.

## Частые ошибки

- ❌ `ErrorTemplate` не виден без `AdornerDecorator` в своём шаблоне окна или диалога.
- ❌ `ErrorsChanged` из фонового потока.
- ❌ Ожидать проверки при загрузке формы: правило по умолчанию срабатывает на ввод (`ValidatesOnTargetUpdated=False`).

## Сравнение с другими треками

Те же уровни проверки есть на сервере: [ASP.NET Core](../../../aspnet-core/overview.ru.md) проверяет запрос независимо от того, что проверил клиент.

## Связанные материалы

- [13 · Потоки и async](../13-threading-and-async/advanced.ru.md)

## Источники

- [Validation.ErrorTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.validation.errortemplate)
- [BindingGroup](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.bindinggroup)
