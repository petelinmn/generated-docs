---
title: "XAML"
lang: en
track: wpf
kind: module
doc: overview
slug: 02-xaml
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

XAML is an XML markup that describes a tree of .NET objects. It defines the WPF interface: elements and their properties, resources, styles and bindings. All of it can also be written in C#, but markup shows the structure of a window.

## Key ideas

- An element is an object, an attribute a property or event, a nested element is content.
- Type converters turn strings into values.
- Curly braces are markup extensions: resources, static members, bindings.
- An attached property is declared by one class and stored on another object.
- Markup compiles to BAML, but values are checked only at run time.
- Handlers may run before all elements are created.

## Minimal example

```xml
<Button Content="Pay" Width="80" Margin="16,8" />
```

## When to use and when not

- ✅ Everything known in advance: layout, styles, templates.
- ❌ Loading markup from untrusted sources: that is code execution.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | objects and properties, converters, namespaces, markup extensions |
| [2. Advanced](advanced.en.md) | loading order, resources, XamlReader, custom converters and extensions, trees |
| [3. Expert](expert.en.md) | BAML, language reference, pitfalls, code review, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 02-xaml level 5` |
| 6. Tests | not generated yet — `/learn wpf 02-xaml level 6` |

## Related materials

- Prerequisites: [01 · First application](../01-first-app/overview.en.md)
- Next: [03 · Layout](../03-layout/overview.en.md)
- The same idea in other tracks: [UI in Unity](../../../unity/modules/06-ui/overview.en.md)

