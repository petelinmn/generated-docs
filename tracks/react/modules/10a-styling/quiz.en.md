---
title: "Quiz: Styling components"
lang: en
track: react
kind: module
doc: quiz
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Quiz: Styling components

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you set a class in JSX?

- A) `class="card"`
- B) `className="card"`
- C) `css="card"`
- D) `style="card"`

<details><summary>Answer</summary>

**B.** The name follows the DOM property. `style` takes an object, React has no `css`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```tsx
renderToStaticMarkup(<div className={`card ${false && 'sale'}`} />);
```

<details><summary>Answer</summary>

```text
<div class="card false"></div>
```

`false && 'sale'` is `false`, and a template string turns it into text.

</details>

## 3. 🟢 What does importing a CSS Module give?

- A) A CSS string
- B) An object "class name → generated name"
- C) A component
- D) Nothing

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `style={{ lineHeight: 2, height: 2 }}` produce?

<details><summary>Answer</summary>

`line-height:2;height:2px`: `lineHeight` is a unitless property.

</details>

## 5. 🟡 Select all correct statements

- [ ] A) `'--gap': 8` becomes `--gap:8px`.
- [ ] B) An outer `className` should be appended to your own.
- [ ] C) The `aria-invalid` attribute can be used as a selector.
- [ ] D) The order of names in `className` sets priority.

<details><summary>Answer</summary>

**B, C.** A: no `px` is added to custom properties. D: CSS sets priority.

</details>

## 6. 🟡 How do you pass a percentage to CSS and keep a media query?

<details><summary>Key points of a good answer</summary>

- `style={{ '--progress': '40%' }}`;
- `width: var(--progress)` in CSS and an override in `@media`.

</details>

## 7. 🟡 Find the bug

```tsx
<button className={'bg-' + tone + '-600'}>Buy</button>
```

<details><summary>Answer</summary>

With Tailwind such classes do not end up in the CSS: use a table of full names.

</details>

## 8. 🟡 Is Context needed for a dark theme?

<details><summary>Key points of a good answer</summary>

- not for colours alone: custom properties are enough;
- yes if behaviour or the set of elements depends on the theme.

</details>

## 9. 🔴 How many `<style>` elements does `<div><Badge /><Badge /></div>` give if the style has `href="badge" precedence="default"`?

<details><summary>Answer</summary>

One: duplicates are removed by `href`, and the style is hoisted.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why did the margin disappear?

```tsx
<div style={{ '--gap': 8, margin: 'var(--gap)' } as React.CSSProperties} />
```

<details><summary>Answer</summary>

`--gap` is `8` without a unit, so `margin: 8` is invalid. Use `'--gap': '8px'`.

</details>
