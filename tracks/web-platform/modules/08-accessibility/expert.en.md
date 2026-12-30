---
title: "Accessibility: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Accessibility: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Name computation

The order of sources (simplified): `aria-labelledby` → `aria-label` → HTML's own means (`label`, `alt`, `caption`, `legend`) → content (for roles that allow it) → `title` and `placeholder`. A description is built separately from `aria-describedby`.

## New in WCAG 2.2

| Criterion | Essence |
|---|---|
| 2.4.11 Focus Not Obscured | focus is not hidden behind a sticky header |
| 2.5.7 Dragging Movements | dragging has a single-pointer alternative |
| 2.5.8 Target Size | a target is at least 24×24 CSS pixels or spaced |
| 3.3.7 Redundant Entry | do not ask again for entered data |
| 3.3.8 Accessible Authentication | sign-in without memory tasks |

## Gotchas

- `display:none`, `visibility:hidden`, `hidden`, `inert` remove from the tree; `opacity:0` does not.
- The `clip-path` trick keeps text for screen readers.
- `role="presentation"` on a focusable element is ignored.
- Screen readers in browse mode intercept keys, so custom shortcuts may not arrive.
- Lists without markers lose the list role in some browsers.

## Trade-offs and alternatives

Ready accessible components are cheaper than your own. Automated tests (axe) catch missing names and contrast but not meaningfulness; manual checks and testing with users are irreplaceable.

## Code review

Bad:

```html
<div class="icon-btn" onclick="remove()">×</div>
<span style="color:#aaa">Price includes delivery</span>
<input placeholder="Email">
<style>*:focus { outline: none }</style>
```

Comments: not a button and nameless; contrast 2.3 : 1; no label; no focus indicator.

Better:

```html
<button type="button" aria-label="Remove green tea">×</button>
<span style="color:#595959">Price includes delivery</span>
<label>Email <input type="email" autocomplete="email"></label>
<style>:focus-visible { outline: 3px solid; outline-offset: 2px }</style>
```

## Code review checklist

- Does the scenario work with a keyboard?
- Do all controls have a name and role?
- Is focus visible and where does it go after actions?
- Is contrast sufficient?
- Are changes announced?

## Interview questions

**1. What is WCAG and its levels?**

<details><summary>Answer</summary>

The accessibility standard; A, AA, AAA.

</details>

**2. The first rule of ARIA?**

<details><summary>Answer</summary>

Do not use ARIA if an HTML element exists.

</details>

**3. Does `role="button"` add behaviour?**

<details><summary>Answer</summary>

No.

</details>

**4. `tabindex` 0, -1, 5?**

<details><summary>Answer</summary>

In document order; script only; breaks the order.

</details>

**5. How to hide only visually?**

<details><summary>Answer</summary>

The visually hidden trick with `clip-path`.

</details>

**6. Minimum text contrast?**

<details><summary>Answer</summary>

4.5 : 1, for large text 3 : 1.

</details>

**7. `:focus` versus `:focus-visible`?**

<details><summary>Answer</summary>

The second applies when an indicator is needed by the input method.

</details>

**8. What is a live region?**

<details><summary>Answer</summary>

An area whose changes are announced.

</details>

**9. What to do with focus after deleting an element?**

<details><summary>Answer</summary>

Move it to a meaningful neighbouring place.

</details>

**10. Why are automated checks not enough?**

<details><summary>Answer</summary>

They do not judge the meaning of names or comfort.

</details>

**11. What is `inert`?**

<details><summary>Answer</summary>

Disables a whole subtree.

</details>

## Cheat sheet

- Keyboard → focus → names → contrast → announcements.

## Related materials

- [Diagnostics](../15-performance-diagnostics/overview.en.md)

## Sources

- [Accessible Name and Description Computation](https://www.w3.org/TR/accname-1.2/)
- [What's New in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/)
