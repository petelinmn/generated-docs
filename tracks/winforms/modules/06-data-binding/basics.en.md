---
title: "Data binding: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Lists and input](../04-lists-and-input/basics.en.md), [C#: events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md) · **Time:** ~1 h

## What this module is about

The order card in **OrderDesk** is an `Order` object and a few fields. Without help you would copy values into fields on selecting a row and back on editing. After this module binding does it: select a row and the fields fill, edit a field and the object changes.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## The big picture

**Data binding** is the rule "this control property shows that object property". A `BindingSource` sits between the form and the list of objects: it remembers which row is current, and all bound controls look at it.

```mermaid
flowchart LR
    L["BindingList of Order"] <--> S["BindingSource (Current)"]
    S <--> LB["ListBox: DataSource"]
    S <--> TB["TextBox: Text = Customer"]
    S <--> NU["NumericUpDown: Value = Quantity"]
```

Like a bookmark in an order book: everyone looks at the page it marks.

## Change notifications

Binding learns of a change only from the data itself. An object reports a property change with the `PropertyChanged` event of `INotifyPropertyChanged`, a list reports additions and removals through `BindingList<T>`.

`MainForm.cs`:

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

```text
start          box=Anna/2 model=Anna/2 list=0
next row       box=Boris/1 model=Boris/1 list=1
typed          box=Bella/1 model=Bella/1 list=1
model changed  box=Bella/5 model=Bella/5 list=1
rows in list: 3
```

- Changing `Position` moved the second order's data into the fields.
- Typing in the box changed the object: `OnPropertyChanged` writes the value immediately. By default (`OnValidation`) that happens when the field loses focus.
- The change of `orders[1].Quantity` from code appeared in the field thanks to `PropertyChanged`.
- The order added to the `BindingList<T>` went straight into the `ListBox`.

## What happens without notifications

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class MainForm : Form
{
    private sealed class Silent { public string Name { get; set; } = "old"; }

    public MainForm()
    {
        Text = "Order desk";

        var silent = new Silent();
        var box = new TextBox { Location = new Point(12, 12) };
        var plain = new List<Silent> { silent };
        var list = new ListBox { Location = new Point(12, 44), DisplayMember = "Name", DataSource = plain };
        box.DataBindings.Add("Text", silent, "Name");
        Controls.AddRange(box, list);

        Shown += (_, _) =>
        {
            silent.Name = "new";
            Console.WriteLine($"no INotifyPropertyChanged: box={box.Text}");
            plain.Add(new Silent());
            Console.WriteLine($"List<T>: items in list={list.Items.Count}, in data={plain.Count}");

            var bound = new BindingList<Silent>();
            var other = new ListBox { Location = new Point(150, 44), DisplayMember = "Name", DataSource = bound };
            Controls.Add(other);
            bound.Add(new Silent());
            Console.WriteLine($"BindingList<T>: items in list={other.Items.Count}");

            var wrong = new TextBox();
            Controls.Add(wrong);
            try
            {
                wrong.DataBindings.Add("Text", silent, "Nmae");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"typo in member: {e.GetType().Name}");
            }
        };
    }
}
```

```text
no INotifyPropertyChanged: box=old
List<T>: items in list=1, in data=2
BindingList<T>: items in list=1
typo in member: ArgumentException
```

- The object without `INotifyPropertyChanged` changed, but the field shows the old value.
- `List<T>` does not report additions: two rows in data, one on screen.
- A typo in a member name shows up only at run time — use `nameof(...)`.

## When to use

| Way | Fits | Does not fit |
|---|---|---|
| binding | editing objects, lists, tables | one-off output, complex display logic |
| manual copying | a dialog with two fields | many fields and a changing current record |

## Try it yourself

<details><summary>Remove <code>DataSourceUpdateMode.OnPropertyChanged</code>. What is in the model after "typed"?</summary>

The old name: the write happens when the field is validated on leaving focus.

</details>

<details><summary>Replace <code>BindingList</code> with <code>List</code> in the first example. What changes?</summary>

After <code>orders.Add</code> the <code>ListBox</code> still shows two rows.

</details>

## Beginner mistakes

- ❌ `List<T>` as the source of a changing list → ✅ `BindingList<T>`.
- ❌ Properties without notifications → ✅ `INotifyPropertyChanged`.
- ❌ Binding controls to different sources → ✅ to one `BindingSource`.

## Summary

- Binding moves values between a control and an object.
- `BindingSource` defines the current row.
- Changes are reported by `INotifyPropertyChanged` and `BindingList<T>`.
- `DataSourceUpdateMode` decides when a value reaches the object.

**Next:** a one-column list is not enough. An editable table is [07 · DataGridView](../07-datagridview/basics.en.md).

## Related materials

- [WPF: data binding](../../../wpf/modules/05-data-binding/basics.en.md)

## Sources

- [Data binding overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/data/overview)
- [BindingSource](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource)
- [INotifyPropertyChanged](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.inotifypropertychanged)
