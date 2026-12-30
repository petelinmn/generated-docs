---
title: "Cascade and selectors: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Cascade and selectors: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Layers, variables and newer selectors

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Layers</title>
  <style>
    @layer reset, components, utilities;

    @layer components {
      #cart .total { color: rgb(0, 0, 139); }
      .badge { color: rgb(128, 0, 128) !important; }
    }
    @layer utilities {
      .text-red { color: rgb(178, 34, 34); }
      .badge { color: rgb(255, 140, 0) !important; }
    }
    .note { color: rgb(105, 105, 105); }
    @layer utilities { .note { color: rgb(0, 128, 128); } }

    :root { --accent: rgb(0, 100, 0); --gap: 8px; }
    .promo { --accent: rgb(178, 34, 34); }
    .link { color: var(--accent); margin-left: var(--missing, 4px); }
    .broken { color: rgb(0, 0, 139); }
    .broken { color: var(--gap); }

    .card:has(img) { border: 2px solid; }
    .card { & h3 { font-size: 20px; } }

    :is(#none, .item) a { color: rgb(0, 0, 139); }
    .item a.more { color: rgb(178, 34, 34); }
    :where(#list) a { text-decoration: none; }
    a { text-decoration: underline; }
  </style>
</head>
<body>
  <div id="cart"><span class="total text-red">total</span></div>
  <span class="badge">badge</span>
  <span class="note">note</span>
  <a class="link">link</a>
  <div class="promo"><a class="link">promo link</a></div>
  <div><p class="broken">broken</p></div>
  <article class="card"><h3>with image</h3><img alt=""></article>
  <article class="card"><h3>without image</h3></article>
  <ul id="list"><li class="item"><a class="more" href="#">more</a></li></ul>
</body>
</html>
```

```js
const show = (selector, ...props) => document.querySelectorAll(selector).forEach(el => {
  const style = getComputedStyle(el);
  console.log(`${selector} "${el.textContent.trim()}": ` + props.map(p => `${p}=${style.getPropertyValue(p)}`).join(', '));
});
show('.total', 'color');
show('.badge', 'color');
show('.note', 'color');
show('.link', 'color', 'margin-left');
show('.broken', 'color');
show('.card', 'border-top-width');
show('h3', 'font-size');
show('.more', 'color', 'text-decoration-line');
```

```text
.total "total": color=rgb(178, 34, 34)
.badge "badge": color=rgb(128, 0, 128)
.note "note": color=rgb(105, 105, 105)
.link "link": color=rgb(0, 100, 0), margin-left=4px
.link "promo link": color=rgb(178, 34, 34), margin-left=4px
.broken "broken": color=rgb(0, 0, 0)
.card "with image": border-top-width=2px
.card "without image": border-top-width=0px
h3 "with image": font-size=20px
h3 "without image": font-size=20px
.more "more": color=rgb(0, 0, 139), text-decoration-line=underline
```

## Cascade layers

`@layer reset, components, utilities;` declares the order: a later layer beats an earlier one regardless of specificity.

- `total`: a class from `utilities` beat `#cart .total` from `components`.
- `badge`: among `!important` declarations the layer order is reversed — the earlier layer won.
- `note`: a normal declaration outside layers beats any normal one inside layers.

Layers are convenient to keep a third-party library's styles below your own without a specificity race.

## Custom properties

`--accent` is inherited and read with `var()`. The `.promo` block overrode the value for its subtree. The second argument of `var(--missing, 4px)` is a fallback.

The `broken` line is black: `color: var(--gap)` passed the selection and displaced the blue, and after substituting `8px` turned out invalid. The value becomes as if the property were not set — for `color` that is the inherited one.

## Selectors

- `:has(img)` picks a parent by its content.
- `& h3` inside a block is nesting.
- `:is()` and `:not()` take the specificity of the strongest argument: `:is(#none, .item) a` weighs 1-0-1 and beats `.item a.more` (0-2-1), although only `.item` matched.
- `:where()` has zero specificity: `:where(#list) a` (0-0-1) lost to the later `a`.

## Best practices

- Declare layers at the start of the main file.
- Keep specificity low: one class, `:where()` in base styles.
- Theme values go into variables.

## Common mistakes

- ❌ Expecting the `var()` fallback to work when the variable is set but of the wrong type.
- ❌ Leaving library styles outside layers and moving your own into one: yours lose.

## Related materials

- [CSS architecture](../13-css-architecture/overview.en.md)

## Sources

- [MDN: @layer](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@layer)
- [MDN: Using CSS custom properties](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Cascading_variables/Using_custom_properties)
- [MDN: :has()](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Selectors/:has)
