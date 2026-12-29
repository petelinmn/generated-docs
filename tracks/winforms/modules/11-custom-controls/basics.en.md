---
title: "Custom controls: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md), [03 · Layout](../03-layout/basics.en.md) · **Time:** ~1 h

## What this module is about

A quantity field with "−" and "+" buttons is needed in both the order card and the edit form of **OrderDesk**. Copying three controls and their handlers into each form means fixing bugs twice. After this module you can assemble them into one control with a property and an event.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## A composite control

A **`UserControl`** is a container designed like a form and used like an ordinary control. The inner buttons and label are hidden; outside only the meaning shows: a value and a notice that it changed.

```mermaid
flowchart LR
    F["MainForm"] -->|Value| Q["QuantityBox"]
    Q -->|ValueChanged| F
    Q --> M["- button"]
    Q --> L["label"]
    Q --> P["+ button"]
```

Like a wall socket: you use two holes without knowing the wiring behind.

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class QuantityBox : UserControl
{
    private readonly Button _minus = new() { Text = "-", Width = 30, Dock = DockStyle.Left };
    private readonly Button _plus = new() { Text = "+", Width = 30, Dock = DockStyle.Right };
    private readonly Label _label = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
    private int _value;

    public QuantityBox()
    {
        Size = new Size(120, 27);
        Controls.Add(_label);
        Controls.Add(_minus);
        Controls.Add(_plus);
        _minus.Click += (_, _) => Value--;
        _plus.Click += (_, _) => Value++;
        _label.Text = "0";
    }

    [Category("Behavior"), Description("The ordered quantity."), DefaultValue(0)]
    public int Value
    {
        get => _value;
        set
        {
            var next = Math.Max(0, value);
            if (next == _value) return;
            _value = next;
            _label.Text = next.ToString();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? ValueChanged;

    public void Press(bool plus) => (plus ? _plus : _minus).PerformClick();
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new QuantityBox { Location = new Point(12, 12) };
        box.ValueChanged += (_, _) => Console.WriteLine($"  ValueChanged: {box.Value}");
        Controls.Add(box);

        Shown += (_, _) =>
        {
            box.Press(plus: true);
            box.Press(plus: true);
            box.Press(plus: false);
            box.Value = -5;
            box.Value = 0;
            var property = TypeDescriptor.GetProperties(box)[nameof(QuantityBox.Value)]!;
            Console.WriteLine($"designer: category={property.Category}, serialize={property.ShouldSerializeValue(box)}");
            box.Value = 3;
            Console.WriteLine($"designer: serialize={property.ShouldSerializeValue(box)}");
        };
    }
}
```

```text
  ValueChanged: 1
  ValueChanged: 2
  ValueChanged: 1
  ValueChanged: 0
designer: category=Behavior, serialize=False
  ValueChanged: 3
designer: serialize=True
```

- The `Value` property limits the value from below and raises `ValueChanged` only on a real change: assigning `-5` and `0` after zero printed nothing.
- The inner layout uses `Dock`, so the control can be stretched.
- `Category` and `Description` show in the designer's Properties window.
- `DefaultValue(0)` tells the designer not to write the value while it equals the default: `serialize=False`, after `Value = 3` it is `True`.
- The `Press` method exists only for the example, to click the inner buttons.

In Visual Studio such a control is created with Add → User Control; after building the project it appears in the Toolbox and is dragged onto a form.

## When to use

| Kind | Fits | Does not fit |
|---|---|---|
| `UserControl` | a block of several controls | changing one control's behavior |
| a control subclass | a digits-only box, a custom button | combining several controls |
| a `Control` subclass with `OnPaint` | a chart, a gauge | anything that already exists |

## Try it yourself

<details><summary>Remove the <code>if (next == _value) return;</code> check. What changes in the output?</summary>

Assigning <code>-5</code> and <code>0</code> also prints <code>ValueChanged: 0</code>.

</details>

<details><summary>Add a <code>Maximum</code> property. What else is needed for the project to build?</summary>

Configure serialization: <code>DefaultValue</code> or <code>DesignerSerializationVisibility</code>, otherwise error <code>WFO1000</code>.

</details>

## Beginner mistakes

- ❌ Exposing inner buttons → ✅ properties and events.
- ❌ Fixed coordinates inside → ✅ `Dock`, `TableLayoutPanel`.
- ❌ A control that knows a particular form → ✅ events.

## Summary

- A `UserControl` combines controls into one.
- A control's interface is properties and events.
- Attributes configure designer behavior.
- Raise a change event only on a change.

**Next:** there is no ready control for a sales chart — it must be drawn: [12 · GDI+ drawing](../12-drawing/basics.en.md).

## Related materials

- [WPF: custom controls](../../../wpf/modules/15-custom-controls/basics.en.md)

## Sources

- [User control overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls-design/usercontrol-overview)
- [Custom controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls-design/overview)
