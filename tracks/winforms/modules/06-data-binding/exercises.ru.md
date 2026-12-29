---
title: "Упражнения: Привязка данных"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Привязка данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Карточка заказа

**Задача:** список заказов и два привязанных поля.

**Ожидаемый результат:**

```text
start          box=Anna/2 model=Anna/2 list=0
next row       box=Boris/1 model=Boris/1 list=1
typed          box=Bella/1 model=Bella/1 list=1
model changed  box=Bella/5 model=Bella/5 list=1
rows in list: 3
```

<details><summary>Подсказка</summary>

`BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrderDesk;

public class Order : INotifyPropertyChanged
{
    private string _customer = "";
    private int _quantity;

    public string Customer
    {
        get => _customer;
        set => Set(ref _customer, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => Set(ref _quantity, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 210);

        var orders = new BindingList<Order>
        {
            new() { Customer = "Anna", Quantity = 2 },
            new() { Customer = "Boris", Quantity = 1 }
        };
        var source = new BindingSource { DataSource = orders };

        var list = new ListBox { Location = new Point(12, 12), Size = new Size(296, 100), DataSource = source, DisplayMember = "Customer" };
        var customer = new TextBox { Location = new Point(12, 124), Width = 200 };
        var quantity = new NumericUpDown { Location = new Point(12, 156), Width = 80 };
        customer.DataBindings.Add("Text", source, "Customer", true, DataSourceUpdateMode.OnPropertyChanged);
        quantity.DataBindings.Add("Value", source, "Quantity", true, DataSourceUpdateMode.OnPropertyChanged);
        Controls.AddRange(list, customer, quantity);

        Shown += (_, _) =>
        {
            Report("start");
            source.Position = 1;
            Report("next row");
            customer.Text = "Bella";
            Report("typed");
            orders[1].Quantity = 5;
            Report("model changed");
            orders.Add(new Order { Customer = "Clara", Quantity = 3 });
            Console.WriteLine($"rows in list: {list.Items.Count}");

            void Report(string step) => Console.WriteLine(
                $"{step,-14} box={customer.Text}/{quantity.Value} model={((Order)source.Current!).Customer}/{((Order)source.Current!).Quantity} list={list.SelectedIndex}");
        };
    }
}
```

</details>

## 2. 🟡 Валюта в поле

**Задача:** показывать цену с « RUB», хранить `decimal`, переживать неверный ввод.

**Ожидаемый результат:**

```text
box=10.00 RUB
model=25.5 box=25.50 RUB
  binding error: Exception
  binding error: Exception
model=25.5 box=abc
after ReadValue: box=25.50 RUB
```

<details><summary>Подсказка</summary>

`Binding.Format`, `Parse`, `BindingComplete`, `ReadValue`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;
using System.Globalization;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed class Price : INotifyPropertyChanged
    {
        private decimal _value = 10m;
        public decimal Value
        {
            get => _value;
            set { _value = value; PropertyChanged?.Invoke(this, new(nameof(Value))); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public MainForm()
    {
        Text = "Order desk";
        var price = new Price();
        var box = new TextBox { Location = new Point(12, 12) };
        Controls.Add(box);

        var binding = new Binding("Text", price, nameof(Price.Value), true, DataSourceUpdateMode.OnPropertyChanged);
        binding.Format += (_, e) => e.Value = ((decimal)e.Value!).ToString("0.00", CultureInfo.InvariantCulture) + " RUB";
        binding.Parse += (_, e) =>
        {
            var text = ((string)e.Value!).Replace("RUB", "").Trim();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                e.Value = number;
        };
        binding.BindingComplete += (_, e) =>
        {
            if (e.BindingCompleteState != BindingCompleteState.Success)
                Console.WriteLine($"  binding error: {e.BindingCompleteState}");
        };
        box.DataBindings.Add(binding);

        Shown += (_, _) =>
        {
            Console.WriteLine($"box={box.Text}");
            box.Text = "25.5";
            binding.WriteValue();
            Console.WriteLine($"model={price.Value.ToString(CultureInfo.InvariantCulture)} box={box.Text}");
            box.Text = "abc";
            binding.WriteValue();
            Console.WriteLine($"model={price.Value.ToString(CultureInfo.InvariantCulture)} box={box.Text}");
            // Without this the unparsed text keeps the form from closing.
            binding.ReadValue();
            Console.WriteLine($"after ReadValue: box={box.Text}");
        };
    }
}
```

</details>

## 3. 🔴 Клиенты и их строки

**Задача:** master-detail из двух списков и добавление строки.

**Ожидаемый результат:**

```text
lines: Book, Pen
current: Boris
lines: Game
lines: Game, Dice; in model: 2
filtering: False, sorting: False
```

<details><summary>Подсказка</summary>

`new BindingSource(master, nameof(...))`, `AddNew`.

</details>

<details><summary>Решение</summary>

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class Line
{
    public string Product { get; set; } = "";
}

public class Customer
{
    public string Name { get; set; } = "";
    public BindingList<Line> Lines { get; } = [];
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 150);

        var data = new BindingList<Customer>
        {
            new() { Name = "Anna", Lines = { new() { Product = "Book" }, new() { Product = "Pen" } } },
            new() { Name = "Boris", Lines = { new() { Product = "Game" } } }
        };

        var customers = new BindingSource { DataSource = data };
        var lines = new BindingSource(customers, nameof(Customer.Lines));
        var master = new ListBox { Location = new Point(12, 12), Size = new Size(140, 120), DataSource = customers, DisplayMember = nameof(Customer.Name) };
        var detail = new ListBox { Location = new Point(168, 12), Size = new Size(140, 120), DataSource = lines, DisplayMember = nameof(Line.Product) };
        Controls.AddRange(master, detail);

        customers.CurrentChanged += (_, _) => Console.WriteLine($"current: {((Customer)customers.Current!).Name}");

        Shown += (_, _) =>
        {
            Console.WriteLine($"lines: {Texts(detail)}");
            master.SelectedIndex = 1;
            Console.WriteLine($"lines: {Texts(detail)}");

            var added = (Line)lines.AddNew()!;
            added.Product = "Dice";
            lines.EndEdit();
            lines.ResetCurrentItem();
            Console.WriteLine($"lines: {Texts(detail)}; in model: {data[1].Lines.Count}");

            Console.WriteLine($"filtering: {customers.SupportsFiltering}, sorting: {customers.SupportsSorting}");
        };
    }

    private static string Texts(ListBox list) =>
        string.Join(", ", list.Items.Cast<Line>().Select(l => l.Product));
}
```

</details>
