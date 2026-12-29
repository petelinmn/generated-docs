---
title: "Меню и панели инструментов: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Меню и панели инструментов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Элементы и события](../02-controls-and-events/basics.ru.md), [03 · Компоновка](../03-layout/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

У **OrderDesk** накопились действия: новый заказ, удалить, выйти. Кнопками всю форму не застроишь, а оператор хочет Ctrl+N. После модуля можно сделать меню, панель инструментов, строку состояния и контекстное меню, и все они будут вызывать один и тот же код.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Общая картина

Все четыре «полосы» наследуют `ToolStrip` и держат коллекцию `Items`. Пункт меню может иметь вложенные пункты (`DropDownItems`). Пункты — не элементы управления: у них нет своего окна и фокуса.

```mermaid
flowchart TD
    A["action: NewOrder()"]
    M["MenuStrip item, Ctrl+N"] --> A
    T["ToolStrip button"] --> A
    C["ContextMenuStrip item"] --> A
    A --> S["StatusStrip label"]
```

Как выключатели в разных концах комнаты, управляющие одной лампой.

## Меню, панель и строка состояния

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(360, 180);

        var status = new ToolStripStatusLabel("Ready");
        var statusBar = new StatusStrip { Items = { status } };

        void NewOrder(object? sender, EventArgs e)
        {
            status.Text = "New order";
            Console.WriteLine($"new order, from {sender!.GetType().Name}");
        }

        var newItem = new ToolStripMenuItem("&New order", null, NewOrder) { ShortcutKeys = Keys.Control | Keys.N };
        var exit = new ToolStripMenuItem("E&xit", null, (_, _) => Close());
        var file = new ToolStripMenuItem("&File");
        file.DropDownItems.AddRange(newItem, new ToolStripSeparator(), exit);
        var menu = new MenuStrip { Items = { file } };

        var newButton = new ToolStripButton("New", null, NewOrder);
        var toolbar = new ToolStrip { Items = { newButton } };

        var list = new ListBox { Dock = DockStyle.Fill, ContextMenuStrip = new ContextMenuStrip() };
        list.ContextMenuStrip.Items.Add("New order", null, NewOrder);

        Controls.AddRange(list, toolbar, menu, statusBar);
        MainMenuStrip = menu;

        Shown += (_, _) =>
        {
            newItem.PerformClick();
            newButton.PerformClick();
            Console.WriteLine($"menu shortcut: {newItem.ShortcutKeys}");
            newItem.Enabled = false;
            newItem.PerformClick();
            Console.WriteLine($"disabled item clicked, status={status.Text}");
        };
    }
}
```

```text
new order, from ToolStripMenuItem
new order, from ToolStripButton
menu shortcut: N, Control
disabled item clicked, status=New order
```

- Пункт меню и кнопка панели вызывают один метод `NewOrder`; `sender` показывает, кто именно.
- `ShortcutKeys` назначает Ctrl+N и подписывает его справа от пункта.
- `&` задаёт мнемонику: Alt, F, N.
- Щелчок по отключённому пункту ничего не делает.
- Порядок добавления: сначала элемент с `Fill`, потом полосы. Последняя добавленная из верхних (`MenuStrip`) окажется выше всех.
- `MainMenuStrip` сообщает форме, какое меню главное: оно получает фокус по Alt.

## Когда использовать

| Элемент | Подходит | Не подходит |
|---|---|---|
| `MenuStrip` | все действия приложения | единственное действие |
| `ToolStrip` | частые действия значками | редкие и опасные |
| `ContextMenuStrip` | действия над выбранным объектом | единственный путь к действию |
| `StatusStrip` | состояние и прогресс | сообщения, требующие ответа |

## Попробуйте сами

<details><summary>Добавить <code>StatusStrip</code> на форму раньше списка. Что случится со списком?</summary>

Список с <code>Dock = Fill</code> займёт и область под строкой состояния: часть строк окажется скрытой.

</details>

<details><summary>Отключить <code>newItem.Enabled</code> и нажать Ctrl+N. Сработает ли?</summary>

Нет: сочетание отключённого пункта не выполняется.

</details>

## Ошибки новичка

- ❌ Копировать логику в обработчик каждой кнопки → ✅ один метод.
- ❌ Отключать пункт меню, забыв кнопку панели → ✅ общая команда.
- ❌ Значки без подписей и подсказок → ✅ `ToolTipText`.

## Итоги

- Меню и панели — наследники `ToolStrip`.
- Одно действие выносят в метод.
- `ShortcutKeys` и мнемоники дают работу с клавиатуры.
- Отключённый пункт не выполняется ни щелчком, ни клавишами.

**Дальше:** действие «загрузить заказы» может идти секунды, и окно замрёт. Как этого избежать — [10 · Потоки и асинхронность](../10-threading-and-async/basics.ru.md).

## Связанные материалы

- [WPF: команды](../../../wpf/modules/06-mvvm-and-commands/basics.ru.md)

## Источники

- [MenuStrip control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/menustrip-control-windows-forms)
- [ToolStripMenuItem.ShortcutKeys](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstripmenuitem.shortcutkeys)
