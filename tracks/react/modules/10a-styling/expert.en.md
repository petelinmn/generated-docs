---
title: "Styling components: expert"
lang: en
track: react
kind: module
doc: expert
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Styling components: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`className` is written to the `class` attribute as one string. For `style`, on update React compares the old and new object key by key and changes only the differing properties; removed properties are cleared. Do not mutate the object: React compares with the previous one.

## Styles and metadata in React 19

React 19 can hoist `<style>` and `<link rel="stylesheet">` out of components if they have `precedence`:

```tsx
function Badge() {
  return (
    <>
      <style href="badge" precedence="default">{'.badge { color: green }'}</style>
      <span className="badge">new</span>
    </>
  );
}
renderToStaticMarkup(<div><Badge /><Badge /></div>);
```

```text
<style data-precedence="default" data-href="badge">.badge { color: green }</style><div><span class="badge">new</span><span class="badge">new</span></div>
```

Two `Badge`s produced one `<style>`: duplicates are removed by `href`. `precedence` sets the order of groups. Without these attributes `<style>` stays where it is written.

## Reference

| Means | Notes |
|---|---|
| `className` | a string |
| `style` | camelCase object; number → `px`, except unitless |
| vendor prefixes | `WebkitLineClamp` → `-webkit-line-clamp` |
| `--name` | passed without `px` |
| `*.module.css` | object of names; Vite and frameworks |
| `<style href precedence>` | hoisting and deduplication |
| `<link rel="stylesheet" precedence>` | React waits for it before revealing Suspense content |
| `useInsertionEffect` | only for authors of CSS-in-JS libraries |

## Gotchas

### A number in a custom property

`'--gap': 8` produces `--gap:8`. `margin: var(--gap)` with that value is invalid, and the margin disappears without an error.

### Class order in the attribute does not matter

`className="red blue"` and `"blue red"` look the same: with equal specificity the rule declared later in CSS wins. So a parent's `className` does not guarantee an override.

### Order of CSS files

The order of rules from different modules follows the order of imports in the build graph. Do not base overrides on it; use [`@layer`](https://developer.mozilla.org/en-US/docs/Web/CSS/@layer).

## Code review example

Bad code:

```tsx
function Price({ sale }: { sale: boolean }) {
  return <p style={{ color: sale ? 'red' : 'black', fontSize: '18' }} className={`price ${sale && 'sale'}`}>7.50</p>;
}
```

Comments:

1. `fontSize: '18'` as a string: without a unit the value is invalid.
2. `price false` in the attribute when `sale={false}`.
3. Colours in `style` cannot be overridden by a theme.

Fixed:

```tsx
function Price({ sale }: { sale: boolean }) {
  return <p className={sale ? 'price price--sale' : 'price'}>7.50</p>;
}
```

```text
<p class="price">7.50</p>
```

## Code review checklist

- [ ] No `false`/`undefined` in `className`.
- [ ] `style` is used only for dynamic values.
- [ ] The component accepts and appends an outer `className`.
- [ ] Colours and spacing come from tokens.
- [ ] Utility classes are not glued from parts.
- [ ] State already expressed by an attribute is not duplicated with a class.

## Trade-offs and alternatives

CSS Modules are simple but give no shared scale of values. The utility approach gives a scale and small CSS, but the markup is noisy. CSS-in-JS ties styles to props but pays with work in the browser.

## Interview questions

**1. Why `className` and not `class`?**

<details><summary>Answer</summary>

The name follows the DOM property `className`; `class` is a reserved word in JavaScript.

</details>

**2. What does `style={{ zIndex: 10, width: 10 }}` produce?**

<details><summary>Answer</summary>

`z-index:10;width:10px`.

</details>

**3. Why is `style` bad for all the design?**

<details><summary>Answer</summary>

No pseudo-classes or media queries, no reuse, high specificity.

</details>

**4. How do CSS Modules isolate styles?**

<details><summary>Answer</summary>

They rename classes at build time and expose the mapping as an object. Tag selectors inside a module stay global.

</details>

**5. How do you switch a theme without re-rendering?**

<details><summary>Answer</summary>

With CSS custom properties and an attribute on the root.

</details>

**6. Why does `'text-' + color` break Tailwind?**

<details><summary>Answer</summary>

Classes are looked up in the sources as whole words.

</details>

**7. What does `precedence` do?**

<details><summary>Answer</summary>

It lets React hoist the style, deduplicate by `href` and order the groups.

</details>

**8. How do you let a parent change a component's margins?**

<details><summary>Answer</summary>

Accept `className` and append it to your own, or wrap the component in a layout container.

</details>

**9. When is `useInsertionEffect` needed?**

<details><summary>Answer</summary>

For libraries that insert styles at run time, so the rules appear before layout effects.

</details>

**10. Why does class order in `className` not set priority?**

<details><summary>Answer</summary>

The cascade looks at specificity and rule order in CSS, not in the attribute.

</details>

## Cheat sheet

- Classes for looks, `style` for numbers from data.
- CSS Modules by default.
- Themes on `--properties`.

## Related materials

- [Render performance](../11-performance/expert.en.md)

## Sources

- [react.dev: style](https://react.dev/reference/react-dom/components/style)
- [react.dev: link](https://react.dev/reference/react-dom/components/link)
- [react.dev: useInsertionEffect](https://react.dev/reference/react/useInsertionEffect)
