---
title: "Accessibility"
lang: en
track: web-platform
kind: module
doc: overview
slug: 08-accessibility
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Accessibility

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Accessibility (a11y) is the property of a page that lets people with different abilities use it: without a mouse, without sight, with weak sight, with motor impairments. Most of it comes from correct HTML; the rest is focus, names, contrast and messages about changes.

## Key ideas

- Everything done with a mouse must be doable from a keyboard.
- Every control has a name.
- Focus is visible and never lost.
- Text contrast is at least 4.5 : 1.
- ARIA changes only what is announced, not behaviour.

## Minimal example

```html
<button type="button" aria-label="Close">×</button>
<div role="status">Added to cart</div>
```

## When you need it

- ✅ Always; for many sites it is also a legal requirement.
- ❌ A "version for the visually impaired" instead of an accessible main one is a poor substitute.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | who and why, keyboard, focus, names, contrast |
| [2. Advanced](advanced.en.md) | ARIA, dynamic messages, focus management, testing |
| [3. Expert](expert.en.md) | name computation, WCAG criteria, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 08-accessibility level 5` |
| 6. Tests | not generated yet — `/learn web-platform 08-accessibility level 6` |

## Related materials

- Before: [02 · HTML semantics](../02-html-semantics/overview.en.md), [07 · Forms](../07-forms/overview.en.md)
- Next: [09 · Browser rendering](../09-browser-rendering/overview.en.md)
