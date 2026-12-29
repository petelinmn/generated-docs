---
title: "Dependency properties: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Dependency properties: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The precedence order

From strongest to weakest:

| No | Source |
|---|---|
| 1 | property system coercion |
| 2 | an active animation |
| 3 | local value (attribute, code, binding, resource) |
| 4 | values from the templated parent: template triggers, then template setters |
| 5 | implicit style (for the `Style` property only) |
| 6 | style triggers |
| 7 | template triggers |
| 8 | style setters |
| 9 | theme style: triggers, then setters |
| 10 | inheritance |
| 11 | default value from metadata |

Item 1 explains why `Maximum` recomputes `Value` over any source.

## Inside

`DependencyProperty.Register` returns an identifier, and values are stored in a `DependencyObject` only for the properties that were set. So a declared but never set property takes nothing in an instance. A subclass can override metadata with `OverrideMetadata` (for example the default style, `DefaultStyleKeyProperty`), and `AddOwner` lets another type share the same property, as `TextElement.FontSize` and `Control.FontSize` do.

## FrameworkPropertyMetadataOptions reference

| Flag | Effect on change |
|---|---|
| `AffectsMeasure`, `AffectsArrange` | layout |
| `AffectsParentMeasure`, `AffectsParentArrange` | parent layout |
| `AffectsRender` | redraw |
| `Inherits` | inheritance down the tree |
| `BindsTwoWayByDefault` | `TwoWay` |
| `NotDataBindable` | no binding |
| `Journal` | keep in the navigation journal |

## Pitfalls

1. A local value disables style triggers for that property.
2. A mutable default value is shared by all instances.
3. The wrapper setter is not called by markup and bindings.
4. `DependencyPropertyDescriptor.AddValueChanged` holds the object strongly: call `RemoveValueChanged`.
5. A `ValidateValueCallback` does not see the instance. Dependencies between properties are handled by coercion.
6. An animation overrides the local value: an assignment after `HoldEnd` "does not work" ([module 16](../16-graphics-and-animation/advanced.en.md)).

## Trade-offs

| Choice | For | Against |
|---|---|---|
| dependency property | styles, bindings, animation | verbose |
| plain property | simple | not a binding target |
| attached property | adds behaviour to any element | less obvious when reading markup |

## Code review checklist

- The wrapper contains only `GetValue` and `SetValue`.
- Field names end with `Property` and match the property.
- No mutable objects as default values.
- Dependent properties are recomputed with `CoerceValue`.
- `SetCurrentValue` is used from inside a control.
- `AddValueChanged` subscriptions are removed.

## Interview questions

**1. Why dependency properties?**

<details><summary>Answer</summary>

Styles, bindings, animation, inheritance, defaults without per-instance memory.

</details>

**2. How is one registered?**

<details><summary>Answer</summary>

`DependencyProperty.Register(name, type, ownerType, metadata)`.

</details>

**3. Which is stronger: a style or a local value?**

<details><summary>Answer</summary>

The local value.

</details>

**4. Trick: is the wrapper setter called for `Value="3"` in XAML?**

<details><summary>Answer</summary>

No, `SetValue` is called.

</details>

**5. What is value coercion?**

<details><summary>Answer</summary>

Adjusting the effective value while keeping the requested one.

</details>

**6. `SetValue` vs `SetCurrentValue`?**

<details><summary>Answer</summary>

The first sets a local value, the second changes the value without changing its source.

</details>

**7. What is an attached property?**

<details><summary>Answer</summary>

A property declared by one type and stored on another object.

</details>

**8. Trick: what is wrong with `new PropertyMetadata(new List<string>())`?**

<details><summary>Answer</summary>

One list for all instances.

</details>

**9. How do you make a property inherited?**

<details><summary>Answer</summary>

`FrameworkPropertyMetadataOptions.Inherits` (`RegisterAttached`).

</details>

**10. How do you find where a value came from?**

<details><summary>Answer</summary>

`DependencyPropertyHelper.GetValueSource`.

</details>

## Cheat sheet

```text
coercion > animation > local > templated parent > style triggers > template triggers > style setters > theme > inherited > default
ClearValue removes the local value; SetCurrentValue keeps the source
```

## Related materials

- [09 · Styles: expert](../09-resources-styles-triggers/expert.en.md)
- [17 · Performance](../17-performance/expert.en.md)

## Sources

- [Dependency property value precedence](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-value-precedence)
- [Framework property metadata](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/framework-property-metadata)
