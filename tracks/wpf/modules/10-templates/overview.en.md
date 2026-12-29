---
title: "Templates"
lang: en
track: wpf
kind: module
doc: overview
slug: 10-templates
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Templates

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Templates define what a control consists of (`ControlTemplate`) and how data looks (`DataTemplate`). The control's behavior stays the same.

## Key ideas

- Controls are lookless.
- `TemplateBinding` passes properties into a template.
- `ContentPresenter` shows the content.
- A `DataTemplate` with `DataType` applies by itself.
- `PART_` names are a contract with the control's code.
- States are described by triggers or `VisualStateManager`.

## Minimal example

```xml
<DataTemplate DataType="{x:Type local:Order}">
    <TextBlock Text="{Binding Customer}" />
</DataTemplate>
```

## When to use and when not

- ✅ A new shape of a control, displaying objects.
- ❌ Only colors and margins — a style is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | ControlTemplate, TemplateBinding, ContentPresenter, DataTemplate |
| [2. Advanced](advanced.en.md) | template selection, named parts, visual states |
| [3. Expert](expert.en.md) | template application, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 10-templates level 5` |
| 6. Tests | not generated yet — `/learn wpf 10-templates level 6` |

## Related materials

- Prerequisites: [09 · Styles and triggers](../09-resources-styles-triggers/overview.en.md)
- Next: [11 · Items and collections](../11-items-and-collections/overview.en.md)
