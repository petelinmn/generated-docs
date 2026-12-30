---
title: "Accessibility in React: basics"
lang: en
track: react
kind: module
doc: basics
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Accessibility in React: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [forms](../05-forms/basics.en.md), [refs](../07-refs-and-dom/basics.en.md) · **Time:** ~1.5 h

## What this module is about

An interface that is comfortable with a mouse can be completely closed to a person with a keyboard or a screen reader. By the end you can choose elements by meaning, label fields and check the result. The example is the store's form and cart.

## Preparation

The Vite project from [the styling module](../10a-styling/basics.en.md). For checks: `npm i -D vitest jsdom @testing-library/react @testing-library/dom`. Screen reader: Narrator on Windows (`Win+Ctrl+Enter`), VoiceOver on macOS.

## The model: two readers of one page

From the DOM the browser builds not only a picture but also an accessibility tree: every node has a role ("button"), a name ("Remove") and a state. A screen reader reads this tree, not pixels.

```mermaid
flowchart LR
  J["JSX"] --> D["DOM"]
  D --> V["pixels: sighted user"]
  D --> T["accessibility tree: screen reader, voice control"]
```

## The right element

```tsx
function Bad() {
  return <div onClick={() => {}}>Add to cart</div>;
}
render(<Bad />);
console.log('buttons: ' + screen.queryAllByRole('button').length);
```

```text
buttons: 0
```

For the accessibility tree this is just text: you cannot Tab to it or press Enter. `<button type="button">` gets a role, focus and keyboard activation without a line of code.

## The element's name

A button with only an icon has no meaningful name. `aria-label` provides one:

```tsx
render(<button aria-label="Close">✕ window</button>);
console.log('names: ' + screen.queryAllByRole('button', { name: 'Close' }).length);
```

```text
names: 1
```

`aria-label` replaces the visible text entirely. If text is visible, the name should contain it, otherwise voice control "click …" will not work.

## Field label and error

```tsx
function Field({ label, error }: { label: string; error?: string }) {
  const id = useId();
  const errorId = `${id}-error`;
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-invalid={error ? true : undefined} aria-describedby={error ? errorId : undefined} />
      {error && <p id={errorId}>{error}</p>}
    </div>
  );
}
renderToStaticMarkup(<><Field label="Email" error="Enter an email" /><Field label="City" /></>);
```

```text
<div><label for="_R_1_">Email</label><input id="_R_1_" aria-invalid="true" aria-describedby="_R_1_-error"/><p id="_R_1_-error">Enter an email</p></div><div><label for="_R_2_">City</label><input id="_R_2_"/></div>
```

Walkthrough: `useId` gave each field its own identifier; `htmlFor` became the `for` attribute; attributes with `undefined` did not reach the markup. A test finds the field the way a screen reader announces it:

```tsx
render(<Field label="Email" error="Enter an email" />);
const input = screen.getByRole('textbox', { name: 'Email', description: 'Enter an email' });
console.log('found textbox, invalid=' + input.getAttribute('aria-invalid'));
```

```text
found textbox, invalid=true
```

## When to use

| Task | Fits | Instead of |
|---|---|---|
| An action on the page | `<button>` | `<div onClick>` |
| Going to an address | `<a href>` | `<button>` with `navigate` |
| Field label | `<label htmlFor>` | `placeholder` |
| Modal window | `<dialog>` + `showModal()` | a hand-made overlay |
| Menu, combobox, tabs | a library (React Aria, Radix) | your own from scratch |

## Try it yourself

<details>
<summary>Remove <code>htmlFor</code>. What happens?</summary>

The label stays visible, but the field has no name, and clicking the label does not focus the field.

</details>

<details>
<summary>Replace <code>useId</code> with the string <code>"email"</code> and render two fields.</summary>

Two identical `id`s: both labels point to the first field.

</details>

## Beginner mistakes

- ❌ `placeholder` instead of a label → ✅ `<label>`.
- ❌ `tabIndex={5}` → ✅ the order of elements in the markup; only `0` and `-1`.
- ❌ `outline: none` without a replacement → ✅ a visible `:focus-visible` style.

## Summary

- An element chosen by meaning solves most tasks.
- Every control must have a name.
- `useId` links a field, its label and its error.

**Next:** where focus goes when an element disappears — in [advanced theory](advanced.en.md).

## Related materials

- [Forms](../05-forms/basics.en.md)

## Sources

- [react.dev: useId](https://react.dev/reference/react/useId)
- [WAI-ARIA APG: Names and descriptions](https://www.w3.org/WAI/ARIA/apg/practices/names-and-descriptions/)
- [Testing Library: ByRole](https://testing-library.com/docs/queries/byrole)
