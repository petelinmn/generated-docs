---
title: "Accessibility in React: expert"
lang: en
track: react
kind: module
doc: expert
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Accessibility in React: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

React does not interfere with accessibility: `aria-*` and `data-*` attributes reach the DOM under their own names. `useId` builds the identifier from the component's position in the tree, so it matches on the server and the client during hydration.

## Reference

| What | In React |
|---|---|
| `for` | `htmlFor` |
| `tabindex` | `tabIndex` |
| `aria-*` | the same, with a hyphen |
| `autofocus` | `autoFocus` (React calls `focus()` on mount) |
| identifiers | `useId`, a shared prefix for related ones |
| modality | `<dialog>`, `showModal()` from an effect or handler |
| tab title | `<title>` in a component |

ARIA rules: prefer an HTML element; do not change its semantics without need; everything interactive works from the keyboard; do not hide focusable content; everything interactive has a name.

## Composite widgets

Tabs, menus and listboxes are driven by arrow keys: one element takes part in the Tab order. The technique is called roving tabindex: the active item has `tabIndex={0}`, the others `-1`, arrows change the active item and call `focus()`.

## Gotchas

### useId is not for keys

`useId` links attributes. A list `key` must come from the data.

### A conditional live region

`{message && <p role="status">{message}</p>}` mounts the region together with the text, so the announcement is unreliable.

### aria-label on a div

A screen reader usually does not read a name from `aria-label` on an element without a role. You need a role or a real element.

## Code review example

```tsx
function Product() {
  return (
    <div className="card" onClick={() => open()}>
      <img src="/tea.jpg" />
      <div onClick={() => add()}>Buy</div>
    </div>
  );
}
```

Comments: the image has no `alt`; clicks on `div`s are unavailable from the keyboard; nested handlers cause a double action.

```tsx
function Product() {
  return (
    <article className="card">
      <img src="/tea.jpg" alt="" />
      <h2><a href="/tea/green">Green tea</a></h2>
      <button type="button" onClick={() => add()}>Add green tea to cart</button>
    </article>
  );
}
```

## Code review checklist

- [ ] Actions are `button`s, navigation is `a`.
- [ ] Every field and button has a name.
- [ ] `id`s are not hard-coded strings in reusable components.
- [ ] Focus is not lost after removing or closing.
- [ ] An asynchronous result is announced.
- [ ] Tests query by role and name.

## Trade-offs and alternatives

Native elements are more reliable but harder to style. Headless libraries give behaviour without looks at the price of a dependency. Your own widget following the APG is the most expensive path.

## Interview questions

**1. Why is `<button>` better than `<div onClick>`?**

<details><summary>Answer</summary>

Role, focus, Enter and Space, `disabled`.

</details>

**2. Why `useId` and not a counter?**

<details><summary>Answer</summary>

It matches on server and client and does not depend on execution order.

</details>

**3. What is an accessible name?**

<details><summary>Answer</summary>

A node's name in the accessibility tree: from `aria-labelledby`, `aria-label`, a label or the content.

</details>

**4. When is `tabIndex={-1}` used?**

<details><summary>Answer</summary>

For focusing from code without joining the Tab order.

</details>

**5. `status` versus `alert`?**

<details><summary>Answer</summary>

A polite and an urgent announcement.

</details>

**6. What happens to focus when an element is removed?**

<details><summary>Answer</summary>

It goes to `body`.

</details>

**7. Will `getByRole('button')` find a clickable `div`?**

<details><summary>Answer</summary>

No.

</details>

**8. What does `showModal()` give?**

<details><summary>Answer</summary>

Modality: the rest of the page is inert, Escape closes.

</details>

**9. Does axe catch all problems?**

<details><summary>Answer</summary>

No: it cannot check the meaning of names or the focus order.

</details>

**10. How do you announce a route change?**

<details><summary>Answer</summary>

Change the document title and move focus to the page heading.

</details>

## Cheat sheet

- HTML first, ARIA second.
- Name, role, state.
- Focus and announcements are the application's job.

## Related materials

- [Testing](../10-testing/expert.en.md)

## Sources

- [ARIA in HTML](https://www.w3.org/TR/html-aria/)
- [APG: keyboard interface](https://www.w3.org/WAI/ARIA/apg/practices/keyboard-interface/)
- [react.dev: common props](https://react.dev/reference/react-dom/components/common)
