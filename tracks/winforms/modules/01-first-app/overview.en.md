---
title: "First app"
lang: en
track: winforms
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# First app

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A WinForms application is a form and a message loop: `Application.Run` shows a window and passes user actions to it until it is closed.

## Key ideas

- A form and controls are objects derived from `Control`.
- Controls are added to `Controls`.
- One UI thread handles messages one at a time.
- Lifecycle: `Load`, `Shown`, `FormClosing`, `FormClosed`.
- A long handler freezes the window.
- The window handle is created lazily.

## Minimal example

```csharp
var form = new Form { Text = "Order desk" };
form.Controls.Add(new Label { Text = "No orders yet", AutoSize = true });
Application.Run(form);
```

## When to use and when not

- ✅ Internal tools and input forms on Windows.
- ❌ Cross-platform and web applications.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | project, `Program.Main`, the form, the message loop, lifecycle |
| [2. Advanced](advanced.en.md) | canceling a close, several windows, exceptions, startup settings |
| [3. Expert](expert.en.md) | Windows messages, handles, threads, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 01-first-app level 5` |
| 6. Tests | not generated yet — `/learn winforms 01-first-app level 6` |

## Related materials

- Next: [02 · Controls and events](../02-controls-and-events/overview.en.md)
- [WPF: first app](../../../wpf/modules/01-first-app/overview.en.md)
