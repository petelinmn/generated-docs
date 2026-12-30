---
title: "Cascade and selectors: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Cascade and selectors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-html-semantics/overview.en.md) · **Time:** ~2.5 h

## What this module is about

The Tea Shop has a common button style, a primary button style and a special look in the cart. All three rules concern one element, and it has one colour. While the order of choice is unknown, styles are tuned by guessing and grow `!important`.

By the end you can predict the final value of a property from a set of rules and explain why that one won.

## A CSS rule

```css
.sale { color: firebrick; }
```

`.sale` is a selector: which elements to pick. In braces are "property: value" declarations. Styles are included as a file with `<link rel="stylesheet">` or in a `<style>` tag.

| Selector | Picks |
|---|---|
| `button` | elements by name |
| `.primary` | by class |
| `#checkout` | by `id` |
| `[type="button"]` | by attribute |
| `.card p` | `p` at any depth inside `.card` |
| `.card > p` | only child `p` |
| `.button.primary` | an element with both classes |
| `a:hover`, `li:first-child` | by state and position (pseudo-classes) |
| `p::first-line` | a part of an element (pseudo-element) |
| `h1, h2` | a list: both |

## Where styles come from

Declarations come from three places. The browser has its own stylesheet: by it headings are large and links blue. The site author's styles are files, `<style>` and the `style="…"` attribute of an element. The user can impose settings too, for example a large font. Normal author declarations beat browser ones at any specificity, so a single `button { … }` is enough to override the default look of a button.

A property value is often relative. `px` is a CSS pixel, `em` the element's font size, `rem` the root element's font size (usually 16px), `%` a share of the parent's size. Sizes are covered in [module 04](../04-box-model-and-flow/overview.en.md).

## A page for experiments

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Tea Shop: cascade</title>
  <style>
    body { color: #222222; font-family: sans-serif; }
    button { padding: 8px 16px; }
    .button { background: rgb(220, 220, 220); }
    .button.primary { background: rgb(0, 100, 0); color: white; }
    #checkout .button { background: rgb(0, 0, 139); }
    .card p { margin: 0; }
    .sale { color: rgb(178, 34, 34); }
  </style>
</head>
<body>
  <article class="card">
    <h2>Green tea</h2>
    <p class="sale">Sale: <strong>6.90 EUR</strong></p>
    <button class="button">Details</button>
    <button class="button primary">Add to cart</button>
  </article>
  <section id="checkout">
    <button class="button primary">Pay</button>
  </section>
</body>
</html>
```

Final values are asked from the browser (DevTools console):

```js
for (const button of document.querySelectorAll('button')) {
  const style = getComputedStyle(button);
  console.log(`${button.textContent}: ${style.backgroundColor}, text ${style.color}, font ${style.fontFamily}`);
}
const strong = getComputedStyle(document.querySelector('strong'));
console.log(`strong: color ${strong.color}, margin-top ${strong.marginTop}, weight ${strong.fontWeight}`);
console.log(`h2: size ${getComputedStyle(document.querySelector('h2')).fontSize}`);
```

```text
Details: rgb(220, 220, 220), text rgb(0, 0, 0), font Arial
Add to cart: rgb(0, 100, 0), text rgb(255, 255, 255), font Arial
Pay: rgb(0, 0, 139), text rgb(255, 255, 255), font Arial
strong: color rgb(178, 34, 34), margin-top 0px, weight 700
h2: size 24px
```

## The model: a tournament for each property

The browser does not choose "a whole rule". For each property of each element it collects all matching declarations and runs a selection.

```mermaid
flowchart TB
  A["all declarations for one property"] --> B{"origin and importance"}
  B --> C{"cascade layer"}
  C --> D{"specificity"}
  D --> E{"order in source: the later one"}
  E --> W["cascaded value"]
  A -.none.-> I{"inherited property?"}
  I -->|yes| P["value of the parent"]
  I -->|no| N["initial value"]
```

It is convenient to start reading from the middle: layers and importance are in [advanced theory](advanced.en.md), while in ordinary code specificity and order decide.

## Specificity

Specificity is three numbers: the count of IDs; of classes, attributes and pseudo-classes; of element names and pseudo-elements. They are compared left to right.

| Selector | Specificity |
|---|---|
| `button` | 0-0-1 |
| `.button` | 0-1-0 |
| `.button.primary` | 0-2-0 |
| `#checkout .button` | 1-1-0 |

Reading the output:

- "Details" matches `button` and `.button`: the background comes from `.button`, padding from `button` — different properties do not compete.
- "Add to cart": `.button.primary` (0-2-0) beats `.button` (0-1-0).
- "Pay": `#checkout .button` (1-1-0) beats all on background. That rule does not set the text colour, so white from `.button.primary` remained.

One ID outweighs any number of classes. That is why classes are used for styles: a rule with an ID is hard to override later.

With equal specificity the declaration that comes later wins.

## Inheritance

Nobody coloured `strong`, yet it is red: `color` is inherited from the `.sale` paragraph. The button font is `Arial` although `body` asks for `sans-serif`: form elements have their own browser styles, and those beat inheritance. That is why `button { font: inherit; }` is often written.

| Inherited | Not inherited |
|---|---|
| `color`, `font-*`, `line-height`, `text-align`, `visibility`, `cursor` | `margin`, `padding`, `border`, `background`, `width`, `display` |

The weight 700 of `strong` and the size 24px of `h2` came from the browser's own stylesheet. It is visible in DevTools on Elements → Styles marked `user agent stylesheet`; losing declarations are struck through there.

## When to use what

| Need | Fits | Does not fit |
|---|---|---|
| a component style | one class `.card` | an ID: cannot be overridden |
| a component variant | a second class `.button.primary` | `!important` |
| common text parameters | on `body` and inheritance | repeating in every rule |
| a one-off value from a script | the `style` attribute or a variable | a rule assembled as a string |

Alternatives to plain stylesheets are CSS Modules and libraries such as Tailwind; they change the naming, but the cascade underneath is the same. See [CSS architecture](../13-css-architecture/overview.en.md).

## Try it yourself

<details>
<summary>Swap the <code>.button</code> and <code>.button.primary</code> rules.</summary>

Nothing changes: specificity decides, not order.

</details>

<details>
<summary>Replace <code>#checkout .button</code> with <code>.checkout .button</code> (and <code>id</code> with <code>class</code>) and put the rule above <code>.button.primary</code>.</summary>

Specificity becomes equal (0-2-0), the later rule wins — "Pay" turns green.

</details>

<details>
<summary>Add <code>button { font: inherit; }</code>.</summary>

Buttons take the page font: an author declaration beats the browser style.

</details>

## Beginner mistakes

- ❌ Curing everything with `!important`.
- ❌ Styling by ID.
- ❌ Writing long chains `body main .card div p` — they are hard to override.
- ❌ Expecting `border` to be inherited.

## Summary

- Selection runs for each property separately.
- Specificity is compared before order.
- Some properties are inherited, the rest take the initial value.
- DevTools shows the winner and the struck-through losers.

**Next:** colours are chosen, but why blocks take exactly this much space is [module 04](../04-box-model-and-flow/overview.en.md). Layers and variables are in [advanced theory](advanced.en.md).

## Related materials

- [How a page works](../01-how-a-page-works/overview.en.md)

## Sources

- [CSS Cascading and Inheritance](https://www.w3.org/TR/css-cascade-5/)
- [Selectors Level 4: specificity](https://www.w3.org/TR/selectors-4/#specificity-rules)
- [MDN: Cascade, specificity, inheritance](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Handling_conflicts)
