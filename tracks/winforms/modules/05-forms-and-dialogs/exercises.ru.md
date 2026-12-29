---
title: "Упражнения: Окна и диалоги"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: Окна и диалоги

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Диалог заказа

**Задача:** диалог с полем имени, кнопками OK и Cancel; главная форма печатает результат.

**Ожидаемый результат:**

```text
before ShowDialog
after ShowDialog: OK, customer=Anna, disposed=False
before ShowDialog
after ShowDialog: Cancel, customer=Boris, disposed=False
```

<details><summary>Подсказка</summary>

`DialogResult`, `AcceptButton`, `using`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Одно окно поиска

**Задача:** повторный вызов возвращает то же окно, результат приходит событием.

**Ожидаемый результат:**

```text
same window: True, owned: 1
main got: Anna
new after close: True
  search closing: FormOwnerClosing
main closed, search disposed: False
```

<details><summary>Подсказка</summary>

`IsDisposed`, `Show(this)`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Подтверждение удаления

**Задача:** спросить подтверждение диалогом с кнопкой «Delete», по умолчанию — отмена.

**Ожидаемый результат:**

```text
chosen: Delete, same object: True
filter index: 1, multiselect: False, check exists: True
overwrite prompt: True, add extension: True
```

<details><summary>Подсказка</summary>

`TaskDialogPage`, `DefaultButton`.

</details>

<details><summary>Решение</summary>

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

</details>
