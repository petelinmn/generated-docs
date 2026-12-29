---
title: "Menus and toolbars: basics"
lang: en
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

# Menus and toolbars: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md), [03 · Layout](../03-layout/basics.en.md) · **Time:** ~45 min

## What this module is about

**OrderDesk** has gathered actions: new order, delete, exit. You cannot cover the form with buttons, and the operator wants Ctrl+N. After this module you can make a menu, a toolbar, a status bar and a context menu that all call the same code.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## The big picture

All four "strips" derive from `ToolStrip` and hold an `Items` collection. A menu item may have nested items (`DropDownItems`). Items are not controls: they have no window and no focus of their own.

```mermaid
flowchart TD
    A["action: NewOrder()"]
    M["MenuStrip item, Ctrl+N"] --> A
    T["ToolStrip button"] --> A
    C["ContextMenuStrip item"] --> A
    A --> S["StatusStrip label"]
```

Like switches at different ends of a room controlling one lamp.

## Menu, toolbar and status bar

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

- The menu item and the toolbar button call one `NewOrder` method; `sender` shows which.
- `ShortcutKeys` assigns Ctrl+N and writes it next to the item.
- `&` sets a mnemonic: Alt, F, N.
- Clicking a disabled item does nothing.
- Add order: the `Fill` control first, then the strips. The last added of the top ones (`MenuStrip`) ends up highest.
- `MainMenuStrip` tells the form which menu is the main one: Alt focuses it.

## When to use

| Control | Fits | Does not fit |
|---|---|---|
| `MenuStrip` | all actions of an app | a single action |
| `ToolStrip` | frequent actions as icons | rare and dangerous ones |
| `ContextMenuStrip` | actions on the selected object | the only way to an action |
| `StatusStrip` | state and progress | messages that need an answer |

## Try it yourself

<details><summary>Add the <code>StatusStrip</code> to the form before the list. What happens to the list?</summary>

The <code>Dock = Fill</code> list takes the area under the status bar too: part of the rows is hidden.

</details>

<details><summary>Disable <code>newItem.Enabled</code> and press Ctrl+N. Does it work?</summary>

No: the shortcut of a disabled item does not run.

</details>

## Beginner mistakes

- ❌ Copying logic into each button's handler → ✅ one method.
- ❌ Disabling the menu item and forgetting the toolbar button → ✅ a shared command.
- ❌ Icons with no captions or tooltips → ✅ `ToolTipText`.

## Summary

- Menus and toolbars derive from `ToolStrip`.
- One action goes into a method.
- `ShortcutKeys` and mnemonics give keyboard access.
- A disabled item runs neither by click nor by key.

**Next:** "load orders" may take seconds and freeze the window. How to avoid it — [10 · Threading and async](../10-threading-and-async/basics.en.md).

## Related materials

- [WPF: commands](../../../wpf/modules/06-mvvm-and-commands/basics.en.md)

## Sources

- [MenuStrip control](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/menustrip-control-windows-forms)
- [ToolStripMenuItem.ShortcutKeys](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstripmenuitem.shortcutkeys)
