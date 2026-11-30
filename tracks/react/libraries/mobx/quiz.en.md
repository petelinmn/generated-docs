---
title: "Quiz: MobX"
lang: en
track: react
kind: library
doc: quiz
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: MobX

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `observer` do?

- A) Makes a component react to the observables it reads
- B) Creates a store
- C) Replaces `useState` everywhere
- D) Dispatches an action

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does a getter become with `makeAutoObservable`?

- A) action
- B) computed
- C) observable
- D) nothing

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Two changes in one action run a reaction

- A) Twice
- B) Once
- C) Never
- D) Three times

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 A component without `observer` after a change

- A) Updates itself
- B) Shows the old value
- C) Crashes
- D) Unmounts

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟡 What is wrong?

```ts
const name = store.user.name;
autorun(() => console.log(name));
```

<details><summary>Answer</summary>

The value was read outside the reaction, so there is no dependency. Read `store.user.name` inside. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 After `await`, observables are changed

- A) As usual
- B) In `runInAction` (or use `flow`)
- C) Through `setState`
- D) Never

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 An unobserved computed read twice is calculated

- A) 0 times
- B) Once
- C) Twice
- D) Forever

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What runs only when an expression's result changes?

- A) `autorun`
- B) `reaction`
- C) `runInAction`
- D) `toJS`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 9. 🔴 How is the former `observable.ref` written in MobX 7?

- A) `observableRef`
- B) `observable.reference`
- C) `ref()`
- D) Unchanged

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>

## 10. 🔴 A property added after `makeAutoObservable` is

- A) Observable
- B) Not observable
- C) An error
- D) A computed

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: MobX or Redux for your project?

<details><summary>Key points of a good answer</summary>

- A domain model and derived values favour MobX.
- Explicit flow, a log and a large team favour Redux.
- Server data is a separate decision.

→ [Expert](expert.en.md)

</details>
