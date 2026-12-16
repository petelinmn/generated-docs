---
title: "User interface: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# User interface: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Canvas

A change of one element may force the geometry of the whole `Canvas` to be rebuilt. Frequently changing elements are moved to a separate Canvas. Raycast Target is switched off on non-interactive graphics.

## Scale

`Canvas Scaler` in Scale With Screen Size mode scales to a reference resolution. Take the safe area (`Screen.safeArea`) into account on phones.

## Data binding

UI Toolkit supports runtime binding; in any case keep the game state apart from the view.

## Reference

| What | uGUI | UI Toolkit |
|---|---|---|
| root | `Canvas` | `UIDocument` |
| button | `Button.onClick` | `Button.clicked` |
| text | `TMP_Text` | `Label` |
| finding | a reference in the inspector | `root.Q<T>(name)` |
| list | `ScrollRect` | `ListView` (reuses elements) |

## Gotchas

### Gotcha 1. Updating text every frame

Extra rebuilds and garbage.

### Gotcha 2. A position instead of anchors

Breaks on other screens.

### Gotcha 3. No EventSystem

Buttons are not pressable in uGUI.

## Code review checklist

- [ ] Anchors match the edges
- [ ] Updating is by event
- [ ] Subscriptions are removed
- [ ] Different resolutions and the safe area are checked
- [ ] Raycast Target is off where not needed
- [ ] Gamepad navigation works

## Interview questions

**1. The two UI systems?**

<details><summary>Answer</summary>

uGUI and UI Toolkit.

</details>

**2. What are anchors?**

<details><summary>Answer</summary>

Attachment points to the parent.

</details>

**3. What are UXML and USS?**

<details><summary>Answer</summary>

Markup and styles of UI Toolkit.

</details>

**4. Trick: why does a button not press?**

<details><summary>Answer</summary>

No EventSystem or an element with Raycast Target on top.

</details>

**5. Why is a Canvas expensive?**

<details><summary>Answer</summary>

Rebuilding on changes.

</details>

**6. How to update a score?**

<details><summary>Answer</summary>

On a change event.

</details>

**7. What is the safe area?**

<details><summary>Answer</summary>

The area without cutouts and system bars.

</details>

**8. How to make a long list?**

<details><summary>Answer</summary>

Reuse elements.

</details>

**9. How to separate logic from UI?**

<details><summary>Answer</summary>

The UI subscribes to the state.

</details>

**10. Where is UI Toolkit used in the editor?**

<details><summary>Answer</summary>

In windows and inspectors.

</details>

## Cheat sheet

```text
uGUI: Canvas + RectTransform; UI Toolkit: UXML + USS + C#
anchor to the edge you care about
update on change, not every frame
split busy elements into another Canvas
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
