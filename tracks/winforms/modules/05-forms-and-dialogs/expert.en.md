---
title: "Forms and dialogs: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Forms and dialogs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

`ShowDialog` disables the thread's windows through Windows and runs a nested message loop that spins until the form gets a `DialogResult`. So timers and painting keep working during a dialog. Closing a modal form hides it and does not destroy the object.

## Reference

| Member | Meaning |
|---|---|
| `Show(owner)` | modeless, with an owner |
| `ShowDialog(owner)` | modal, returns `DialogResult` |
| `ShowAsync`, `ShowDialogAsync` | the same for `await` (no longer experimental in .NET 10) |
| `FormBorderStyle` | `Sizable` (default), `FixedDialog`, `FixedSingle`, `None`, `FixedToolWindow`, `SizableToolWindow` |
| `StartPosition` | `WindowsDefaultLocation` (default), `CenterScreen`, `CenterParent`, `Manual` |
| `OwnedForms`, `Owner` | owner and owned windows |
| `TopMost` | above all windows |

| `DialogResult` | `None`, `OK`, `Cancel`, `Abort`, `Retry`, `Ignore`, `Yes`, `No`, `TryAgain`, `Continue` |
|---|---|
| Dialogs | `OpenFileDialog`, `SaveFileDialog`, `FolderBrowserDialog`, `ColorDialog`, `FontDialog`, `PrintDialog`, `TaskDialog`, `MessageBox` |

## Pitfalls

1. A modal form is not disposed after closing.
2. The owner's `Enabled` does not become `False`.
3. A closed modeless form cannot be shown again.
4. A `DialogResult` on the `CancelButton` closes the dialog with no handler.
5. A dialog from a background thread opens without an owner and may end up behind the window.
6. File dialogs require an STA thread.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `ShowDialog` | linear code | a nested message loop |
| `ShowDialogAsync` | a flat stack, fits `async` | the method and its callers become `async` |
| `MessageBox` | one line | standard buttons |
| `TaskDialog` | custom buttons and content | more code |

## Code review checklist

- Modal forms are in `using`.
- The dialog is given an owner.
- `DialogResult` is checked.
- The dialog does not reach into other forms' controls.
- Modeless windows do not multiply.
- Subscriptions to long-lived objects are removed on close.

## Interview questions

**1. How do `Show` and `ShowDialog` differ?**

<details><summary>Answer</summary>

The latter blocks other windows and returns after closing.

</details>

**2. Must you call `Dispose` after `ShowDialog`?**

<details><summary>Answer</summary>

Yes.

</details>

**3. How do you close a dialog with a button and no handler?**

<details><summary>Answer</summary>

Set the button's `DialogResult`.

</details>

**4. How do you stop a dialog with bad data from closing?**

<details><summary>Answer</summary>

`e.Cancel = true` in `FormClosing`.

</details>

**5. What does an owner give?**

<details><summary>Answer</summary>

The child stays above it, minimizes and closes with it.

</details>

**6. Trick: why is the app responsive while `ShowDialog` is open?**

<details><summary>Answer</summary>

A nested message loop runs.

</details>

**7. How do you get data from a modeless window?**

<details><summary>Answer</summary>

With an event or a shared model object.

</details>

**8. Trick: what does a dialog closed with X return?**

<details><summary>Answer</summary>

`Cancel`.

</details>

**9. Why `TaskDialog` when there is `MessageBox`?**

<details><summary>Answer</summary>

Custom button captions, icons, a check box, expandable text.

</details>

**10. What is `WFO1000`?**

<details><summary>Answer</summary>

An analyzer error: a form or control property has no designer serialization setting.

</details>

## Cheat sheet

```text
using var d = new MyDialog { Value = x };
if (d.ShowDialog(this) == DialogResult.OK) x = d.Value;
modeless: if (w is null || w.IsDisposed) { w = new(); w.Show(this); } w.Activate();
```

## Related materials

- [01 · First app](../01-first-app/expert.en.md)

## Sources

- [Form.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showdialog)
- [Form.Owner](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.owner)
