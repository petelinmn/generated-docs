---
title: "Cascade and selectors: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Cascade and selectors: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The full cascade order

From weakest to strongest:

1. browser styles;
2. user styles;
3. author styles (layers in order, then unlayered);
4. animations;
5. author `!important` (unlayered, then layers in reverse order);
6. user `!important`;
7. browser `!important`;
8. transitions.

The `style` attribute is an author declaration with priority above any selector but below `!important` in stylesheets. In `@scope`, proximity to the scope root is added between specificity and order.

## Keywords

| Value | What it does |
|---|---|
| `initial` | the initial value from the specification (`inline` for `display`) |
| `inherit` | take from the parent even if the property is not inherited |
| `unset` | `inherit` for inherited properties, otherwise `initial` |
| `revert` | roll back to the styles of the previous origin (usually the browser) |
| `revert-layer` | roll back to the previous layer |

Checked: a `div` with `display: initial` becomes `inline`, with `revert` it is `block` again.

## Value stages

Declared → cascaded → specified → computed → used → actual. The computed value is inherited. Hence the difference:

```css
.a { font-size: 20px; line-height: 1.5; }    /* child with 40px font: 60px */
.b { font-size: 20px; line-height: 1.5em; }  /* child with 40px font: 30px */
```

A number is inherited as a multiplier, `em` as pixels already calculated.

## Invalid declarations

- An unknown property or value is dropped at parse time, and the previous declaration applies. Fallbacks rely on this.
- An unknown selector invalidates the whole list: `.ok2, :no-such-class` does not apply. Inside `:is()` and `:where()` an unknown argument is just skipped. Prefixed `::-webkit-…` does not break a list.
- `var()` is checked late, so there is no rollback to the previous declaration.
- `@property` gives a variable a type: with `--size: red` a property with syntax `<length>` takes its initial value.

## Gotchas

- A shorthand resets all parts: `background: none` after `background-color` removes the colour; `font:` returns `font-weight` to `normal`.
- A link colour is set by the browser stylesheet, so it is not inherited from the parent.
- An animation beats normal declarations but loses to `!important`.
- `[id="x"]` has the specificity of a class, not an ID.
- `.a.a` is a legal way to raise specificity.
- `em` in `padding` is counted from the element's own font size.

## Trade-offs and alternatives

Flat classes are predictable but verbose; layers settle priority declaratively; CSS Modules and Shadow DOM remove name clashes; utility classes move the choice into markup.

## Code review

Bad:

```css
#content div.card > div p span { color: #333 !important; }
.btn { background: green; }
.btn { background-color: blue; }
a { color: inherit; outline: none; }
```

Comments: the selector is tied to markup and `!important` blocks overriding; two rules about one thing; visible focus is removed.

Better:

```css
@layer base, components;
@layer base { :where(a) { color: inherit; } }
@layer components {
  .card-note { color: var(--text-muted, #333); }
  .btn { background-color: var(--btn-bg, green); }
}
```

## Code review checklist

- Is there `!important` without reason?
- Are there no ID selectors or long chains?
- Do shorthands not reset needed values?
- Do theme variables have fallbacks?
- Is visible focus kept?

## Interview questions

**1. How is specificity counted?**

<details><summary>Answer</summary>

Three numbers: IDs; classes, attributes, pseudo-classes; elements and pseudo-elements.

</details>

**2. What is stronger: 11 classes or one ID?**

<details><summary>Answer</summary>

The ID: digits do not carry over.

</details>

**3. What does `!important` change?**

<details><summary>Answer</summary>

Moves the declaration to a stronger group and reverses the layer order.

</details>

**4. `:is()` versus `:where()`?**

<details><summary>Answer</summary>

The first takes the specificity of the strongest argument, the second zero.

</details>

**5. `initial` versus `unset`?**

<details><summary>Answer</summary>

`unset` inherits for inherited properties.

</details>

**6. Why is a unitless `line-height` preferable?**

<details><summary>Answer</summary>

A child recalculates the height from its own font.

</details>

**7. What happens with an invalid value in `var()`?**

<details><summary>Answer</summary>

The property behaves as not set.

</details>

**8. Why layers?**

<details><summary>Answer</summary>

To set group priority independently of specificity.

</details>

**9. What can `:has()` do?**

<details><summary>Answer</summary>

Pick an element by what is inside or after it.

</details>

**10. Is `margin` inherited?**

<details><summary>Answer</summary>

No, but `inherit` can be written.

</details>

**11. What wins: `style=""` or `#id` in a stylesheet?**

<details><summary>Answer</summary>

`style`, unless the stylesheet has `!important`.

</details>

## Cheat sheet

- Layer → specificity → order.
- Low specificity is easy to override.
- Struck through in DevTools means it lost.

## Related materials

- [Web components](../18-web-components/overview.en.md)

## Sources

- [CSS Cascade 5: cascade sorting order](https://www.w3.org/TR/css-cascade-5/#cascade-sort)
- [CSS Custom Properties: invalid at computed-value time](https://www.w3.org/TR/css-variables-1/#invalid-variables)
