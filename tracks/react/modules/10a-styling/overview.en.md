---
title: "Styling components"
lang: en
track: react
kind: module
doc: overview
slug: 10a-styling
part: 2
levels: [1, 2, 3, 4]
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Styling components

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

React does not prescribe how to write styles: it only sets `className` and `style` on elements. Everything else is ordinary CSS and build tooling. Styling is the question of how to keep one component's styles from touching another and how to change the look depending on props and state.

## Key ideas

- `className` is the main tool: styles live in CSS, the component picks classes.
- `style` takes an object; it is for values known only at run time.
- CSS Modules make class names local to a file.
- Component variants are expressed with classes, not by building CSS strings.
- Themes rest on CSS custom properties and need no tree re-render.
- Utility classes (Tailwind) and CSS-in-JS are alternatives with their own cost.

## Minimal example

```tsx
import styles from './Card.module.css';

function Card({ sale, discount }: { sale: boolean; discount: number }) {
  return (
    <article className={sale ? `${styles.card} ${styles.sale}` : styles.card}>
      <div className={styles.bar} style={{ width: `${discount}%` }} />
    </article>
  );
}
```

## When to use and when not

- ✅ CSS Modules are a sensible default for a Vite application.
- ✅ `style` for a progress bar width, coordinates, a colour from data.
- ❌ `style` for all the design: no `:hover`, no media queries, no reuse.
- ❌ Global classes like `.title` in a large project: they collide.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | className and style, CSS Modules |
| [2. Advanced](advanced.en.md) | variants, themes, choosing an approach |
| [3. Expert](expert.en.md) | reference, styles in React 19, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn react 10a-styling level 5` |
| 6. Tests | not generated yet — `/learn react 10a-styling level 6` |

## Related materials

- Prerequisites: [01 · Components and JSX](../01-components-and-jsx/overview.en.md), [02 · Props and composition](../02-props-and-composition/overview.en.md)
- Next: [accessibility](../10b-accessibility/overview.en.md)
- The same idea in other tracks: [Angular: styling and animations](../../../angular/modules/14-styling-and-animations/overview.en.md)
