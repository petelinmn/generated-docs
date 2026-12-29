---
title: "Проверка ввода: базовая теория"
lang: ru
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

# Проверка ввода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Привязка данных](../05-data-binding/basics.ru.md), [06 · MVVM и команды](../06-mvvm-and-commands/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператор **OrderDesk** вводит `-2` или `abc` в поле количества. Без проверки приложение либо молча оставит старое значение, либо сохранит неверное. Нужно не пустить ошибку в модель и показать, что не так.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## Где проверять

Проверка встроена в [привязку](../05-data-binding/basics.ru.md): значение идёт от элемента к модели через несколько шагов, и на каждом может быть отклонено.

```mermaid
flowchart LR
    T["text"] --> R["ValidationRule"] --> C["type conversion"] --> S["property setter"] --> M["model"]
```

## ValidationRule

Правило — класс с методом `Validate`, который подключают к конкретной привязке.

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

Неверные значения `-2` и `abc` до модели не дошли: там остаётся последнее правильное `5`, а на экране — введённый текст. `Validation.GetHasError` и `GetErrors` сообщают о проблеме; по умолчанию WPF обводит поле красной рамкой.

## INotifyDataErrorInfo

В [MVVM](../06-mvvm-and-commands/basics.ru.md) правила принадлежат view model: так их можно проверить тестом и применить сразу к нескольким полям. Для этого view model реализует `INotifyDataErrorInfo`: отдаёт ошибки по имени свойства и сообщает об их изменении.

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

Привязка подписывается на `ErrorsChanged` сама (свойство `ValidatesOnNotifyDataErrors` по умолчанию `True`). Пустое имя **записано** в модель, и при этом помечено ошибкой: этот способ не запрещает значение, а сообщает о нём, поэтому сохранение блокируют по `HasErrors`. Для `abc` преобразование к `int` не удалось: сеттер не вызывался и `HasErrors` равен `False`, хотя на экране ошибка. Сообщение взято из WPF на языке интерфейса (в примере задан `en-US`).

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| `ValidationRule` | формат ввода одного поля | бизнес-правила |
| `INotifyDataErrorInfo` | правила view model, связанные поля, асинхронные проверки | разовый ввод без модели |
| исключение из сеттера | простая модель | сложные формы |

## Попробуйте сами

<details><summary>Убрать <code>UpdateSourceTrigger=PropertyChanged</code>. Когда появится ошибка?</summary>

Только при уходе фокуса из поля: у `TextBox.Text` по умолчанию `LostFocus`.

</details>

<details><summary>Как запретить кнопку «Сохранить» при ошибках view model?</summary>

`CanExecute` команды возвращает `!HasErrors` и перепроверяется при `ErrorsChanged`. Ошибки преобразования так не видны: их ловят на уровне вида.

</details>

## Ошибки новичка

- ❌ Проверка в обработчике кнопки с `MessageBox` → ✅ проверка в привязке.
- ❌ Считать `HasErrors == false` достаточным → ✅ учитывать ошибки преобразования.
- ❌ Правило без сообщения → ✅ объяснить, что исправить.

## Итоги

- `ValidationRule` не пускает значение в модель.
- `INotifyDataErrorInfo` сообщает об ошибках значения, которое в модели уже есть.
- Ошибки привязки читаются через `Validation`.

**Дальше:** проверка имени клиента идёт на сервер и занимает секунды — [13 · Потоки и async](../13-threading-and-async/basics.ru.md).

## Связанные материалы

- [06 · MVVM и команды](../06-mvvm-and-commands/advanced.ru.md)

## Источники

- [Data binding overview: data validation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/#data-validation)
- [INotifyDataErrorInfo](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifydataerrorinfo)
