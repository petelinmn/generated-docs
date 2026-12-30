---
title: "Quiz: Accessibility in React"
lang: en
track: react
kind: module
doc: quiz
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Quiz: Accessibility in React

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you link a label and a field in JSX?

- A) `<label for>`
- B) `<label htmlFor>` and the field's `id`
- C) `placeholder`
- D) `name` on both

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```tsx
render(<div onClick={() => {}}>Add to cart</div>);
console.log(screen.queryAllByRole('button').length);
```

<details><summary>Answer</summary>

```text
0
```

A `div` has no button role.

</details>

## 3. 🟢 What does `aria-label` do on a button with text?

<details><summary>Answer</summary>

It replaces the visible text as the name.

</details>

## 4. 🟢 Find the bug: `<input placeholder="Email" />`

<details><summary>Answer</summary>

There is no label: `placeholder` disappears on typing and does not replace `<label>`.

</details>

## 5. 🟡 Where is focus after the focused button is removed?

<details><summary>Answer</summary>

On `body`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) A live region must be in the DOM in advance.
- [ ] B) `tabIndex={-1}` adds the element to the Tab order.
- [ ] C) `role="alert"` is announced urgently.
- [ ] D) `getByTestId` is the preferred query.

<details><summary>Answer</summary>

**A, C.** `-1` removes from the order; `getByTestId` is the last resort.

</details>

## 7. 🟡 How do you report that an item was removed?

<details><summary>Key points of a good answer</summary>

- a permanently mounted `role="status"`;
- changing its text;
- moving focus to a logical place.

</details>

## 8. 🟡 Why `useId` and not `id="email"`?

<details><summary>Answer</summary>

Two instances of the component would produce identical `id`s.

</details>

## 9. 🔴 What is roving tabindex?

<details><summary>Key points of a good answer</summary>

- one element with `tabIndex={0}`;
- arrows move focus;
- the widget takes one place in the Tab order.

</details>

## 10. 🔴 Can `useId` be used as a list row `key`?

<details><summary>Answer</summary>

No: a `key` must come from the data.
→ [Expert](expert.en.md)

</details>
