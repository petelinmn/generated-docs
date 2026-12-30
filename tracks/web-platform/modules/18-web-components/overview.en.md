---
title: "Web components"
lang: en
track: web-platform
kind: module
doc: overview
slug: 18-web-components
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Web components

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Web components are the standard way to make your own tag: a `<tea-card>` with its own markup, styles and behaviour that works in any framework and without one.

## Key ideas

- A custom element is a class bound to a name with a hyphen.
- Shadow DOM isolates markup and styles.
- A `slot` lets the user's content in.
- Outside configuration goes through attributes, CSS variables and `::part`.
- Accessibility is the author's responsibility.

## Minimal example

```js
class TeaBadge extends HTMLElement {
  connectedCallback() { this.textContent = 'New'; }
}
customElements.define('tea-badge', TeaBadge);
```

## When you need it

- ✅ Widgets and a design system for different applications.
- ❌ Ordinary parts of one framework application.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | custom elements, shadow DOM, template, slots, styles |
| [2. Advanced](advanced.en.md) | forms, ARIA, declarative shadow DOM, use with frameworks |
| [3. Expert](expert.en.md) | events, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 18-web-components level 5` |
| 6. Tests | not generated yet — `/learn web-platform 18-web-components level 6` |

## Related materials

- Before: [13 · CSS architecture](../13-css-architecture/overview.en.md), [07 · Forms](../07-forms/overview.en.md)
