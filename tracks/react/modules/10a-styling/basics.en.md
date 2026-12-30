---
title: "Styling components: basics"
lang: en
track: react
kind: module
doc: basics
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Styling components: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [props](../02-props-and-composition/basics.en.md), CSS basics · **Time:** ~1 h

## What this module is about

The components from earlier modules look like unstyled text. By the end you can attach styles to a component, change classes by props, isolate names with CSS Modules and decide when the `style` attribute is needed. The running example is a product card in a store.

## Preparation

A Vite project: `npm create vite@latest teashop -- --template react-ts`, then `npm install` and `npm run dev`. Vite understands CSS files and CSS Modules without configuration.

## The model: labels and a handwritten sticker

`className` is a label on a box: the rules for how boxes with that label look are written separately, in CSS. `style` is a handwritten sticker on one box: quick, but the rule lives only there.

```mermaid
flowchart LR
  P["props and state"] --> C["component"]
  C -->|className| S["CSS file: rules"]
  C -->|style| E["this element only"]
  S --> D["DOM element"]
  E --> D
```

## Classes

The attribute is called `className` because `class` is a JavaScript keyword. The value is a string, and it can be computed:

```tsx
const cx = (...names: (string | false | undefined)[]) => names.filter(Boolean).join(' ');

for (const [sale, soldOut] of [[false, false], [true, false], [true, true]]) {
  console.log(JSON.stringify(cx('card', sale && 'card--sale', soldOut && 'card--sold-out')));
}
```

```text
"card"
"card card--sale"
"card card--sale card--sold-out"
```

The `cx` function drops `false` and `undefined`. Without it a template string inserts them as text:

```tsx
renderToStaticMarkup(<div className={`card ${false && 'sale'} ${undefined}`} />);
// <div class="card false undefined"></div>
```

Projects often use the `clsx` package instead of their own `cx`; it does the same.

## CSS Modules

A plain `import './card.css'` adds rules to the whole page: a `.title` class from one file also affects somebody else's heading. A CSS Module is a file named `*.module.css`; importing it returns an object "name in the file → real name in the page".

```css
/* Card.module.css */
.card { padding: 8px }
.title-big { color: green }
```

```js
import s from './Card.module.css';
console.log(JSON.stringify(s));
```

After a Vite 8 build the object looks like this:

```text
{"card":"_card_11kco_1","title-big":"_title-big_11kco_2"}
```

The same classes are renamed in the CSS, so two files with a `.card` class do not collide. The suffix depends on the project, so never write such names by hand. A name with a hyphen is read as `s['title-big']`.

## The style attribute

```tsx
renderToStaticMarkup(
  <div style={{ width: 200, lineHeight: 1.5, zIndex: 2, fontSize: 16, '--gap': 8, '--pad': '8px' } as React.CSSProperties}>x</div>,
);
```

```text
<div style="width:200px;line-height:1.5;z-index:2;font-size:16px;--gap:8;--pad:8px">x</div>
```

Walkthrough:

- property names are camelCase: `lineHeight` → `line-height`;
- React adds `px` to numbers, but not for unitless properties (`lineHeight`, `zIndex`);
- no `px` is added to custom properties (`--gap`): write the unit yourself.

## When to use

| Way | Fits | Does not fit |
|---|---|---|
| Global CSS | reset, typography, tokens | styles of individual components |
| CSS Modules | application components | styles depending on dozens of values |
| `style` | values from data: width, coordinates | `:hover`, media queries, themes |
| Utility classes (Tailwind) | fast layout with a shared scale | a team not ready for long `className`s |

## Try it yourself

<details>
<summary>Write <code>style={{ lineHeight: '24' }}</code> as a string. What changes?</summary>

A string is passed as is: you get `line-height:24`, that is 24 times the font size rather than 24 pixels.

</details>

<details>
<summary>Two CSS Modules declare a <code>.card</code> class. Which one wins?</summary>

Neither: after the build they are two different classes.

</details>

## Beginner mistakes

- ❌ `class="card"` in JSX → ✅ `className`.
- ❌ `style="color: red"` → ✅ an object `style={{ color: 'red' }}`.
- ❌ `className={\`card ${sale && 'sale'}\`}` → ✅ filter out falsy values.

## Summary

- The design lives in CSS, the component picks classes.
- CSS Modules give local names without extra libraries.
- `style` is for values known only at run time.

**Next:** how to express variants and themes without piling up conditions — in [advanced theory](advanced.en.md).

## Related materials

- [Props and composition](../02-props-and-composition/basics.en.md)

## Sources

- [React: Adding Styles](https://react.dev/learn#adding-styles)
- [react.dev: common props, style](https://react.dev/reference/react-dom/components/common#applying-css-styles)
- [Vite: CSS Modules](https://vite.dev/guide/features#css-modules)
