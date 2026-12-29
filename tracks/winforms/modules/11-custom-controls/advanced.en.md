---
title: "Custom controls: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Inheriting an existing control

To change behavior override the `OnXxx` method that raises the event. Calling `base.OnXxx` is mandatory: without it subscribers get no event.

`MainForm.cs`:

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

```text
text=123, events=5
is TextBox: True
set from code: abc
```

- Letters were filtered out, yet the `KeyPress` event saw all five presses.
- Assigning `Text` from code bypasses the filter: it restricts input, not the value. Pasting bypasses it too.

## Properties and the designer

The designer saves public properties into `InitializeComponent`. Since .NET 9 an analyzer requires you to say what to do, otherwise error `WFO1000`.

| What to specify | When |
|---|---|
| `[DefaultValue(x)]` | a simple value with a default |
| `ShouldSerializeName()` and `ResetName()` | the default is not a constant |
| `[DesignerSerializationVisibility(Hidden)]` | the value is set only by code |
| `[Browsable(false)]` | hide from the Properties window |

## Best practices

- The constructor also runs in the designer: no database, network or files.
- Name events by meaning and raise them from `protected virtual OnXxx`.
- A custom control disposes only what it created and did not add to `Controls`.
- Put shared controls in a class library with `UseWindowsForms`.

## Common mistakes

- ❌ A forgotten `base.OnXxx`.
- ❌ Subscribing to your own event instead of overriding.
- ❌ Calling services in the constructor, which breaks the designer.

## Comparison with other tracks

In WPF a control's look is changed with a template, without touching the class. In WinForms a different look usually needs a subclass that paints itself.

## Related materials

- [12 · GDI+ drawing](../12-drawing/basics.en.md)

## Sources

- [DesignerSerializationVisibilityAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.designerserializationvisibilityattribute)
- [WFO1000](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo1000)
