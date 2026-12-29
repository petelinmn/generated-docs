---
title: "Exercises: Custom controls"
lang: en
track: winforms
kind: module
doc: exercises
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Custom controls

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 A quantity counter

**Task:** a "− value +" control with a property and an event.

**Expected result:**

```text
  ValueChanged: 1
  ValueChanged: 2
  ValueChanged: 1
  ValueChanged: 0
designer: category=Behavior, serialize=False
  ValueChanged: 3
designer: serialize=True
```

<details><summary>Hint</summary>

`UserControl`, `Dock`, `DefaultValue`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A digits-only box

**Task:** a `TextBox` subclass keeping letters out.

**Expected result:**

```text
text=123, events=5
is TextBox: True
set from code: abc
```

<details><summary>Hint</summary>

`OnKeyPress`, `e.Handled`, `base`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class DigitsBox : TextBox
{
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
        base.OnKeyPress(e); // subscribers still get the event
    }

    public void Type(string text)
    {
        foreach (var c in text)
        {
            var e = new KeyPressEventArgs(c);
            OnKeyPress(e);
            if (!e.Handled) AppendText(c.ToString());
        }
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new DigitsBox { Location = new Point(12, 12), Name = "quantity" };
        var seen = 0;
        box.KeyPress += (_, _) => seen++;
        Controls.Add(box);

        Shown += (_, _) =>
        {
            box.Type("1a2b3");
            Console.WriteLine($"text={box.Text}, events={seen}");
            Console.WriteLine($"is TextBox: {box is TextBox}");
            box.Text = "abc";
            Console.WriteLine($"set from code: {box.Text}");
        };
    }
}
```

</details>

## 3. 🔴 Pasting

**Task:** make `DigitsBox` reject letters on paste and on assignment too.

<details><summary>Hint</summary>

`OnTextChanged`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class DigitsBox : TextBox
{
    // Every change of the text passes here: typing, pasting and code.
    protected override void OnTextChanged(EventArgs e)
    {
        var digits = string.Concat(Text.Where(char.IsDigit));
        if (digits != Text)
        {
            Text = digits; // raises OnTextChanged again, with a clean value
            SelectionStart = digits.Length;
            return;
        }
        base.OnTextChanged(e);
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new DigitsBox { Location = new Point(12, 12) };
        box.TextChanged += (_, _) => Console.WriteLine($"  TextChanged: '{box.Text}'");
        Controls.Add(box);

        Shown += (_, _) =>
        {
            box.Text = "a1b2";
            box.SelectedText = "x3"; // what a paste does
            Console.WriteLine($"text={box.Text}");
        };
    }
}
```

```text
  TextChanged: '12'
  TextChanged: '123'
text=123
```

</details>
