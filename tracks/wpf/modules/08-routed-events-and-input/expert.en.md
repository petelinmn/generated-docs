---
title: "Events and input: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Events and input: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How the route is built

On `RaiseEvent` WPF builds the list of handlers in advance: from the source up the visual tree, switching to the logical one where there is no visual parent. A tunneling event walks the same list from the end. Changing the tree during handling no longer changes the route. The `PreviewX` and `X` pair is raised with **one arguments object**, so `Handled` in `Preview` also silences the main event.

| Argument member | Meaning |
|---|---|
| `sender` | the element with the handler |
| `Source` | the source from the logical tree point of view |
| `OriginalSource` | the deepest element, including one inside a template |
| `RoutedEvent`, `Handled` | — |

## Input reference

| Group | Events and types |
|---|---|
| mouse | `MouseDown/Up/Move/Wheel`, `MouseEnter/Leave` (direct), `MouseDoubleClick` (`Control` only) |
| keyboard | `KeyDown/Up`, `TextInput`, `Keyboard.Modifiers` |
| focus | `GotFocus`, `GotKeyboardFocus`, `IsKeyboardFocusWithin` |
| touch and stylus | `TouchDown`, `ManipulationDelta`, `StylusDown` |
| drag and drop | `DragDrop.DoDragDrop`, `AllowDrop`, `DragOver`, `Drop` |

A system key (with Alt) arrives as `e.Key == Key.System`, the real one in `e.SystemKey`. With an input method editor (IME) it is `Key.ImeProcessed` and `e.ImeProcessedKey`.

## Pitfalls

1. A button swallows `MouseLeftButtonDown`.
2. `Handled` in `Preview` silences the paired event too.
3. An element without a `Background` gets no clicks on empty space: a `Transparent` background receives them, no background (`null`) does not.
4. `OriginalSource` may be a part of a template rather than what the markup describes.
5. Alt combinations are not visible in `e.Key`.
6. A disabled element receives no input events.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| parent handler | one subscription, covers new elements | needs source analysis |
| command | testable, knows availability | not for every event |
| class handler | applies to all instances | global and cannot be removed |

## Code review checklist

- `sender` is not cast to the source type.
- `Handled` is set deliberately.
- No application logic in mouse handlers where commands fit.
- Keyboard operation works as well as the mouse.
- Mouse capture is released.
- An input filter does not replace validation.

## Interview questions

**1. The three routing strategies?**

<details><summary>Answer</summary>

Tunneling, bubbling, direct.

</details>

**2. What does `Handled` do?**

<details><summary>Answer</summary>

Stops ordinary handlers further along the route.

</details>

**3. How do you still receive a handled event?**

<details><summary>Answer</summary>

`AddHandler(..., handledEventsToo: true)`.

</details>

**4. `Source` vs `OriginalSource`?**

<details><summary>Answer</summary>

The logical source and the deepest element.

</details>

**5. Trick: why does `MouseLeftButtonDown` not fire on a button?**

<details><summary>Answer</summary>

The button marks it handled.

</details>

**6. How do you handle `Click` of all buttons of a panel?**

<details><summary>Answer</summary>

`Button.Click="..."` / `AddHandler(ButtonBase.ClickEvent, ...)`.

</details>

**7. What is a class handler?**

<details><summary>Answer</summary>

A per-type handler invoked before instance handlers.

</details>

**8. How does `KeyDown` differ from `TextInput`?**

<details><summary>Answer</summary>

A key versus an entered character.

</details>

**9. Trick: why does a panel ignore clicks between its elements?**

<details><summary>Answer</summary>

It has no background; set `Background="Transparent"`.

</details>

**10. Kinds of focus?**

<details><summary>Answer</summary>

Keyboard and logical.

</details>

## Cheat sheet

```text
Preview (root -> source), then bubbling (source -> root), one args object
e.Handled stops normal handlers; handledEventsToo still receives
Alt keys: e.Key == Key.System, use e.SystemKey
```

## Related materials

- [04 · Controls: expert](../04-controls-and-content/expert.en.md)

## Sources

- [Routed events overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview)
- [UIElement.AddHandler](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement.addhandler)
