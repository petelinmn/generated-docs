---
title: "CSS architecture: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# CSS architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## CSS Modules

```css
/* Card.module.css */
.title { color: var(--color-accent); }
```

```js
import styles from './Card.module.css';
element.className = styles.title;
```

The bundler renames the class to a unique one, and `.title` from different files do not clash. This is a bundler feature, not a browser one.

## The utility approach

Classes such as `flex gap-4 text-sm` come from a limited scale. Styles almost stop growing, and repetition is factored into framework components rather than new classes.

## Libraries in a layer

```css
@import url("vendor.css") layer(vendor);
@layer vendor, components;
```

Foreign styles lose to your own without a specificity race.

## Tokens as data

Tokens are kept in one file (for example JSON in the Design Tokens format) from which CSS, mobile app styles and documentation are generated.

## Theming without a flash

```html
<script>document.documentElement.dataset.theme = localStorage.getItem('theme') ?? 'light';</script>
```

A small inline script in `head` runs before the first paint. By default `prefers-color-scheme` is respected.

## Best practices

- A style linter (stylelint) forbidding IDs and `!important`.
- Look for dead rules in the Coverage tab.
- Visual tests of components.

## Common mistakes

- ❌ Tokens "for every case" — hundreds of names nobody uses.
- ❌ A modifier applied without its block.

## Related materials

- [Cascade](../03-css-cascade-and-selectors/overview.en.md)

## Sources

- [CSS Modules](https://github.com/css-modules/css-modules)
- [Design Tokens Community Group](https://www.designtokens.org/)
