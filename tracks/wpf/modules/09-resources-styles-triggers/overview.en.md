---
title: "Resources, styles, triggers"
lang: en
track: wpf
kind: module
doc: overview
slug: 09-resources-styles-triggers
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Resources, styles, triggers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Resources keep shared values, styles keep sets of property values, triggers change them on conditions. Together they define the look of an application and allow theme switching.

## Key ideas

- An implicit style applies to the exact type.
- A style without `BasedOn` replaces the implicit one entirely.
- A trigger restores the value by itself.
- A local value beats a style.
- A theme is switched by replacing a dictionary and using `DynamicResource`.
- Fluent is enabled with `ThemeMode`.

## Minimal example

```xml
<Style TargetType="Button">
    <Setter Property="Margin" Value="4" />
</Style>
```

## When to use and when not

- ✅ A shared look and state-dependent values.
- ❌ Changing a control's structure — that is a template.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | styles, implicit styles, BasedOn, triggers |
| [2. Advanced](advanced.en.md) | resource dictionaries, theme switching, implicit style scope, Fluent |
| [3. Expert](expert.en.md) | resource lookup, trigger reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 09-resources-styles-triggers level 5` |
| 6. Tests | not generated yet — `/learn wpf 09-resources-styles-triggers level 6` |

## Related materials

- Prerequisites: [07 · Dependency properties](../07-dependency-properties/overview.en.md)
- Next: [10 · Templates](../10-templates/overview.en.md)
