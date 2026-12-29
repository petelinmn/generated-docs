---
title: "Dependency properties"
lang: en
track: wpf
kind: module
doc: overview
slug: 07-dependency-properties
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Dependency properties

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A dependency property is a property whose value is computed by a system from several sources. Styles, bindings, animation and inheritance rest on it.

## Key ideas

- Default values take no memory per instance.
- A local value beats a style.
- Coercion does not lose the requested value.
- `SetCurrentValue` does not destroy a binding.
- An attached property is stored on a foreign object.
- The default value is shared by all instances.

## Minimal example

```csharp
public static readonly DependencyProperty ValueProperty =
    DependencyProperty.Register(nameof(Value), typeof(int), typeof(RatingControl), new PropertyMetadata(0));

public int Value
{
    get => (int)GetValue(ValueProperty);
    set => SetValue(ValueProperty, value);
}
```

## When to use and when not

- ✅ Properties of your own controls.
- ❌ View model properties.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why they exist, registration, metadata, coercion and validation |
| [2. Advanced](advanced.en.md) | value precedence, inheritance, attached properties, SetCurrentValue |
| [3. Expert](expert.en.md) | full precedence order, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 07-dependency-properties level 5` |
| 6. Tests | not generated yet — `/learn wpf 07-dependency-properties level 6` |

## Related materials

- Prerequisites: [05 · Data binding](../05-data-binding/overview.en.md)
- Next: [08 · Events and input](../08-routed-events-and-input/overview.en.md)
