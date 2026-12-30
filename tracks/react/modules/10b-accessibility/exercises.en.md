---
title: "Exercises: Accessibility in React"
lang: en
track: react
kind: module
doc: exercises
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Exercises: Accessibility in React

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An icon button

**Task:** a "✕" button that a screen reader announces as "Remove green tea".

**Expected result:** `getByRole('button', { name: 'Remove green tea' })` finds it.

<details><summary>Hint</summary>

`aria-label`, and hide the glyph.

</details>

<details><summary>Solution</summary>

```tsx
<button type="button" aria-label="Remove green tea"><span aria-hidden="true">✕</span></button>
```

The name is set by the attribute, the decorative glyph is not read.

</details>

## 2. 🟡 A field with a hint

**Task:** a field with a label, a permanent hint and an error; a screen reader reads both descriptions.

**Expected result:** `aria-describedby` contains two `id`s.

<details><summary>Hint</summary>

`aria-describedby` takes a space-separated list.

</details>

<details><summary>Solution</summary>

```tsx
function Field({ label, hint, error }: { label: string; hint: string; error?: string }) {
  const id = useId();
  const describedBy = [`${id}-hint`, error && `${id}-error`].filter(Boolean).join(' ');
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-describedby={describedBy} aria-invalid={error ? true : undefined} />
      <p id={`${id}-hint`}>{hint}</p>
      {error && <p id={`${id}-error`}>{error}</p>}
    </div>
  );
}
```

Reference only elements that exist.

</details>

## 3. 🔴 Keyboard tabs

**Task:** a tab list where arrows switch tabs and Tab moves on.

**Expected result:** one tab has `tabIndex=0`.

<details><summary>Hint</summary>

An array of refs and an `onKeyDown` handler.

</details>

<details><summary>Solution</summary>

```tsx
function Tabs({ names }: { names: string[] }) {
  const [active, setActive] = useState(0);
  const tabs = useRef<(HTMLButtonElement | null)[]>([]);
  return (
    <div role="tablist" onKeyDown={(e) => {
      const step = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
      if (!step) return;
      const next = (active + step + names.length) % names.length;
      setActive(next);
      tabs.current[next]?.focus();
    }}>
      {names.map((name, i) => (
        <button key={name} type="button" role="tab" aria-selected={i === active} tabIndex={i === active ? 0 : -1}
          ref={(node) => { tabs.current[i] = node; }} onClick={() => setActive(i)}>
          {name}
        </button>
      ))}
    </div>
  );
}
```

The full tabs pattern also includes a `tabpanel` with `aria-controls`.

</details>
