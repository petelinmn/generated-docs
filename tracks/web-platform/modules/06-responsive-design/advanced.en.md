---
title: "Responsive design: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Responsive design: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Container queries

`container-type: inline-size` declares an element a container: its width cannot depend on its content, and descendants can set conditions on it. The container itself is not styled by its own query — only descendants.

```css
.sidebar { container: side / inline-size; }
@container side (width < 300px) { .card img { display: none; } }
.card h3 { font-size: clamp(1rem, 6cqi, 1.5rem); }
```

A name is needed when containers are nested.

## User preferences

```css
:root { color-scheme: light dark; --bg: light-dark(white, #111); --text: light-dark(#111, #eee); }
body { background: var(--bg); color: var(--text); }

@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after { animation-duration: 0.01ms !important; transition-duration: 0.01ms !important; }
}
```

| Condition | What it tells |
|---|---|
| `prefers-color-scheme` | light or dark theme |
| `prefers-reduced-motion` | less motion |
| `prefers-contrast` | higher contrast |
| `forced-colors` | Windows forced colors mode |

## Input

Window size does not say what is used to control. `(hover: hover)` means hovering exists, `(pointer: coarse)` an imprecise pointer, a finger. For a finger targets are made larger and important things are not hidden behind hover.

## Safe areas

On phones with a cutout add `viewport-fit=cover` and `env(safe-area-inset-bottom)` padding.

## Height on a phone

The address bar collapses on scroll, so `100vh` may be taller than the visible area. `svh` is with bars expanded, `lvh` collapsed, `dvh` current.

## Best practices

- Container conditions on a component, media conditions on the page.
- Font sizes in `rem` inside `clamp()`.
- Check 320px width and 200% zoom.

## Common mistakes

- ❌ Giving a container `inline-size` and expecting a content width: an item in a flex row may collapse.
- ❌ Repeating breakpoint numbers across the whole project.

## Related materials

- [Accessibility](../08-accessibility/overview.en.md)

## Sources

- [MDN: prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@media/prefers-reduced-motion)
- [MDN: light-dark()](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Values/color_value/light-dark)
- [web.dev: The large, small, and dynamic viewport units](https://web.dev/blog/viewport-units)
