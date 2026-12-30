---
title: "CSS architecture: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# CSS architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Changing a large code base

1. Declare layers and put all old code into `legacy`.
2. Write new components in higher layers.
3. Move component by component, deleting old rules.

Old styles stop winning by specificity because their layer is lower.

## The catch with layers and `!important`

For `!important` the order is reversed: an `!important` from `legacy` beats everything above. Old `!important` have to be removed during the move.

## `@scope`

`@scope (root) to (limit)` limits selectors to a subtree with a "hole" and adds proximity as a criterion. It gives no isolation: inheritance and outer rules apply.

## Tool reference

| Task | Tool |
|---|---|
| rule checking | stylelint |
| processing and prefixes | PostCSS, Lightning CSS |
| unique names | CSS Modules |
| unused code | DevTools Coverage |

## Gotchas

- A variable with `var()` on `:root` is computed there: overriding the basic token below does not change the already computed semantic one.
- A style outside layers beats all layers.
- Layer order is set by the first declaration — keep it at the very start.
- Layers with the same name from different files merge.

## Trade-offs and alternatives

Global styles are small and easy to theme but need agreements; isolation protects but breeds repetition. The choice depends on the number of teams and the project's lifetime.

## Code review

Bad:

```css
#app .content div.card h2 { color: #2e7d32 !important; margin: 24px 0 0 17px; }
```

Comments: a structural selector with an ID; a number instead of a token; `!important`; outer margins inside a component.

Better:

```css
@layer components {
  .card__title { color: var(--color-accent); margin: 0; }
}
```

## Code review checklist

- Is it one class in the selector and in the right layer?
- Are tokens used?
- Does the component not set its own position?
- Are there no new `!important`?
- Does the dark theme work?

## Interview questions

**1. Why is CSS hard to scale?**

<details><summary>Answer</summary>

A global scope and specificity.

</details>

**2. What is BEM?**

<details><summary>Answer</summary>

Block, element, modifier in names.

</details>

**3. What is a design token?**

<details><summary>Answer</summary>

A named design value.

</details>

**4. How do CSS Modules differ from Shadow DOM?**

<details><summary>Answer</summary>

The first renames classes at build time, the second isolates in the browser.

</details>

**5. Advantages of the utility approach?**

<details><summary>Answer</summary>

Styles do not grow, values come from a scale.

</details>

**6. How to make a theme?**

<details><summary>Answer</summary>

Override tokens under an attribute or media query.

</details>

**7. How to migrate legacy?**

<details><summary>Answer</summary>

Put it in the lowest layer and move in parts.

</details>

**8. What is stronger: unlayered or layered?**

<details><summary>Answer</summary>

A normal unlayered one.

</details>

**9. Why should a component not set outer margins?**

<details><summary>Answer</summary>

Position depends on where it is used.

</details>

**10. What does `@scope` do?**

<details><summary>Answer</summary>

Limits selectors to a subtree.

</details>

**11. How to avoid a theme flash?**

<details><summary>Answer</summary>

Set the theme before the first paint.

</details>

## Cheat sheet

- Layers → tokens → one class per rule.

## Related materials

- [Web components](../18-web-components/overview.en.md)

## Sources

- [MDN: @layer](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@layer)
- [Lightning CSS](https://lightningcss.dev/docs.html)
