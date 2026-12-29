---
title: "Forms and dialogs: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Forms and dialogs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A single modeless window

A search window should not open anew on every press. Keep a reference in a field and check `IsDisposed`: a closed modeless form is disposed and cannot be shown again. The window reports results through an event.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public sealed class SearchForm : Form
{
    public event EventHandler<string>? Found;

    public void Search(string text) => Found?.Invoke(this, text);
}

public class MainForm : Form
{
    private SearchForm? _search;

    public MainForm()
    {
        Text = "Order desk";

        Shown += (_, _) =>
        {
            var first = ShowSearch();
            var second = ShowSearch();
            Console.WriteLine($"same window: {first == second}, owned: {OwnedForms.Length}");
            first.Search("Anna");

            first.Close();
            var third = ShowSearch();
            Console.WriteLine($"new after close: {third != first}");

            third.FormClosing += (_, e) => Console.WriteLine($"  search closing: {e.CloseReason}");
            Close();
        };

        FormClosed += (_, _) => Console.WriteLine($"main closed, search disposed: {_search?.IsDisposed ?? true}");
    }

    private SearchForm ShowSearch()
    {
        if (_search is null || _search.IsDisposed)
        {
            _search = new SearchForm { Text = "Search" };
            _search.Found += (_, text) => Console.WriteLine($"main got: {text}");
            _search.Show(this);
        }
        _search.Activate();
        return _search;
    }
}
```

```text
same window: True, owned: 1
main got: Anna
new after close: True
  search closing: FormOwnerClosing
main closed, search disposed: False
```

- The second call returned the same window; after `Close` a new one was created.
- `Show(this)` made the main form the owner: the child stays on top, minimizes with it and gets `FormClosing` with the reason `FormOwnerClosing`.
- In the main form's `FormClosed` the child is not disposed yet — do not rely on it.

## TaskDialog and file dialogs

`MessageBox` offers only standard button sets. `TaskDialog` lets you name buttons after actions ("Delete") and add a heading, an icon, a check box and expandable text.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += (_, _) =>
        {
            var delete = new TaskDialogButton("Delete");
            var keep = TaskDialogButton.Cancel;
            var page = new TaskDialogPage
            {
                Caption = "Order desk",
                Heading = "Delete order 42?",
                Text = "The order cannot be restored.",
                Icon = TaskDialogIcon.Warning,
                Buttons = { delete, keep },
                DefaultButton = keep
            };
            // Stands in for the user.
            page.Created += (_, _) => BeginInvoke(delete.PerformClick);

            var chosen = TaskDialog.ShowDialog(this, page);
            Console.WriteLine($"chosen: {chosen.Text}, same object: {chosen == delete}");

            using var open = new OpenFileDialog
            {
                Title = "Import orders",
                Filter = "Orders (*.json)|*.json|All files (*.*)|*.*"
            };
            Console.WriteLine($"filter index: {open.FilterIndex}, multiselect: {open.Multiselect}, check exists: {open.CheckFileExists}");
            using var save = new SaveFileDialog { DefaultExt = "json" };
            Console.WriteLine($"overwrite prompt: {save.OverwritePrompt}, add extension: {save.AddExtension}");
        };
    }
}
```

```text
chosen: Delete, same object: True
filter index: 1, multiselect: False, check exists: True
overwrite prompt: True, add extension: True
```

File dialogs' `ShowDialog` returns `OK` or `Cancel`, the path is in `FileName`. The example only configures them: `open.ShowDialog(this)` shows one.

## Showing forms asynchronously

.NET 10 has `ShowAsync` and `ShowDialogAsync`: awaiting them does not keep the call stack inside a nested loop.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";

        Shown += async (_, _) =>
        {
            var card = new Form { Text = "Card" };
            card.FormClosed += (_, _) => Console.WriteLine("card: FormClosed");
            card.Show(this);
            Console.WriteLine($"Show returned: modal={card.Modal}, owner={card.Owner?.Text}, owned={OwnedForms.Length}");
            card.Close();
            Console.WriteLine($"after Close: disposed={card.IsDisposed}");

            using var dialog = new Form { Text = "Dialog" };
            dialog.Shown += (_, _) => dialog.BeginInvoke(() =>
            {
                Console.WriteLine($"  inside: modal={dialog.Modal}, main enabled={Enabled}");
                dialog.Close();
                Console.WriteLine("  Close() requested");
            });
            var result = await dialog.ShowDialogAsync(this);
            Console.WriteLine($"ShowDialogAsync: {result}, disposed={dialog.IsDisposed}");

            try
            {
                card.Show();
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine("Show on a closed form: ObjectDisposedException");
            }
        };
    }
}
```

```text
Show returned: modal=False, owner=Order desk, owned=1
card: FormClosed
after Close: disposed=True
  inside: modal=True, main enabled=True
  Close() requested
ShowDialogAsync: Cancel, disposed=False
Show on a closed form: ObjectDisposedException
```

- `Show` returned at once, `Modal` is `False`.
- `Close` disposed the modeless form but only hid the modal one: `disposed=False`. Hence `using`.
- The main form's `Enabled` stays `True` during the dialog: Windows blocks input, the property does not change.
- `Close` in a dialog without a `DialogResult` gave `Cancel`.

## Best practices

- Validate before closing: in `FormClosing` with `DialogResult.OK` set `e.Cancel = true`.
- Name buttons after the action, not "Yes/No".
- A dialog takes data and returns data, and does not change other forms' controls.

## Common mistakes

- ❌ `Show` again on a closed form — `ObjectDisposedException`.
- ❌ A new search window on every press.
- ❌ Reaching into `Application.OpenForms[0]` for data.

## Comparison with other tracks

In WPF `ShowDialog` returns `bool?` and windows are not `IDisposable`; in WinForms the result is a `DialogResult` and a modal form is disposed.

## Related materials

- [10 · Threading and async](../10-threading-and-async/basics.en.md)

## Sources

- [TaskDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.taskdialog)
- [OpenFileDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog)
- [What's new in .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
