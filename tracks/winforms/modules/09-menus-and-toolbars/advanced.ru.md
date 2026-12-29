---
title: "Меню и панели инструментов: продвинутая теория"
lang: ru
track: winforms
kind: module
doc: advanced
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Меню и панели инструментов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Команды

**Команда** (`ICommand`) объединяет действие и ответ «можно ли его сейчас выполнить». У кнопок и пунктов `ToolStrip` есть свойство `Command`: доступность всех привязанных входов меняется по событию `CanExecuteChanged`. `ProcessCmdKey` в том же примере перехватывает F5 для всей формы.

`MainForm.cs`:

```csharp
using System.Windows.Input;

namespace OrderDesk;

public sealed class Command(Action execute, Func<bool> canExecute) : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => canExecute();
    public void Execute(object? parameter) => execute();
    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var selected = 0;
        var delete = new Command(() => Console.WriteLine($"delete order {selected}"), () => selected > 0);

        var item = new ToolStripMenuItem("Delete") { Command = delete };
        var button = new Button { Text = "Delete", Location = new Point(12, 40), Command = delete };
        var menu = new MenuStrip { Items = { item } };
        Controls.AddRange(button, menu);

        Shown += (_, _) =>
        {
            Console.WriteLine($"item={item.Enabled}, button={button.Enabled}");
            selected = 42;
            Console.WriteLine($"selected, not refreshed: button={button.Enabled}");
            delete.Refresh();
            Console.WriteLine($"item={item.Enabled}, button={button.Enabled}");
            button.PerformClick();
            item.PerformClick();
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5)
        {
            Console.WriteLine("F5: refresh");
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SendKeys.SendWait("{F5}");
    }
}
```

```text
item=False, button=False
selected, not refreshed: button=False
item=True, button=True
delete order 42
delete order 42
F5: refresh
```

- При привязке пункт и кнопка отключились: `CanExecute` вернул `false`.
- Изменение `selected` само ничего не меняет — нужно поднять `CanExecuteChanged`.
- `ProcessCmdKey` возвращает `true`, когда клавиша обработана.

## Динамические пункты и контекстное меню

Список недавних файлов заполняют в `DropDownOpening`, удаляя старые пункты с `Dispose`. Для контекстного меню удобен `Opening`: там отключают неприменимые пункты или отменяют показ (`e.Cancel`). `SourceControl` говорит, над каким элементом меню открыто.

## Лучшие практики

- Один метод или команда на действие.
- Стандартные сочетания: Ctrl+N, Ctrl+S, F5.
- Многоточие в названии, если действие спросит ещё что-то: «Импорт…».
- Действия с `ToolStrip` начинать с `Validate()`, если есть проверяемые поля ([модуль 08](../08-validation/basics.ru.md)).

## Частые ошибки

- ❌ `KeyDown` формы для сочетаний без `KeyPreview`.
- ❌ Забытый `CanExecuteChanged`.
- ❌ `DropDownItems.Clear()` без освобождения пунктов.

## Сравнение с другими треками

В WPF команды — основной механизм, с `RoutedCommand` и жестами. В WinForms `Command` — тонкая добавка к событиям: только действие и доступность.

## Связанные материалы

- [14 · Архитектура приложения](../14-application-architecture/basics.ru.md)

## Источники

- [ButtonBase.Command](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.buttonbase.command)
- [Form.ProcessCmdKey](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.processcmdkey)
