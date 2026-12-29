---
title: "Resources, styles, triggers: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Resources, styles, triggers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Resource lookup

```mermaid
flowchart TD
    A["element.Resources"] --> B["parents up the tree"] --> C["window"] --> D["Application.Resources"] --> E["theme dictionaries"] --> F["system resources"]
```

The lookup stops at the first match; in each dictionary its own entries come first, then merged ones from the last. `TryFindResource` returns `null` instead of throwing. An implicit style is a resource with the key `typeof(Button)`, a data template one with a `DataTemplateKey`.

## Trigger reference

| Trigger | Condition | Where |
|---|---|---|
| `Trigger` | dependency property | `Style`, `ControlTemplate` |
| `MultiTrigger` | several properties | `Style`, `ControlTemplate` |
| `DataTrigger` | binding value | `Style`, `ControlTemplate`, `DataTemplate` |
| `MultiDataTrigger` | several bindings | `Style`, `ControlTemplate`, `DataTemplate` |
| `EventTrigger` | routed event | actions such as `BeginStoryboard` |

`FrameworkElement.Triggers` (directly on an element) accepts only `EventTrigger`. A `DataTrigger` compares for equality: "greater than" needs a converter or a model property.

## Pitfalls

1. A local value disables a trigger.
2. An implicit style does not apply to subclasses of the type.
3. An implicit `TextBlock` style in `Application.Resources` penetrates all control templates.
4. A style cannot be changed after it is applied: it is sealed.
5. `Value="True"` in a `DataTrigger` is compared after converting the string to the value type; for `null` write `{x:Null}`.
6. An element declared in `Setter.Value` is a single instance for all uses: an exception on the second.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `StaticResource` | fast, fails early | no theme switching |
| `DynamicResource` | follows changes | costlier, typos are silent |
| trigger | markup only | complex conditions are bulky |
| model property | testable | the model knows about view state |

## Code review checklist

- Keyed styles declare `BasedOn` where needed.
- No local values that silence triggers.
- Theme-dependent values use `DynamicResource`.
- Colors are not hard-coded in templates.
- Implicit styles are declared in a deliberate scope.
- Use of the experimental `ThemeMode` is marked in the project.

## Interview questions

**1. What is an implicit style?**

<details><summary>Answer</summary>

A style without a key; the type is the key.

</details>

**2. What is `BasedOn` for?**

<details><summary>Answer</summary>

To inherit setters and triggers of another style.

</details>

**3. `Trigger` vs `DataTrigger`?**

<details><summary>Answer</summary>

An element property versus a binding value.

</details>

**4. Trick: does a `ToggleButton` get the implicit `Button` style?**

<details><summary>Answer</summary>

No.

</details>

**5. How do you switch a theme at run time?**

<details><summary>Answer</summary>

Replace the dictionary and refer to resources with `DynamicResource`.

</details>

**6. Where is a resource looked up?**

<details><summary>Answer</summary>

The element, its ancestors, the application, the theme, the system.

</details>

**7. Which of two equal keys in merged dictionaries wins?**

<details><summary>Answer</summary>

The one attached later.

</details>

**8. Can two styles apply to one element?**

<details><summary>Answer</summary>

No, only by inheritance.

</details>

**9. What is `ThemeMode`?**

<details><summary>Answer</summary>

The Fluent theme switch (since .NET 9), experimental in code.

</details>

**10. Trick: why does an `IsMouseOver` trigger not change a button's background?**

<details><summary>Answer</summary>

The theme template sets the hover background with its own trigger; a custom template is needed.

</details>

## Cheat sheet

```text
local > style triggers > style setters
implicit style key = exact type; BasedOn="{StaticResource {x:Type Button}}"
merged dictionaries: last one wins
```

## Related materials

- [07 · Dependency properties: expert](../07-dependency-properties/expert.en.md)

## Sources

- [XAML resources overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/systems/xaml-resources-overview)
- [TriggerBase](https://learn.microsoft.com/en-us/dotnet/api/system.windows.triggerbase)
