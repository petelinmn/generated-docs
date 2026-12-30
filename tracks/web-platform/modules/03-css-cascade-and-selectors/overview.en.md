---
title: "Cascade and selectors"
lang: en
track: web-platform
kind: module
doc: overview
slug: 03-css-cascade-and-selectors
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Cascade and selectors

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Several rules often claim one element. The cascade is the order by which the browser picks a winner for each property: importance and layer, then selector specificity, then order in the text. What no rule sets is taken from the parent or from the default.

## Key ideas

- It is not "the last rule" that wins but first the more specific one.
- Specificity: IDs, then classes and attributes, then elements.
- Text properties are inherited, borders and spacing are not.
- `@layer` sets the priority of rule groups regardless of specificity.
- Custom properties (`--accent`) are substituted at computed-value time.

## Minimal example

```css
.button { background: gainsboro; }
.button.primary { background: darkgreen; }   /* more specific, wins */
```

## When you need it

- ✅ "The style does not apply" and you are tempted to add `!important`.
- ✅ Designing styles that do not break each other.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | selectors, specificity, order, inheritance |
| [2. Advanced](advanced.en.md) | layers, variables, :is/:where/:has, nesting |
| [3. Expert](expert.en.md) | the cascade algorithm, keywords, invalid declarations, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 03-css-cascade-and-selectors level 5` |
| 6. Tests | not generated yet — `/learn web-platform 03-css-cascade-and-selectors level 6` |

## Related materials

- Before: [02 · HTML semantics](../02-html-semantics/overview.en.md)
- Next: [04 · Box model and flow](../04-box-model-and-flow/overview.en.md)
