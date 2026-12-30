---
title: "Exercises: Styling components"
lang: en
track: react
kind: module
doc: exercises
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Exercises: Styling components

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 The cx function

**Task:** write `cx` that joins only non-empty strings.

**Expected result:** `cx('a', false, undefined, 'b')` → `'a b'`.

<details><summary>Hint</summary>

`filter(Boolean)`.

</details>

<details><summary>Solution</summary>

```ts
const cx = (...names: (string | false | undefined)[]) => names.filter(Boolean).join(' ');
```

`filter(Boolean)` removes every falsy value.

</details>

## 2. 🟡 A button with variants

**Task:** a `Button` component with `tone: 'primary' | 'danger'` that accepts all button attributes and an outer `className`.

**Expected result:** `<Button tone="danger" type="submit" className="wide">` gives a button with three classes and `type="submit"`.

<details><summary>Hint</summary>

`React.ComponentProps<'button'>` and `Record<Tone, string>`.

</details>

<details><summary>Solution</summary>

```tsx
type Tone = 'primary' | 'danger';
const toneClass: Record<Tone, string> = { primary: 'btn--primary', danger: 'btn--danger' };

function Button({ tone = 'primary', className, ...rest }: { tone?: Tone } & React.ComponentProps<'button'>) {
  return <button {...rest} className={['btn', toneClass[tone], className].filter(Boolean).join(' ')} />;
}
```

`rest` keeps the behaviour of an ordinary button, and `tone` does not leak into the DOM.

</details>

## 3. 🔴 A theme without re-rendering

**Task:** a light/dark theme switch that does not update React state.

**Expected result:** a click changes `data-theme` on `<html>`, colours come from properties.

<details><summary>Hint</summary>

`document.documentElement.dataset.theme`.

</details>

<details><summary>Solution</summary>

```tsx
function ThemeToggle() {
  return (
    <button
      type="button"
      onClick={() => {
        const root = document.documentElement;
        root.dataset.theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
      }}
    >
      Toggle theme
    </button>
  );
}
```

The handler changes the DOM outside the React tree, so there is no re-render. If components have to read the theme, you need state.

</details>
