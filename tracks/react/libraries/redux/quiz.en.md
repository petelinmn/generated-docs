---
title: "Quiz: Redux Toolkit"
lang: en
track: react
kind: library
doc: quiz
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: Redux Toolkit

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How is Redux state changed?

- A) By assignment from a component
- B) By dispatching an action
- C) Through `localStorage`
- D) By calling a selector

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Why is `state.push` allowed in an RTK reducer?

- A) Redux allows mutation
- B) It is an Immer draft
- C) React copies the array
- D) It is always a bug

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `todos.actions.added('x')` return?

<details><summary>Answer</summary>

`{"type":"todos/added","payload":"x"}`: slice name and reducer key. → [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug: `reset(state) { state = initial; }`

<details><summary>Answer</summary>

It reassigns a local variable; state does not change. Use `return initial`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What is wrong with `useSelector(s => s.todos.filter(...))`?

- A) A new array each time and wasted renders
- B) `filter` is forbidden
- C) It mutates state
- D) Nothing

<details><summary>Answer</summary>

**A.** Use `createSelector`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `await dispatch(load(-1))` with `rejectWithValue`

- A) Throws
- B) Returns a `rejected` action
- C) Returns `undefined`
- D) Hangs

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Two components call `usePostsQuery()`. How many requests?

- A) 2
- B) 1
- C) 0
- D) One per render

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What links a mutation to a refetch in RTK Query?

- A) Tags
- B) File names
- C) `setTimeout`
- D) `useEffect`

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 9. 🔴 `addOne` with an existing `id`

- A) Replaces
- B) Does nothing
- C) Merges
- D) Errors

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 10. 🔴 What happens to `tags: {a:1}` after `upsertOne` with `tags: {b:2}`?

<details><summary>Answer</summary>

`{b:2}`: the merge is shallow. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: what of an online shop's state belongs in Redux?

<details><summary>Key points of a good answer</summary>

- Cart and session: shared client state.
- Catalog and orders: server data, RTK Query.
- Form drafts and open menus: local.

→ [Expert](expert.en.md)

</details>
