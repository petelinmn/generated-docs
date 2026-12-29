---
title: "Окна и диалоги: продвинутая теория"
lang: ru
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

# Окна и диалоги: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Одно немодальное окно

Окно поиска не должно открываться заново при каждом нажатии. Ссылку на него хранят в поле и проверяют `IsDisposed`: закрытая немодальная форма освобождена и повторно не показывается. Результаты окно сообщает событием.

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

- Второй вызов вернул то же окно; после `Close` создано новое.
- `Show(this)` сделал главную форму владельцем: дочернее окно всегда поверх, сворачивается вместе с ней и получает `FormClosing` с причиной `FormOwnerClosing`.
- В `FormClosed` главной формы дочерняя ещё не освобождена — на это нельзя полагаться.

## TaskDialog и файловые диалоги

`MessageBox` умеет только стандартные наборы кнопок. `TaskDialog` позволяет назвать кнопки действиями («Delete»), добавить заголовок, значок, флажок и расширяемый текст.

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

`ShowDialog` у файловых диалогов возвращает `OK` или `Cancel`, путь — в `FileName`. В примере диалоги только настроены: показать их можно строкой `open.ShowDialog(this)`.

## Асинхронный показ форм

В .NET 10 есть `ShowAsync` и `ShowDialogAsync`: их `await` не держит стек вызовов во вложенном цикле.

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

- `Show` вернулся сразу, `Modal` равен `False`.
- `Close` у немодальной формы освободил её, у модальной — только скрыл: `disposed=False`. Поэтому нужен `using`.
- `Enabled` главной формы во время диалога остаётся `True`: ввод блокирует Windows, свойство не меняется.
- `Close` в диалоге без `DialogResult` дал `Cancel`.

## Лучшие практики

- Проверять ввод до закрытия: в `FormClosing` при `DialogResult.OK` ставить `e.Cancel = true`.
- Кнопки называть действием, а не «Yes/No».
- Диалог получает данные и отдаёт данные, а не меняет чужие элементы.

## Частые ошибки

- ❌ Повторный `Show` закрытой формы — `ObjectDisposedException`.
- ❌ Новое окно поиска на каждое нажатие.
- ❌ Обращение к `Application.OpenForms[0]` ради данных.

## Сравнение с другими треками

В WPF `ShowDialog` возвращает `bool?`, а окна не реализуют `IDisposable`; в WinForms результат — `DialogResult`, и модальную форму освобождают.

## Связанные материалы

- [10 · Потоки и асинхронность](../10-threading-and-async/basics.ru.md)

## Источники

- [TaskDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.taskdialog)
- [OpenFileDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog)
- [What's new in .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
