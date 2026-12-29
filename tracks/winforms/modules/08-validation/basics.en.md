---
title: "Validation: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md), [05 · Forms and dialogs](../05-forms-and-dialogs/basics.en.md) · **Time:** ~45 min

## What this module is about

An order without a customer name or with an e-mail without `@` must not be saved. The **OrderDesk** operator must see what is wrong without an error box at every step. After this module you can check fields one by one and the whole form, and not trap the user in a bad field.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## How validation works

When focus leaves a field for a control with `CausesValidation = true`, the field gets `Validating`. If the handler sets `e.Cancel = true` the value is considered wrong; otherwise `Validated` follows.

```mermaid
flowchart LR
    L["leaving the field"] --> V{"Validating: e.Cancel?"}
    V -->|true| S["invalid: ErrorProvider icon"]
    V -->|false| O["Validated"]
```

`ErrorProvider` puts a blinking icon with a tooltip next to a control. Like a pencil mark in a form's margin: you can go on filling it, but not hand it in.

## A form with two fields

`MainForm.cs`:

```csharp
using System.ComponentModel;

namespace OrderDesk;

public class MainForm : Form
{
    private readonly ErrorProvider _errors = new();

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 130);
        AutoValidate = AutoValidate.EnableAllowFocusChange;

        var customer = new TextBox { Name = "customer", Location = new Point(12, 12), Width = 200 };
        var email = new TextBox { Name = "email", Location = new Point(12, 46), Width = 200 };
        var save = new Button { Text = "Save", Location = new Point(12, 84) };
        Controls.AddRange(customer, email, save);

        customer.Validating += (s, e) => Check((Control)s!, e, customer.Text.Trim().Length > 0, "Enter a name");
        email.Validating += (s, e) => Check((Control)s!, e, email.Text.Contains('@'), "Enter an e-mail");
        save.Click += (_, _) => Console.WriteLine(ValidateChildren() ? "saved" : "not saved");

        Shown += (_, _) =>
        {
            customer.Focus();
            save.PerformClick();
            customer.Text = "Anna";
            email.Text = "anna@example.com";
            save.PerformClick();
        };
    }

    private void Check(Control control, CancelEventArgs e, bool ok, string message)
    {
        _errors.SetError(control, ok ? "" : message);
        e.Cancel = !ok;
        Console.WriteLine($"  {control.Name}: {(ok ? "ok" : message)}");
    }
}
```

```text
  customer: Enter a name
  customer: Enter a name
  email: Enter an e-mail
not saved
  customer: ok
  customer: ok
  email: ok
saved
  customer: ok
```

- `AutoValidate.EnableAllowFocusChange` lets the user leave a bad field. By default (`EnablePreventFocusChange`) focus stays.
- `ValidateChildren()` checks all child controls and returns `false` if any cancelled. `Save` relies on it.
- The `customer` line appears twice before `email`: the click first validates the focused field, then `ValidateChildren` validates all fields.
- `SetError(control, "")` removes the icon.

## When to use

| Technique | Fits | Does not fit |
|---|---|---|
| a restricting control (`NumericUpDown`, `DateTimePicker`) | ranges and formats | cross-field rules |
| `Validating` + `ErrorProvider` | checks on a form | rules shared by many forms |
| validation in the model | shared rules, tests | highlighting a specific character while typing |
| `MessageBox` | a failure of the whole operation | remarks on single fields |

## Try it yourself

<details><summary>Remove the <code>AutoValidate</code> line. What changes while typing?</summary>

You cannot move from an empty name box to the e-mail box.

</details>

<details><summary>Replace <code>ValidateChildren()</code> with <code>true</code>. What does the first press print?</summary>

"saved" although the fields are empty: in <code>EnableAllowFocusChange</code> mode a bad field does not cancel the click.

</details>

## Beginner mistakes

- ❌ A `MessageBox` in `Validating` → ✅ `ErrorProvider`.
- ❌ Relying on the user having visited every field → ✅ `ValidateChildren` before saving.
- ❌ Validating in `TextChanged` and undoing input → ✅ in `Validating`.

## Summary

- `Validating` checks a field on leaving it.
- `ErrorProvider` shows a message at the field.
- `ValidateChildren` checks the whole form.
- `AutoValidate` decides whether a bad field can be left.

**Next:** "save" and "new order" are needed not only as buttons but in menus and on keys — [09 · Menus and toolbars](../09-menus-and-toolbars/basics.en.md).

## Related materials

- [06 · Data binding](../06-data-binding/basics.en.md)

## Sources

- [Control.Validating](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.validating)
- [ErrorProvider](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.errorprovider)
- [ContainerControl.AutoValidate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.containercontrol.autovalidate)
