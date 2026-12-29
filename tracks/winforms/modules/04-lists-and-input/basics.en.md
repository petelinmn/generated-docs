---
title: "Lists and input: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Lists and input: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md), [03 · Layout](../03-layout/basics.en.md) · **Time:** ~1 h

## What this module is about

So far the **OrderDesk** order list was a plain `ListBox`: one line of text per order. The operator needs "customer, city, total" columns, a tree of product categories, and fields that are hard to fill with nonsense. After this module you can choose a control for a list and for input and set up comfortable keyboard work.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## The big picture

A list is a container of row objects. `ListBox` holds any objects and shows one column. `ListView` holds `ListViewItem`s: the first column is the item's own text, the rest are its `SubItems`. `TreeView` holds `TreeNode`s, each with its own collection of child nodes.

```mermaid
flowchart TD
    TV["TreeView"] --> N1["TreeNode: Books"] --> N2["TreeNode: Science"]
    LV["ListView"] --> I["ListViewItem (column 1, Tag)"] --> S["SubItems (columns 2, 3)"]
```

Like a file explorer: a folder tree on the left, the contents with columns on the right.

## Columns and a tree

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly ListView _orders = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true };
    private readonly TreeView _categories = new() { Dock = DockStyle.Left, Width = 140 };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(520, 220);
        Controls.Add(_orders);
        Controls.Add(_categories);

        _orders.Columns.Add("Customer", 160);
        _orders.Columns.Add("City", 100);
        _orders.Columns.Add("Total", 80, HorizontalAlignment.Right);
        AddOrder("Anna", "Kazan", 120.50m);
        AddOrder("Boris", "Moscow", 80m);

        var books = _categories.Nodes.Add("Books");
        books.Nodes.Add("Fiction");
        books.Nodes.Add("Science");
        _categories.Nodes.Add("Games");

        _categories.AfterSelect += (_, e) => Console.WriteLine($"category: {e.Node!.FullPath}, level {e.Node.Level}");

        Shown += (_, _) =>
        {
            _categories.SelectedNode = books.Nodes[1];
            _orders.Items[1].Selected = true;
            var row = _orders.SelectedItems[0];
            Console.WriteLine($"row: {row.Text} | {row.SubItems[1].Text} | {row.SubItems[2].Text}");
            Console.WriteLine($"tag type: {row.Tag!.GetType().Name}");
            Console.WriteLine($"rows: {_orders.Items.Count}, root nodes: {_categories.Nodes.Count}, all nodes: {_categories.GetNodeCount(true)}");
        };
    }

    private void AddOrder(string customer, string city, decimal total)
    {
        var item = new ListViewItem([customer, city, total.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)])
        {
            Tag = new Order(customer, city, total)
        };
        _orders.Items.Add(item);
    }

    private sealed record Order(string Customer, string City, decimal Total);
}
```

```text
category: Books\Science, level 1
row: Boris | Moscow | 80.00
tag type: Order
rows: 2, root nodes: 2, all nodes: 4
```

- `View.Details` turns columns on; without it `ListView` shows icons or a simple list.
- The order of `Controls.Add` matters for `Dock`: the `Fill` control is added first ([module 03](../03-layout/basics.en.md)).
- `Tag` holds the `Order` object itself. Column text is only a presentation; data is taken from `Tag`, not parsed back from strings.
- A node's `FullPath` is joined from its ancestors' texts, `Level` counts from zero.
- `Nodes.Count` counts direct children only, `GetNodeCount(true)` all of them.

## Input fields per data type

| Data | Control | What it keeps out |
|---|---|---|
| a choice from a set | `ComboBox` (`DropDownList`) | a value not in the list |
| patterned text | `MaskedTextBox` | letters where digits belong |
| a number | `NumericUpDown` | out of range |
| a date | `DateTimePicker` | a date that does not exist |
| yes or no | `CheckBox` | — |
| one of a few options | `RadioButton`s in one container | two at once |

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private sealed record City(int Id, string Name);

    private readonly ComboBox _city = new() { Location = new Point(12, 12), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly MaskedTextBox _phone = new() { Location = new Point(12, 44), Width = 180, Mask = "+7 (000) 000-00-00" };
    private readonly DateTimePicker _date = new() { Location = new Point(12, 76), Width = 180 };

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(210, 120);
        Controls.AddRange(_city, _phone, _date);

        _city.DisplayMember = nameof(City.Name);
        _city.ValueMember = nameof(City.Id);
        _city.Items.AddRange(new City(10, "Kazan"), new City(20, "Moscow"));
        _date.MinDate = new DateTime(2027, 1, 1);

        Shown += (_, _) =>
        {
            _city.SelectedIndex = 1;
            var city = (City)_city.SelectedItem!;
            Console.WriteLine($"shown: {_city.Text}, id {city.Id}");

            _phone.Text = "9123";
            Console.WriteLine($"phone: '{_phone.Text}' complete={_phone.MaskCompleted}");
            _phone.Text = "9123456789";
            Console.WriteLine($"phone: '{_phone.Text}' complete={_phone.MaskCompleted}");

            _date.Value = new DateTime(2027, 3, 5);
            Console.WriteLine($"date: {_date.Value:yyyy-MM-dd}");
            try
            {
                _date.Value = new DateTime(2026, 1, 1);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("date before MinDate: ArgumentOutOfRangeException");
            }
        };
    }
}
```

