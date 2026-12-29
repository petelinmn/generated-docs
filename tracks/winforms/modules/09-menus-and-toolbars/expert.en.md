---
title: "Menus and toolbars: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Menus and toolbars: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

`ToolStrip` is a control that paints its own items through a `ToolStripRenderer`. `ToolStripItem` derives from `Component`, not `Control`: it has no window handle and no focus. Shortcuts are handled during message preprocessing, before the focused control's keyboard events.

## Reference

| Item | For |
|---|---|
| `ToolStripMenuItem` | a menu command, submenu, check mark |
| `ToolStripButton` | a toolbar button |
| `ToolStripDropDownButton`, `ToolStripSplitButton` | a button with a menu |
| `ToolStripComboBox`, `ToolStripTextBox` | input on a strip |
| `ToolStripStatusLabel`, `ToolStripProgressBar` | status bar |
| `ToolStripSeparator` | a separator |
| `ToolStripControlHost` | any control on a strip |

| Property | Meaning |
|---|---|
| `DisplayStyle` | `Image`, `Text`, `ImageAndText` |
| `CheckOnClick`, `Checked` | a toggle |
| `Command`, `CommandParameter` | binding to `ICommand` |
| `Spring` | a status label takes the free space |
| `ShowShortcutKeys` | show the shortcut next to the item |

## Pitfalls

1. Items take no focus, so input validation does not run.
2. Removed items are not disposed by themselves.
3. The `Controls.Add` order decides whether `Fill` covers a strip.
4. `Command` reflects `CanExecute` only after `CanExecuteChanged`.
5. Do not assign a shortcut a text box uses (Ctrl+A, Ctrl+C) to a menu item: the menu takes it.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `Click` handlers | simple | availability is synchronized by hand |
| `ICommand` | one source of truth, testable | an extra type and refresh calls |

## Code review checklist

- One action, one implementation.
- The availability of all entry points is in step.
- No conflicting shortcuts.
- Dynamic items are disposed.
- Input is validated before the action.

## Interview questions

**1. Is `ToolStripButton` a `Control`?**

<details><summary>Answer</summary>

No, it is a `Component` on a strip.

</details>

**2. How do you assign Ctrl+S?**

<details><summary>Answer</summary>

`ShortcutKeys = Keys.Control | Keys.S`.

</details>

**3. What is `ProcessCmdKey` for?**

<details><summary>Answer</summary>

To intercept form keys before controls do.

</details>

**4. What does `MainMenuStrip` do?**

<details><summary>Answer</summary>

Names the form's main menu for Alt.

</details>

**5. How do you disable a button and an item together?**

<details><summary>Answer</summary>

A shared `ICommand`.

</details>

**6. Trick: you changed state and the command button did not enable. Why?**

<details><summary>Answer</summary>

`CanExecuteChanged` was not raised.

</details>

**7. Where do you prepare a context menu?**

<details><summary>Answer</summary>

In the `Opening` event.

</details>

**8. Trick: saving from the toolbar stored the old field value. Why?**

<details><summary>Answer</summary>

Focus did not leave, so an `OnValidation` binding had not written the value.

</details>

**9. How do you restyle menus?**

<details><summary>Answer</summary>

`ToolStripRenderer`.

</details>

**10. What does `CheckOnClick` do?**

<details><summary>Answer</summary>

Toggles `Checked` on click.

</details>

## Cheat sheet

```text
new ToolStripMenuItem("&New", image, onClick) { ShortcutKeys = Keys.Control | Keys.N }
Controls: Fill first, then ToolStrip, MenuStrip, StatusStrip
item.Command = command; command raises CanExecuteChanged
```

## Related materials

- [02 · Controls and events](../02-controls-and-events/expert.en.md)

## Sources

- [ToolStrip overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/toolstrip-control-overview-windows-forms)
- [ToolStripItem.Command](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstripitem.command)
