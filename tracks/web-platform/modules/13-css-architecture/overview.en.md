---
title: "CSS architecture"
lang: en
track: web-platform
kind: module
doc: overview
slug: 13-css-architecture
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# CSS architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

CSS is global: any rule can touch any element. Architecture is the set of agreements that keeps the styles of a large site from getting in each other's way: layer order, class names, shared values and component boundaries.

## Key ideas

- Low and even specificity.
- `@layer` sets the order of groups explicitly.
- Design tokens are named values in variables.
- A class name or a tool limits the scope.
- A theme is another set of token values.

## Minimal example

```css
@layer reset, tokens, base, components, utilities;
@layer tokens { :root { --color-accent: darkgreen; --space-2: 8px; } }
```

## When you need it

- ✅ More than one developer or more than a few pages.
- ❌ A one-page sketch.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | globality and specificity, layers, BEM, tokens, themes |
| [2. Advanced](advanced.en.md) | CSS Modules, the utility approach, CSS-in-JS, @scope |
| [3. Expert](expert.en.md) | migration, tools, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 13-css-architecture level 5` |
| 6. Tests | not generated yet — `/learn web-platform 13-css-architecture level 6` |

## Related materials

- Before: [03 · Cascade and selectors](../03-css-cascade-and-selectors/overview.en.md)
- Next: [14 · Core Web Vitals](../14-web-vitals/overview.en.md)
