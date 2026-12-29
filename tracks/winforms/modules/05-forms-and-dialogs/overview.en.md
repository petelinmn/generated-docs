---
title: "Forms and dialogs"
lang: en
track: winforms
kind: module
doc: overview
slug: 05-forms-and-dialogs
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Forms and dialogs

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A window opens modally (`ShowDialog`: the code waits for an answer) or modelessly (`Show`: the windows live side by side). A dialog answers with a `DialogResult`, and with data in form properties. Ready-made dialogs cover standard questions and file choosing.

## Key ideas

- `AcceptButton` and `CancelButton` tie Enter and Esc to buttons.
- A button with a `DialogResult` closes the dialog by itself.
- A modal form is disposed by whoever opened it (`using`).
- A modeless one is disposed on close.
- An owner keeps the child window above itself.

## Minimal example

```csharp
using var dialog = new OrderDialog();
if (dialog.ShowDialog(this) == DialogResult.OK)
    Console.WriteLine(dialog.Customer);
```

## When to use and when not

- ✅ A modal dialog when work cannot continue without an answer.
- ❌ A modal window for search or a tool palette.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | modal and modeless forms, `DialogResult`, passing data |
| [2. Advanced](advanced.en.md) | a single modeless window, `TaskDialog`, file dialogs, async forms |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 05-forms-and-dialogs level 5` |
| 6. Tests | not generated yet — `/learn winforms 05-forms-and-dialogs level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md), [04 · Lists and input](../04-lists-and-input/overview.en.md)
- Next: [06 · Data binding](../06-data-binding/overview.en.md)
