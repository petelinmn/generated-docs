---
title: "Accessibility in React"
lang: en
track: react
kind: module
doc: overview
slug: 10b-accessibility
part: 2
levels: [1, 2, 3, 4]
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Accessibility in React

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Accessibility (a11y) is being able to use an interface with a keyboard, with a screen reader, and with visual or motor differences. React outputs ordinary HTML, so most of the work is choosing the right elements. What is specific to a React application is what happens without a page reload: focus and messages about changes.

## Key ideas

- Real `<button>`, `<a>`, `<label>` give keyboard support and roles for free.
- `aria-*` attributes keep the hyphen, `htmlFor` replaces `for`.
- `useId` links a field with its label and error without collisions.
- When the focused element disappears, focus has to be moved.
- Changes without a reload are announced through a live region.
- Tests by role and name check accessibility along the way.

## Minimal example

```tsx
function Field({ label, error }: { label: string; error?: string }) {
  const id = useId();
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-invalid={error ? true : undefined} aria-describedby={error ? `${id}-error` : undefined} />
      {error && <p id={`${id}-error`}>{error}</p>}
    </div>
  );
}
```

## When to use and when not

- ✅ Always: it is a property of the interface, not a separate feature.
- ✅ Complex widgets (menu, combobox) from a proven library.
- ❌ ARIA on a `<div>` instead of a ready element.
- ❌ Treating an automated check as enough: keyboard and screen reader are tested by hand.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | semantics, field labels, `useId` |
| [2. Advanced](advanced.en.md) | focus, live regions, tests by role |
| [3. Expert](expert.en.md) | reference, widgets, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn react 10b-accessibility level 5` |
| 6. Tests | not generated yet — `/learn react 10b-accessibility level 6` |

## Related materials

- Prerequisites: [05 · Forms](../05-forms/overview.en.md), [07 · Refs and the DOM](../07-refs-and-dom/overview.en.md), [10 · Testing](../10-testing/overview.en.md)
- Next: [performance](../11-performance/overview.en.md)
