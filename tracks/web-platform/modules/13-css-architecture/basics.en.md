---
title: "CSS architecture: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# CSS architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-css-cascade-and-selectors/overview.en.md), [module 05](../05-flexbox-and-grid/overview.en.md) · **Time:** ~2 h

## What this module is about

Six months in, the Tea Shop has three thousand lines of styles. Fixing a button on the order page breaks a button in the catalog, deleting rules is scary, there are seven shades of green. This is not a syntax error but a lack of rules about who may change what.

By the end you can arrange styles in layers, name classes so that they do not clash, move values into tokens and make a theme.

## The model: floors of a building

Lower floors set the basis, upper ones refine. A rule from a higher floor is always stronger, and there is no need to argue by specificity.

```mermaid
flowchart BT
  R["reset"] --> T["tokens"]
  T --> B["base: elements"]
  B --> C["components"]
  C --> U["utilities"]
```

| Layer | What is inside |
|---|---|
| reset | evening out browser styles |
| tokens | variables: colours, spacing, fonts |
| base | the look of plain elements |
| components | card, button, form |
| utilities | point corrections |

## Key concepts

**Global scope** means that a file has no rules "of its own" in CSS: a selector from any file applies to the whole page. So two developers who independently named a class `.title` affect each other.

**Specificity** ([module 03](../03-css-cascade-and-selectors/overview.en.md)) is the weight of a selector: an ID is heavier than a class, a class heavier than a tag. When rules compete by weight, each next one has to be heavier than the previous, and the race ends in `!important`.

**A cascade layer** (`@layer`) is a named group of rules. The browser compares layers first and specificity only within one layer. The first line with the list of layers fixes their order, and where a rule is declared afterwards no longer matters.

**A component** is a self-contained part of an interface that is reused: a card, a button, a search field. A component has its own styles and the expectation that they do not depend on the page it landed on.

**A CSS variable** (custom property) starts with two hyphens and is read with `var()`. Unlike a preprocessor variable it lives in the browser: it is inherited down the tree, changed by an attribute or a media query and visible to script. This is what allows switching a theme without rebuilding.

## Names: BEM

BEM (Block, Element, Modifier) is a naming convention:

| Part | Example | Meaning |
|---|---|---|
| block | `card` | a self-contained component |
| element | `card__title` | a part of the block |
| modifier | `card--featured` | a variant |

Every rule is one class: specificity is even, and the name shows where to look.

## Tokens and themes

A design token is a named value. Tokens are either basic ("green 700") or semantic ("accent colour"). Components use semantic ones.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  @layer reset, tokens, base, components, utilities;
  @layer tokens {
    :root { --color-green-700: rgb(0, 100, 0); --color-green-300: rgb(144, 238, 144);
            --color-accent: var(--color-green-700); --space-2: 8px; }
    [data-theme="dark"] { --color-accent: var(--color-green-300); }
  }
  @layer components {
    .card { padding: var(--space-2); }
    .card__title { color: var(--color-accent); margin: 0; }
    .card--featured { border: 2px solid var(--color-accent); }
    @scope (.promo) to (.card) { p { color: rgb(178, 34, 34); } }
  }
  @layer utilities { .u-mt-0 { margin-top: 0; } }
</style>
<article class="card card--featured"><h2 class="card__title">Green tea</h2></article>
<div data-theme="dark"><article class="card"><h2 class="card__title">Black tea</h2></article></div>
<section class="promo"><p id="in">promo text</p><article class="card"><p id="out">card text</p></article></section>
<script>
const c = (s, p) => getComputedStyle(document.querySelector(s))[p];
console.log('light title: ' + c('.card__title', 'color'));
console.log('dark title: ' + c('[data-theme] .card__title', 'color'));
console.log('featured border: ' + c('.card--featured', 'borderTopColor'));
console.log('scope: promo p ' + c('#in', 'color') + ', card p ' + c('#out', 'color'));
document.documentElement.dataset.theme = 'dark';
console.log('after switching root theme: ' + c('.card__title', 'color'));
</script>
```

```text
light title: rgb(0, 100, 0)
dark title: rgb(144, 238, 144)
featured border: rgb(0, 100, 0)
scope: promo p rgb(178, 34, 34), card p rgb(0, 0, 0)
after switching root theme: rgb(144, 238, 144)
```

Reading it:

- The heading takes its colour from a token, not from a number.
- The `data-theme` attribute overrides one token for a subtree: the same component in a dark theme without new rules.
- Switching the attribute on the root changes the theme of the whole page.
- `@scope (.promo) to (.card)` applies inside `.promo` but not inside nested cards.

## Where rules should live

A component is responsible for its look, not its position: outer spacing is set by the parent (for example `gap`). Then a card works the same in the catalog and in the cart.

## Approaches

| Approach | How it limits | Price |
|---|---|---|
| BEM + layers | agreement | discipline |
| CSS Modules | the bundler makes names unique | a build is needed |
| utility classes (Tailwind) | styles are not written again | long class lists |
| CSS-in-JS | styles next to the component | a dependency, sometimes a runtime cost |
| Shadow DOM | real isolation | theming is harder |

## When to use what

A static site — layers and BEM. A framework application — CSS Modules or what the project uses. A widget for other people's sites — [Shadow DOM](../18-web-components/overview.en.md). Mixing three approaches in one project is the worst option.

## Try it yourself

<details>
<summary>Add <code>.card__title { color: black }</code> to the <code>base</code> layer.</summary>

Nothing changes: the <code>components</code> layer is stronger.

</details>

<details>
<summary>Move the same rule outside the layers.</summary>

Headings turn black: unlayered styles beat any layers.

</details>

<details>
<summary>Set the <code>--color-accent</code> token on one card.</summary>

Only it changes colour: variables are inherited over the subtree.

</details>

## Beginner mistakes

- ❌ Selectors by structure `.page div > div h2`.
- ❌ Colours and spacing as numbers in every component.
- ❌ `!important` to beat your own styles.
- ❌ A component that sets its own outer margins.

## Summary

- Layers settle priority, names scope, tokens values.
- A theme changes tokens, not components.
- One approach per project.

**Next:** part 2 is done. How to know whether all this is fast for the user — [module 14](../14-web-vitals/overview.en.md). Style build tools are in [advanced theory](advanced.en.md).

## Related materials

- [Responsive design](../06-responsive-design/overview.en.md)

## Sources

- [MDN: Organizing your CSS](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Organizing)
- [BEM: Naming convention](https://getbem.com/naming/)
- [MDN: @scope](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@scope)
