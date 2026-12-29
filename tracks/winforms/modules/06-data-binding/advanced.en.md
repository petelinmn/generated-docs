---
title: "Data binding: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Formatting and parsing values

The `Format` event turns an object value into what the user sees, `Parse` turns it back. Conversion errors are reported by `BindingComplete`.

`MainForm.cs`:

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

```text
box=10.00 RUB
model=25.5 box=25.50 RUB
  binding error: Exception
  binding error: Exception
model=25.5 box=abc
after ReadValue: box=25.50 RUB
```

- `25.5` was parsed and written into the model, the box was reformatted.
- `abc` did not parse: the model did not change and the bad text stayed.
- While a value fails validation focus does not leave and the form cannot be closed with X. So the example restores the value with `ReadValue`; an application offers cancel (Esc) or a button with `CausesValidation = false` ([module 08](../08-validation/basics.en.md)).

## Master and detail

A second `BindingSource` built on the first one with a collection property name always shows the rows of the current object.

`MainForm.cs`:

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

```text
lines: Book, Pen
current: Boris
lines: Game
lines: Game, Dice; in model: 2
filtering: False, sorting: False
```

- Switching the customer switched the line list with no code.
- `AddNew` created an object and added it to the model, `ResetCurrentItem` re-read it for the list: `Line` has no notifications.
- `BindingList<T>` can neither filter nor sort: `SupportsFiltering` and `SupportsSorting` are `False`. `Filter` and `Sort` work on sources like a `DataView`; for your own objects assign a selected list.

## Best practices

- One `BindingSource` per data set.
- Member names through `nameof`.
- A shared base class with a `Set` method for notifications.
- `formattingEnabled: true` in `DataBindings.Add`.

## Common mistakes

- ❌ Changing a `BindingList<T>` from a background thread.
- ❌ Expecting `BindingSource` over a `BindingList<T>` to filter.
- ❌ Not calling `EndEdit` before saving.

## Comparison with other tracks

WPF builds the UI around binding and `DataContext`, with templates and converters. WinForms binding is simpler: property to property, conversion through events.

## Related materials

- [14 · Application architecture](../14-application-architecture/basics.en.md)

## Sources

- [Binding.Format](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.binding.format)
- [BindingSource.Filter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource.filter)
