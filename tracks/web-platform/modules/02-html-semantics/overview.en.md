---
title: "HTML semantics"
lang: en
track: web-platform
kind: module
doc: overview
slug: 02-html-semantics
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# HTML semantics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

HTML names the parts of a page: heading, navigation, main content, button, table. From these names the browser gives behaviour (focus, keyboard, form submission) and builds the accessibility tree for screen readers. A `div` says nothing.

## Key ideas

- An element is chosen by meaning, appearance is set by styles.
- A link goes to an address, a button performs an action.
- `header`, `nav`, `main`, `footer` form landmarks.
- Headings `h1`–`h6` are the page outline, not font sizes.
- Ready-made `dialog`, `details`, `popover` remove the need for hand-written scripts.

## Minimal example

```html
<nav aria-label="Main"><a href="#catalog">Catalog</a></nav>
<main><h1>Green tea</h1><button type="button">Add to cart</button></main>
```

## When you need it

- ✅ Any page: it is the basis of accessibility and search indexing.
- ❌ `div` and `span` are right when no element fits the meaning.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | elements by meaning, page structure, headings, links and buttons |
| [2. Advanced](advanced.en.md) | dialogs, popover, details, tables |
| [3. Expert](expert.en.md) | content model, roles, parsing gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 02-html-semantics level 5` |
| 6. Tests | not generated yet — `/learn web-platform 02-html-semantics level 6` |

## Related materials

- Before: [01 · How a page works](../01-how-a-page-works/overview.en.md)
- Next: [03 · Cascade and selectors](../03-css-cascade-and-selectors/overview.en.md)
