---
title: "Custom controls: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 11-custom-controls
part: 2
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## What is underneath

`Component` gives `Site` and `Dispose`, `Control` adds a window and events, `ScrollableControl` scrolling, `ContainerControl` focus and validation management; `UserControl` and `Form` derive from it.

```mermaid
flowchart TD
    C["Component"] --> K["Control"] --> S["ScrollableControl"] --> CC["ContainerControl"]
    CC --> U["UserControl"]
    CC --> F["Form"]
```

## Reference

| Member | Meaning |
|---|---|
| `SetStyle(ControlStyles, bool)` | how the control paints and takes input |
| `CreateParams` | native window styles |
| `DefaultSize` | the initial size |
| `DesignMode`, `IsAncestorSiteInDesignMode` | whether it runs in the designer |
| `[DefaultEvent]`, `[DefaultProperty]` | designer behavior |
| `IExtenderProvider` | add a property to other controls (like `ToolTip`) |

## Pitfalls

1. `DesignMode` is `False` in the constructor and for nested controls.
2. Without `base.OnXxx` the event is lost.
3. An input filter does not protect the value.
4. An exception in a constructor or `OnPaint` breaks the form designer.
5. A public property without a serialization setting does not compile (`WFO1000`).
6. Inner controls' properties are not visible outside until exposed.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `UserControl` | designer, quick | extra window handles |
| own `Control` with `OnPaint` | one handle, any look | everything by hand, accessibility included |

## Code review checklist

- `base.OnXxx` is called.
- The constructor is designer-safe.
- Properties have serialization settings.
- No references to particular forms.
- Created resources are disposed.

## Interview questions

**1. What three kinds of custom controls exist?**

<details><summary>Answer</summary>

Composite, inherited, custom-painted.

</details>

**2. What does `UserControl` derive from?**

<details><summary>Answer</summary>

`ContainerControl`.

</details>

**3. Why is overriding `OnClick` better than subscribing?**

<details><summary>Answer</summary>

The order is under control and independent of other subscribers.

</details>

**4. What happens without `base.OnClick`?**

<details><summary>Answer</summary>

Subscribers get no event.

</details>

**5. Trick: `DesignMode` in the constructor?**

<details><summary>Answer</summary>

Always `False`: `Site` is not assigned yet.

</details>

**6. What does `DefaultValue` do?**

<details><summary>Answer</summary>

Controls serialization and display in the designer; it does not assign the value.

</details>

**7. What is `WFO1000`?**

<details><summary>Answer</summary>

A property has no serialization setting.

</details>

**8. How do you add a property to all controls on a form?**

<details><summary>Answer</summary>

`IExtenderProvider`.

</details>

**9. Trick: there is a digit filter, yet letters are in the box. How?**

<details><summary>Answer</summary>

Pasting or assigning `Text`.

</details>

**10. Why is a control missing from the Toolbox?**

<details><summary>Answer</summary>

The project is not built, or the class has no public parameterless constructor.

</details>

## Cheat sheet

```text
class X : UserControl { public event EventHandler? Changed; }
[Category, Description, DefaultValue] on public properties
override OnXxx(e) { ...; base.OnXxx(e); }
```

## Related materials

- [02 · Controls and events](../02-controls-and-events/expert.en.md)

## Sources

- [UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.usercontrol)
- [ControlStyles](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.controlstyles)
