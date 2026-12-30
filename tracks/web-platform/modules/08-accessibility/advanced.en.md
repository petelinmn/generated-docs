---
title: "Accessibility: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Accessibility: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Rules of ARIA

ARIA (Accessible Rich Internet Applications) is a set of attributes refining roles, states and relations. The rules:

1. If there is an HTML element, use it.
2. Do not change the meaning of an element without need.
3. Everything with a `role` must be operable by keyboard.
4. Do not hide focusable things with `aria-hidden`.
5. An interactive element has a name.

| Attribute | For |
|---|---|
| `aria-label`, `aria-labelledby` | the name |
| `aria-describedby` | a description |
| `aria-expanded`, `aria-pressed`, `aria-selected`, `aria-current` | state |
| `aria-controls` | a link to the controlled block |
| `aria-invalid`, `aria-errormessage` | a field error |
| `aria-live` | announcing changes |

The script updates the state: `button.setAttribute('aria-expanded', String(open))`.

## Dynamic messages

A change elsewhere on the page goes unnoticed by a screen reader without a live region.

```html
<div role="status" id="live"></div>
<script>document.querySelector('#live').textContent = 'Green tea added to cart';</script>
```

`role="status"` announces politely, waiting for a pause; `role="alert"` interrupts. The container must already be in the tree before the text changes.

## Focus management

| Situation | Where focus goes |
|---|---|
| a dialog opens | inside; `dialog.showModal()` does it itself |
| a dialog closes | to the button that opened it |
| a list item is deleted | to a neighbour or the list heading |
| navigation inside a single-page app | to the new view heading (`tabindex="-1"`, `focus()`) and a new `document.title` |

A "Skip to content" link at the top of the page lets users pass the menu.

## Composite widgets

Tabs, menus and listboxes follow the WAI-ARIA Authoring Practices patterns: `Tab` enters the group in one step, arrows move inside (roving tabindex: `0` on the active one, `-1` on others).

## Motion and time

Respect `prefers-reduced-motion`; do not make people hurry: messages do not vanish too fast, nothing flashes more than three times a second.

## Best practices

- Check accessibility in review and tests, not before release.
- In tests find elements by role and name: the test checks accessibility too.
- The visible text of a button must be part of its accessible name (voice control).

## Common mistakes

- ❌ `aria-label` on a `div` without a role — the name is not announced reliably.
- ❌ A live region created together with the message.
- ❌ `role="menu"` for ordinary navigation.

## Related materials

- [HTML semantics](../02-html-semantics/overview.en.md)

## Sources

- [WAI-ARIA Authoring Practices](https://www.w3.org/WAI/ARIA/apg/)
- [MDN: ARIA live regions](https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Guides/Live_regions)
