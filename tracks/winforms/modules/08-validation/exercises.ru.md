---
title: "Упражнения: Проверка ввода"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Проверка ввода

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Две проверки

**Задача:** имя и почта с `ErrorProvider`; «Save» сохраняет только верную форму.

**Ожидаемый результат:**

```text
  customer: Enter a name
  customer: Enter a name
  email: Enter an e-mail
not saved
  customer: ok
  customer: ok
  email: ok
saved
  customer: ok
```

<details><summary>Подсказка</summary>

`Validating`, `ValidateChildren`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class MainForm : Form
{
    private readonly ErrorProvider _errors = new();

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 130);
        AutoValidate = AutoValidate.EnableAllowFocusChange;

        var customer = new TextBox { Name = "customer", Location = new Point(12, 12), Width = 200 };
        var email = new TextBox { Name = "email", Location = new Point(12, 46), Width = 200 };
        var save = new Button { Text = "Save", Location = new Point(12, 84) };
        Controls.AddRange(customer, email, save);

        customer.Validating += (s, e) => Check((Control)s!, e, customer.Text.Trim().Length > 0, "Enter a name");
        email.Validating += (s, e) => Check((Control)s!, e, email.Text.Contains('@'), "Enter an e-mail");
        save.Click += (_, _) => Console.WriteLine(ValidateChildren() ? "saved" : "not saved");

        Shown += (_, _) =>
        {
            customer.Focus();
            save.PerformClick();
            customer.Text = "Anna";
            email.Text = "anna@example.com";
            save.PerformClick();
        };
    }

    private void Check(Control control, CancelEventArgs e, bool ok, string message)
    {
        _errors.SetError(control, ok ? "" : message);
        e.Cancel = !ok;
        Console.WriteLine($"  {control.Name}: {(ok ? "ok" : message)}");
    }
}
```

</details>

## 2. 🟡 Отмена без проверки

**Задача:** из пустого поля можно перейти к «Cancel», но не к «Help».

**Ожидаемый результат:**

```text
focus to Help:
  Validating, cancel=True
  moved=False, active=name
focus to Cancel:
  active=Cancel
  Validating, cancel=False
  Validated
```

<details><summary>Подсказка</summary>

`CausesValidation`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var name = new TextBox { Name = "name", Location = new Point(12, 12) };
        var help = new Button { Text = "Help", Location = new Point(12, 46) };
        var cancel = new Button { Text = "Cancel", Location = new Point(96, 46), CausesValidation = false };
        Controls.AddRange(name, help, cancel);

        name.Validating += (_, e) =>
        {
            e.Cancel = name.Text.Length == 0;
            Console.WriteLine($"  Validating, cancel={e.Cancel}");
        };
        name.Validated += (_, _) => Console.WriteLine("  Validated");

        Shown += (_, _) =>
        {
            name.Focus();
            Console.WriteLine("focus to Help:");
            Console.WriteLine($"  moved={help.Focus()}, active={ActiveControl!.Name}{ActiveControl!.Text}");
            Console.WriteLine("focus to Cancel:");
            cancel.Focus();
            Console.WriteLine($"  active={ActiveControl!.Text}");
            // An invalid field would not let the form close.
            name.Text = "Anna";
        };
    }
}
```

</details>

## 3. 🔴 Правило в модели

**Задача:** перенесите проверку имени в объект с `IDataErrorInfo` и свяжите `ErrorProvider` с `BindingSource`.

<details><summary>Подсказка</summary>

`ErrorProvider.DataSource`; вызывать `ErrorProvider.SetError` не нужно.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class Order : IDataErrorInfo
{
    public string Customer { get; set; } = "";

    public string Error => "";

    public string this[string member] =>
        member == nameof(Customer) && Customer.Trim().Length == 0 ? "Enter a name" : "";
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var source = new BindingSource { DataSource = new Order() };
        var customer = new TextBox { Location = new Point(12, 12), Width = 200 };
        customer.DataBindings.Add("Text", source, nameof(Order.Customer), true, DataSourceUpdateMode.OnPropertyChanged);
        Controls.Add(customer);
        var errors = new ErrorProvider { ContainerControl = this, DataSource = source };

        Shown += (_, _) =>
        {
            Console.WriteLine($"error: '{errors.GetError(customer)}'");
            customer.Text = "Anna";
            source.ResetCurrentItem();
            Console.WriteLine($"error: '{errors.GetError(customer)}'");
        };
    }
}
```

```text
error: 'Enter a name'
error: ''
```

</details>
