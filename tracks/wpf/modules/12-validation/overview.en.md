---
title: "Validation"
lang: en
track: wpf
kind: module
doc: overview
slug: 12-validation
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Input validation in WPF is part of binding: rules keep a bad value out of the model, `INotifyDataErrorInfo` reports view model errors.

## Key ideas

- `ValidationRule` checks before the write.
- `INotifyDataErrorInfo` carries view model errors.
- `Validation.HasError` is the element state.
- `ErrorTemplate` is the error look.
- `BindingGroup` checks fields together.
- Conversion errors are invisible to the view model.

## Minimal example

```xml
<TextBox Text="{Binding Quantity, ValidatesOnExceptions=True}" />
```

## When to use and when not

- ✅ Any input form.
- ❌ As the only data protection: the server checks on its own.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | ValidationRule, INotifyDataErrorInfo, showing errors |
| [2. Advanced](advanced.en.md) | exceptions, ErrorTemplate, BindingGroup |
| [3. Expert](expert.en.md) | validation pipeline, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 12-validation level 5` |
| 6. Tests | not generated yet — `/learn wpf 12-validation level 6` |

## Related materials

- Prerequisites: [05 · Data binding](../05-data-binding/overview.en.md)
- Next: [13 · Threading and async](../13-threading-and-async/overview.en.md)
