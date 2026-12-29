---
title: "Validation"
lang: en
track: winforms
kind: module
doc: overview
slug: 08-validation
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Input validation in WinForms is built on the `Validating` event, which arrives when focus leaves a field. `ErrorProvider` shows a message next to the field, `ValidateChildren` checks the whole form.

## Key ideas

- `e.Cancel = true` means the value is wrong.
- `ErrorProvider` is modeless and does not interrupt typing.
- Validate the whole form before saving.
- Give the cancel button `CausesValidation = false`.
- Domain rules live in the model, not in handlers.

## Minimal example

```csharp
name.Validating += (_, e) =>
{
    e.Cancel = name.Text.Length == 0;
    errors.SetError(name, e.Cancel ? "Enter a name" : "");
};
```

## When to use and when not

- ✅ Feedback to the user on a form.
- ❌ The only protection of data: validate in the model or on the server too.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `Validating`, `ErrorProvider`, `ValidateChildren` |
| [2. Advanced](advanced.en.md) | `CausesValidation`, cancel, `AutoValidate`, model validation |
| [3. Expert](expert.en.md) | event order, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 08-validation level 5` |
| 6. Tests | not generated yet — `/learn winforms 08-validation level 6` |

## Related materials

- Prerequisites: [02 · Controls and events](../02-controls-and-events/overview.en.md), [07 · DataGridView](../07-datagridview/overview.en.md)
- Next: [09 · Menus and toolbars](../09-menus-and-toolbars/overview.en.md)
