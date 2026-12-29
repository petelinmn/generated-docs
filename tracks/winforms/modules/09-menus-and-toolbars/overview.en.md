---
title: "Menus and toolbars"
lang: en
track: winforms
kind: module
doc: overview
slug: 09-menus-and-toolbars
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Menus and toolbars

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The menu, toolbar, status bar and context menu in WinForms are the `ToolStrip` family: strips holding items. An item has a click handler, a shortcut and, since .NET 8, can be bound to an `ICommand`.

## Key ideas

- `MenuStrip`, `ToolStrip`, `StatusStrip`, `ContextMenuStrip` are relatives.
- One action, one method, many entry points.
- `ShortcutKeys` works while the item is enabled.
- `Command` ties an item's availability to program state.
- `ProcessCmdKey` intercepts keys for the whole form.

## Minimal example

```csharp
var file = new ToolStripMenuItem("&File");
file.DropDownItems.Add("E&xit", null, (_, _) => Close());
var menu = new MenuStrip { Items = { file } };
```

## When to use and when not

- ✅ Applications with dozens of actions.
- ❌ A two-button dialog.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `MenuStrip`, `ToolStrip`, `StatusStrip`, context menu, shortcuts |
| [2. Advanced](advanced.en.md) | `ICommand` commands, `ProcessCmdKey`, dynamic items |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 09-menus-and-toolbars level 5` |
| 6. Tests | not generated yet — `/learn winforms 09-menus-and-toolbars level 6` |

## Related materials

- Prerequisites: [02 · Controls and events](../02-controls-and-events/overview.en.md)
- Next: [10 · Threading and async](../10-threading-and-async/overview.en.md)
