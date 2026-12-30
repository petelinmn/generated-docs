---
title: "Animations and transitions"
lang: en
track: web-platform
kind: module
doc: overview
slug: 12-animations
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Animations and transitions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An animation shows what happened: a card "moved" into the cart, a panel opened. CSS does smooth transitions between two states and keyframe animations; from script the Web Animations API controls the same things.

## Key ideas

- `transition` goes from the old value to the new one.
- `@keyframes` + `animation` is a script by frames.
- `transform` and `opacity` are the cheapest.
- A transition needs a computed starting state.
- `prefers-reduced-motion`: respect the request for less motion.

## Minimal example

```css
.button { transition: transform 150ms ease-out; }
.button:active { transform: scale(0.96); }
```

## When you need it

- ✅ To link cause and effect, to show a change.
- ❌ Decoration that delays the user.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | transitions, keyframes, transform and opacity, motion by preference |
| [2. Advanced](advanced.en.md) | Web Animations API, events, view transitions, appearing from display:none |
| [3. Expert](expert.en.md) | cascade order, the compositor, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 12-animations level 5` |
| 6. Tests | not generated yet — `/learn web-platform 12-animations level 6` |

## Related materials

- Before: [09 · Browser rendering](../09-browser-rendering/overview.en.md)
- Next: [13 · CSS architecture](../13-css-architecture/overview.en.md)
