---
title: "Events and input"
lang: en
track: wpf
kind: module
doc: overview
slug: 08-routed-events-and-input
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Events and input

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF events travel through the element tree: first down (`Preview`), then up. This allows intercepting input and serving many elements with one handler.

## Key ideas

- Tunneling, bubbling, direct events.
- `Handled` stops ordinary handlers.
- `sender` and `Source` are different elements.
- A button swallows the mouse press.
- Custom events are registered as routed ones.
- An input filter does not replace validation.

## Minimal example

```xml
<StackPanel Button.Click="OnToolbarClick">
    <Button Content="Pay" />
    <Button Content="Ship" />
</StackPanel>
```

## When to use and when not

- ✅ Intercepting input and UI behaviour.
- ❌ Application actions on buttons — commands are better.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | tunneling and bubbling, Handled, a shared handler on a parent |
| [2. Advanced](advanced.en.md) | swallowed events, custom routed events, keyboard and focus |
| [3. Expert](expert.en.md) | route internals, input reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 08-routed-events-and-input level 5` |
| 6. Tests | not generated yet — `/learn wpf 08-routed-events-and-input level 6` |

## Related materials

- Prerequisites: [07 · Dependency properties](../07-dependency-properties/overview.en.md)
- Next: [09 · Resources, styles, triggers](../09-resources-styles-triggers/overview.en.md)