```text
shown: Moscow, id 20
phone: '+7 (912) 3  -  -' complete=False
phone: '+7 (912) 345-67-89' complete=True
date: 2027-03-05
date before MinDate: ArgumentOutOfRangeException
```

- `DisplayMember` is the name of the property shown; `SelectedItem` returns the whole `City` object, so `Id` is available without a lookup.
- In a mask `0` is a required digit. Incomplete input is not rejected: `Text` keeps empty positions and `MaskCompleted` is `false`. You check it yourself ([module 08](../08-validation/basics.en.md)).
- `DateTimePicker` does not accept a date before `MinDate`: from code it is an exception.

## Focus and keyboard

**Focus** is the control that receives key presses. An operator entering hundreds of orders does not reach for the mouse: Tab moves to the next field, Alt + letter to a specific one. `TabIndex` sets the order, `&` before a letter sets it. A `Label` mnemonic moves focus to the next control by `TabIndex`, since a label itself takes no focus.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(260, 130);

        // Controls are added in one order, TabIndex sets another.
        var save = new Button { Name = "save", Text = "&Save", Location = new Point(12, 76), TabIndex = 4 };
        var cityLabel = new Label { Text = "C&ity", Location = new Point(12, 47), AutoSize = true, TabIndex = 2 };
        var city = new TextBox { Name = "city", Location = new Point(90, 44), TabIndex = 3 };
        var nameLabel = new Label { Text = "&Customer", Location = new Point(12, 15), AutoSize = true, TabIndex = 0 };
        var name = new TextBox { Name = "name", Location = new Point(90, 12), TabIndex = 1 };
        Controls.AddRange(save, cityLabel, city, nameLabel, name);

        foreach (Control control in new Control[] { name, city, save })
        {
            control.Enter += (s, _) => Console.WriteLine($"  Enter {((Control)s!).Name}");
            control.Leave += (s, _) => Console.WriteLine($"  Leave {((Control)s!).Name}");
        }

        Shown += (_, _) =>
        {
            Console.WriteLine($"focused at start: {ActiveControl?.Name}");
            Console.WriteLine("Tab:");
            SelectNextControl(ActiveControl, true, true, true, true);
            Console.WriteLine("Tab:");
            SelectNextControl(ActiveControl, true, true, true, true);
            Console.WriteLine("Alt+I:");
            ProcessMnemonic('i');
            Console.WriteLine($"focused at end: {ActiveControl?.Name}");
        };
    }

    private void ProcessMnemonic(char key) => ProcessDialogChar(key);
}
```

`SelectNextControl` here does what the Tab key does, and `ProcessDialogChar` what Alt + letter does.

```text
  Enter name
focused at start: name
Tab:
  Leave name
  Enter city
Tab:
  Leave city
  Enter save
Alt+I:
  Leave save
  Enter city
focused at end: city
```

- The controls were added in another order, but traversal follows `TabIndex`: `name`, `city`, `save`.
- `Enter` and `Leave` arrive when focus is gained and lost. The first `Enter` happened before `Shown`.
- Alt+I is the mnemonic of the `C&ity` label: focus went to the `city` box, the next after the label.

## When to use

| Control | Fits | Does not fit, use instead |
|---|---|---|
| `ListBox` | a short list of rows | columns — `ListView` |
| `ListView` | viewing rows with columns, icons | cell editing — `DataGridView` |
| `TreeView` | hierarchy: folders, categories | flat data — `ListView` |
| `ComboBox` | a choice among dozens | 2–4 options — `RadioButton` |

## Try it yourself

<details><summary>Remove <code>FullRowSelect = true</code>. How does selection change?</summary>

Only the first column is highlighted and reacts to a click.

</details>

<details><summary>Set <code>DropDownStyle = ComboBoxStyle.DropDown</code>. What becomes possible?</summary>

The user can type a city that is not in the list; then `SelectedItem` is `null` and the text is in `Text`.

</details>

<details><summary>Swap the <code>TabIndex</code> of <code>name</code> and <code>city</code>. Which field does input start in?</summary>

`city`: on opening, focus goes to the control with the smallest `TabIndex` among those that accept it.

</details>

## Beginner mistakes

- ❌ Parsing column text back into a number → ✅ keep the object in `Tag`.
- ❌ Leaving the Tab order as it happened → ✅ set `TabIndex`.
- ❌ A free `TextBox` for a city or a date → ✅ a field per data type.

## Summary

- `ListView` shows columns, `TreeView` a hierarchy; data is tied to a row through `Tag`.
- Specialized fields keep some wrong values out but do not replace validation.
- `TabIndex` and mnemonics make a form comfortable from the keyboard.

**Next:** all fields are still on the main form. Editing an order is better in a separate window — [05 · Forms and dialogs](../05-forms-and-dialogs/basics.en.md).

## Related materials

- [WPF: lists and templates](../../../wpf/modules/11-items-and-collections/basics.en.md)

## Sources

- [ListView control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/listview-control-windows-forms)
- [TreeView class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.treeview)
- [MaskedTextBox.Mask](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.maskedtextbox.mask)
- [Control.TabIndex](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.tabindex)
