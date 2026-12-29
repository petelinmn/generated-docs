---
title: "Forms and dialogs: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Forms and dialogs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [04 · Lists and input](../04-lists-and-input/basics.en.md) · **Time:** ~1 h

## What this module is about

**OrderDesk** has an order list and input fields. Now a new order must be entered in a separate window: open it, fill it, press OK or change your mind. After this module you can open a window the right way, get data out of it and leave no undisposed forms behind.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## Modal and modeless windows

A **modal** window blocks the others until it is closed — like a cashier asking "do you need a bag?". A **modeless** one lives next to the main window: a search window, a tool palette.

```mermaid
sequenceDiagram
    participant M as MainForm
    participant D as OrderDialog
    M->>D: ShowDialog(this)
    Note over M: the method waits
    D-->>M: DialogResult.OK or Cancel
    M->>D: read Customer
    M->>D: Dispose (using)
```

`ShowDialog` returns only after the dialog closes, yet the application does not freeze: a nested [message loop](../01-first-app/basics.en.md) runs inside.

## An order input dialog

`MainForm.cs`:

```csharp
namespace OrderDesk;

public sealed class OrderDialog : Form
{
    private readonly TextBox _customer = new() { Location = new Point(12, 12), Width = 200 };

    public OrderDialog()
    {
        Text = "New order";
        ClientSize = new Size(224, 80);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var ok = new Button { Text = "OK", Location = new Point(56, 45), DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", Location = new Point(137, 45), DialogResult = DialogResult.Cancel };
        Controls.AddRange(_customer, ok, cancel);
        AcceptButton = ok;
        CancelButton = cancel;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string Customer
    {
        get => _customer.Text;
        set => _customer.Text = value;
    }

    // Stands in for the user: fills the box and presses a button once the dialog is open.
    public void Simulate(string customer, bool accept) => Shown += (_, _) => BeginInvoke(() =>
    {
        Customer = customer;
        ((Button)(accept ? AcceptButton! : CancelButton!)).PerformClick();
    });
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += (_, _) =>
        {
            Ask("Anna", accept: true);
            Ask("Boris", accept: false);
        };
    }

    private void Ask(string typed, bool accept)
    {
        using var dialog = new OrderDialog();
        dialog.Simulate(typed, accept);
        Console.WriteLine("before ShowDialog");
        var result = dialog.ShowDialog(this);
        Console.WriteLine($"after ShowDialog: {result}, customer={dialog.Customer}, disposed={dialog.IsDisposed}");
    }
}
```

The `Simulate` method stands in for the user: it fills the box and presses a button once the dialog is open. A real application does not have it.

```text
before ShowDialog
after ShowDialog: OK, customer=Anna, disposed=False
before ShowDialog
after ShowDialog: Cancel, customer=Boris, disposed=False
```

- Between the two lines the program stood inside `ShowDialog`.
- The button has a `DialogResult`: a click writes it into the form and closes the dialog, no handler needed.
- Data is read after closing: the form object is still alive, `disposed=False`. `using` disposes it.
- `AcceptButton` and `CancelButton` are the buttons that Enter and Esc "press".
- The `DesignerSerializationVisibility` attribute tells the designer not to write the property into `Designer.cs`. Since .NET 9 a public property on a form or control without such a setting is the compile error `WFO1000`.

## Passing data between windows

Pass data into a dialog through properties or constructor parameters, and take it back through properties after `OK`. A dialog should not look up the main form and change its controls: it could not be reused and would be hard to test.

## When to use

| Way | Fits | Does not fit |
|---|---|---|
| `ShowDialog` | confirmation, input before an action | a reference window kept open |
| `Show` | search, inspector, a second document | a question that must be answered first |
| a panel or tab in the same form | frequent editing without switching windows | a rare standalone action |

## Try it yourself

<details><summary>Remove <code>DialogResult</code> from the OK button. What happens on click?</summary>

The dialog does not close: a handler assigning the form's `DialogResult` is needed.

</details>

<details><summary>Close the dialog with the X button. What does <code>ShowDialog</code> return?</summary>

`DialogResult.Cancel`.

</details>

<details><summary>Remove <code>using</code>. What changes for the user?</summary>

Nothing visible, but every opening leaves a form with its resources until garbage collection.

</details>

## Beginner mistakes

- ❌ `new OrderDialog().ShowDialog()` without `using` → ✅ `using var dialog = …`.
- ❌ Reading data without checking `DialogResult.OK` → ✅ the result first.
- ❌ `ShowDialog()` without an owner → ✅ `ShowDialog(this)`: the dialog cannot get lost behind the window.

## Summary

- `ShowDialog` waits for an answer, `Show` does not.
- The result is a `DialogResult`, the data are form properties.
- A modal form is disposed with `using`.
- Public form properties get `DesignerSerializationVisibility`.

**Next:** copying values between fields and an order object by hand is tedious. [06 · Data binding](../06-data-binding/basics.en.md) does it for you.

## Related materials

- [WPF: windows and dialogs](../../../wpf/modules/14-windows-navigation-dialogs/basics.en.md)

## Sources

- [CommonDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.commondialog)
- [Form.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showdialog)
- [WFO1000](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo1000)
