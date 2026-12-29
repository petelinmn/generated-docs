---
title: "Windows, navigation and dialogs"
lang: en
track: wpf
kind: module
doc: overview
slug: 14-windows-navigation-dialogs
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Windows, navigation and dialogs

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An application is made of windows: modal dialogs return a result, system dialogs pick files, and transitions inside a window swap content or use a `Frame`.

## Key ideas

- `ShowDialog` and `DialogResult`.
- `Owner`.
- `IsDefault`, `IsCancel`.
- `Closing` can be canceled.
- System dialogs.
- A view model creates no windows.

## Minimal example

```csharp
var dialog = new OrderDialog { Owner = this };
if (dialog.ShowDialog() == true) Add(dialog.CustomerName);
```

## When to use and when not

- ✅ Short forms that must be finished.
- ❌ Chains of many dialogs — screens in one window are better.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | modal windows, DialogResult, Owner |
| [2. Advanced](advanced.en.md) | closing, system dialogs, Frame and Page, dialog service |
| [3. Expert](expert.en.md) | window lifecycle, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 14-windows-navigation-dialogs level 5` |
| 6. Tests | not generated yet — `/learn wpf 14-windows-navigation-dialogs level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md)
- Next: [15 · Custom controls](../15-custom-controls/overview.en.md)
