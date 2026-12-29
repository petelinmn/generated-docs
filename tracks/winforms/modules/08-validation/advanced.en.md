---
title: "Validation: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Not trapping the user

In the default mode a bad field holds focus and does not even let the window close. Controls that must always work (cancel, help) get `CausesValidation = false`.

`MainForm.cs`:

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

```text
focus to Help:
  Validating, cancel=True
  moved=False, active=name
focus to Cancel:
  active=Cancel
  Validating, cancel=False
  Validated
```

- Focus did not move to `Help`: `Focus()` returned `False`.
- It moved to `Cancel` without validation.
- The last two lines are the validation of the now correct field before closing: with an empty field the form would not close. To make X always work, set `e.Cancel = false` in `FormClosing`.

## Rules in the model

If a rule is needed by several forms or by tests, keep it in the model. `ErrorProvider` can read errors from a bound object implementing `IDataErrorInfo` or `INotifyDataErrorInfo`: set `errors.DataSource = bindingSource`.

## Best practices

- A message says what to do: "Enter a name", not "Error".
- The "Save" button stays enabled and explains what is wrong.
- Cross-field checks are done at save time.
- Turn blinking off: `BlinkStyle = ErrorBlinkStyle.NeverBlink`.

## Common mistakes

- ❌ A cancel button that cannot be pressed from a bad field.
- ❌ Rules copied into several forms.
- ❌ `ValidateChildren` without regard to nested containers and hidden controls.

## Comparison with other tracks

In WPF errors come from the model and binding and the look from a template. In WinForms validation lives in form events and the look comes from `ErrorProvider`.

## Related materials

- [14 · Application architecture](../14-application-architecture/basics.en.md)

## Sources

- [Control.CausesValidation](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.causesvalidation)
- [ContainerControl.ValidateChildren](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.validatechildren)
