---
title: "Упражнения: Элементы и события"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Элементы и события

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Добавление заказа

**Задача:** поле, кнопка и список; кнопка активна только при непустом имени.

**Ожидаемый результат:**

```text
click                 enabled=False orders=1
```

<details><summary>Подсказка</summary>

`TextChanged`, `Enabled`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };
    private readonly Button _add = new() { Location = new Point(224, 11), Text = "Add", Enabled = false };
    private readonly ListBox _orders = new() { Location = new Point(12, 48), Size = new Size(287, 100) };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(311, 160);
        Controls.AddRange(_customer, _add, _orders);
        AcceptButton = _add;

        _customer.TextChanged += (_, _) => _add.Enabled = !string.IsNullOrWhiteSpace(_customer.Text);
        _add.Click += OnAddClick;

        Shown += (_, _) =>
        {
            _add.PerformClick();
            Report("click while disabled");
            _customer.Text = "Anna";
            Report("name typed");
            _add.PerformClick();
            Report("click");
            _customer.Text = "Boris";
            _add.PerformClick();
            Report("second click");
        };
    }

    private void OnAddClick(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        _orders.Items.Add(_customer.Text);
        Console.WriteLine($"  handler: sender is \"{button.Text}\" button");
        _customer.Clear();
    }

    private void Report(string step) =>
        Console.WriteLine($"{step,-21} enabled={_add.Enabled,-5} orders={_orders.Items.Count}");
}
```

</details>

## 2. 🟡 Общий обработчик

**Задача:** три кнопки городов с одним методом-обработчиком.

**Ожидаемый результат:**

```text
method: Moscow, Tag=1
```

<details><summary>Подсказка</summary>

`sender`, `Tag`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 160);
        var buttons = new List<Button>();
        for (var i = 0; i < 3; i++)
        {
            var city = new[] { "Moscow", "Kazan", "Tver" }[i];
            var button = new Button { Text = city, Tag = i + 1, Location = new Point(12, 12 + i * 32) };
            button.Click += (_, _) => Console.WriteLine($"lambda: city={city}, i={i}");
            button.Click += OnCityClick;
            buttons.Add(button);
            Controls.Add(button);
        }

        Shown += (_, _) =>
        {
            buttons[0].PerformClick();
            Console.WriteLine("-- unsubscribed --");
            buttons[0].Click -= OnCityClick;
            buttons[0].PerformClick();
        };
    }

    private void OnCityClick(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        Console.WriteLine($"method: {button.Text}, Tag={button.Tag}");
    }
}
```

</details>

## 3. 🔴 Своё событие

**Задача:** блок ввода, сообщающий о новом заказе событием `OrderAdded`.

**Ожидаемый результат:**

```text
added: Anna
```

<details><summary>Подсказка</summary>

`EventHandler<TEventArgs>`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class OrderAddedEventArgs(string customer) : EventArgs
{
    public string Customer { get; } = customer;
}

public class OrderInput : FlowLayoutPanel
{
    private readonly TextBox _name = new() { Width = 160 };
    private readonly Button _add = new() { Text = "Add" };

    public event EventHandler<OrderAddedEventArgs>? OrderAdded;

    public OrderInput()
    {
        AutoSize = true;
        Controls.AddRange(_name, _add);
        _add.Click += (_, _) => OrderAdded?.Invoke(this, new OrderAddedEventArgs(_name.Text));
    }

    public void Enter(string customer)
    {
        _name.Text = customer;
        _add.PerformClick();
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var input = new OrderInput();
        input.OrderAdded += (_, e) => Console.WriteLine($"added: {e.Customer}");
        Controls.Add(input);
        Shown += (_, _) => input.Enter("Anna");
    }
}
```

</details>
