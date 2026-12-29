---
title: "Custom controls"
lang: en
track: wpf
kind: module
doc: overview
slug: 15-custom-controls
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A control of your own is made in two ways: a `UserControl` composes existing ones, a custom control defines behavior and a replaceable default template.

## Key ideas

- A `UserControl` is composition.
- Dependency properties.
- `Themes/Generic.xaml` and `DefaultStyleKey`.
- `PART_` and `OnApplyTemplate`.
- `SetCurrentValue` from inside.
- Accessibility through an automation peer.

## Minimal example

```csharp
static QuantityBox() => DefaultStyleKeyProperty.OverrideMetadata(
    typeof(QuantityBox), new FrameworkPropertyMetadata(typeof(QuantityBox)));
```

## When to use and when not

- ✅ A repeating block or new behavior.
- ❌ Only another look — that is a template.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | UserControl vs custom control, dependency properties |
| [2. Advanced](advanced.en.md) | generic.xaml, template parts, OnApplyTemplate |
| [3. Expert](expert.en.md) | default style key, accessibility, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 15-custom-controls level 5` |
| 6. Tests | not generated yet — `/learn wpf 15-custom-controls level 6` |

## Related materials

- Prerequisites: [10 · Templates](../10-templates/overview.en.md)
- Next: [16 · Graphics and animation](../16-graphics-and-animation/overview.en.md)
