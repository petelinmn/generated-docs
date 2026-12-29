---
title: "Controls and events: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [C#: events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md) · **Time:** ~1 h

## What this module is about

In the [first module](../01-first-app/basics.en.md) the **OrderDesk** window could only open. Now the operator must type a customer name, click "Add" and see the order in a list. This takes **controls** and **events** — the way a control tells the program "I was clicked", "my text changed".

After this module you can assemble a simple input form in code and understand what the Visual Studio visual designer does.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## What an event is

An **event** is a list of methods a control calls when something happens. Subscribing is done with `+=`. Like a doorbell: the button does not know who is inside; it only rings, and whoever hears decides what to do.

```mermaid
sequenceDiagram
    participant U as user
    participant B as Button
    participant H as your handler
    U->>B: click
    B->>H: Click(sender, e)
    H-->>B: return
```

A subscribed method is called a **handler**. For most WinForms events it takes two parameters: `sender` — the object that raised the event, and `e` — the details. `Click` has no details (`EventArgs`), for the keyboard or mouse `e` carries the key or coordinates.

## Basic controls

| Control | For | Main property | Main event |
|---|---|---|---|
| `Label` | a caption | `Text` | — |
| `TextBox` | text input | `Text` | `TextChanged` |
| `Button` | an action | `Text`, `Enabled` | `Click` |
| `CheckBox` | yes or no | `Checked` | `CheckedChanged` |
| `ComboBox` | a choice from a drop-down | `Items`, `SelectedItem` | `SelectedIndexChanged` |
| `ListBox` | a list of rows | `Items`, `SelectedItem` | `SelectedIndexChanged` |
| `NumericUpDown` | a number within limits | `Value`, `Minimum`, `Maximum` | `ValueChanged` |

## An order input form

`MainForm.cs`:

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

`PerformClick` clicks a button from code — here it stands in for the user so that the result shows in the console.

```text
click while disabled  enabled=False orders=0
name typed            enabled=True  orders=0
  handler: sender is "Add" button
click                 enabled=False orders=1
  handler: sender is "Add" button
second click          enabled=False orders=2
```

- The first `PerformClick` did nothing: a disabled button (`Enabled = false`) has no click.
- Assigning `_customer.Text` from code raised `TextChanged`, and the button became enabled. The event arrives no matter who changed the text.
- In the handler `sender` is the button itself; it is cast to the needed type.
- `_customer.Clear()` raised `TextChanged` again, and the button became disabled.
- `AcceptButton` names the button the Enter key "presses".

## Value change events

Selection controls have quirks worth seeing once.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(320, 160);

        var urgent = new CheckBox { Text = "Urgent", Location = new Point(12, 12) };
        var city = new ComboBox { Location = new Point(12, 44), DropDownStyle = ComboBoxStyle.DropDownList };
        var quantity = new NumericUpDown { Location = new Point(12, 80), Minimum = 1, Maximum = 10 };
        Controls.AddRange(urgent, city, quantity);

        urgent.CheckedChanged += (_, _) => Console.WriteLine($"CheckedChanged: {urgent.Checked}");
        city.SelectedIndexChanged += (_, _) => Console.WriteLine($"SelectedIndexChanged: {city.SelectedItem}");
        quantity.ValueChanged += (_, _) => Console.WriteLine($"ValueChanged: {quantity.Value}");

        Shown += (_, _) =>
        {
            urgent.Checked = true;
            city.Items.AddRange("Moscow", "Kazan");
            city.SelectedIndex = 1;
            city.SelectedIndex = 1;
            quantity.Value = 3;
            try
            {
                quantity.Value = 50;
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"50 rejected, value is still {quantity.Value}");
            }
        };
    }
}
```

```text
CheckedChanged: True
SelectedIndexChanged: Kazan
ValueChanged: 3
50 rejected, value is still 3
```

- `SelectedIndexChanged` arrived on assignment from code but **not** on assigning the same value again: the event reports a change.
- `ComboBoxStyle.DropDownList` forbids typing your own value — only choosing from the list.
- `NumericUpDown` does not accept a value outside `Minimum`–`Maximum`: from code it is an exception.

## The designer and Designer.cs

In Visual Studio forms are usually assembled with the mouse in the **designer**: controls are dragged onto the form, properties set in the Properties window, a double click on a button creates a handler. The designer keeps no separate markup file — it writes ordinary C# into the `InitializeComponent` method. The form class is split into two `partial` parts: `MainForm.Designer.cs` holds what the designer created, `MainForm.cs` your code.

`MainForm.Designer.cs`:

```csharp
namespace OrderDesk;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Button saveButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        saveButton = new Button();
        SuspendLayout();
        saveButton.Location = new Point(12, 12);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(94, 29);
        saveButton.Text = "Save";
        saveButton.Click += saveButton_Click;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 120);
        Controls.Add(saveButton);
        Text = "Order desk";
        ResumeLayout(false);
    }
}
```

`MainForm.cs`:

```csharp
namespace OrderDesk;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        Shown += (_, _) => saveButton.PerformClick();
    }

    private void saveButton_Click(object? sender, EventArgs e) =>
        Console.WriteLine($"{saveButton.Name}: saved");
}
```

```text
saveButton: saved
```

- Each control is a field of the class, so every method of the form can reach it.
- `Name` matches the field name: the designer and code find the control by it.
- The subscription `saveButton.Click += saveButton_Click` is in `Designer.cs`, the method itself in your file.
- The designer rewrites `Designer.cs` on every change of the form. Do not put your own calculations, loops or conditions there: they are lost or break the designer.

## When to use

| Way of building a form | Fits | Does not fit |
|---|---|---|
| the designer | ordinary forms with a fixed set of controls | controls whose number depends on data |
| code | dynamic forms, examples, shared parts | large forms with precise placement |

For many similar rows do not create hundreds of controls; use `ListBox`, `ListView` or [`DataGridView`](../07-datagridview/basics.en.md).

## Try it yourself

<details><summary>Subscribe <code>_add.Click += OnAddClick</code> twice. What appears in the list after one click?</summary>

Two rows: the first with the name, the second empty. The handler is called twice, and after the first call the box is already cleared.

</details>

<details><summary>Replace <code>IsNullOrWhiteSpace</code> with <code>IsNullOrEmpty</code>. What changes?</summary>

A name made of spaces enables the button, and a meaningless order gets into the list.

</details>

<details><summary>Set <code>urgent.Checked = true</code> once more. Does the event arrive?</summary>

No: the value did not change.

</details>

## Beginner mistakes

- ❌ Writing `_add.Click += OnAddClick()` → ✅ without parentheses: the method itself is passed.
- ❌ Editing `Designer.cs` by hand for logic → ✅ write in `MainForm.cs`.
- ❌ Subscribing in a method called many times → ✅ once, in the constructor.
- ❌ Keeping names like `button1`, `textBox3` → ✅ meaningful names.

## Summary

- A control is an object with properties and events; handlers subscribe with `+=`.
- `sender` says who raised the event, `e` gives details.
- Change events arrive for changes from code too, but not on assigning the same value.
- The designer writes C# into `Designer.cs`; logic lives in the main form file.

**Next:** the controls sit at coordinates and do not move when the window is stretched. How to fix it — [03 · Layout](../03-layout/basics.en.md).

## Related materials

- [C#: delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [WPF: controls and content](../../../wpf/modules/04-controls-and-content/basics.en.md)

## Sources

- [Events overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/events)
- [Control.Click](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.click)
- [ComboBox](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.combobox)
