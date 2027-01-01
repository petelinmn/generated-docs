---
title: "Quiz: 12 · Reactivity internals"
lang: en
track: vue
kind: module
doc: quiz
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 12 · Reactivity internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does an effect subscribe to a property?

- A) when the property is declared
- B) when it reads it during a run
- C) on a write
- D) on import

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does `ref` have the property `value`?

- A) for beauty
- B) reads and writes of a variable cannot be intercepted, those of a property can
- C) it is faster
- D) for TypeScript

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `watchEffect(() => open.value ? text.value : '')`, `open` is false. Does a change of `text` run the effect?

- A) yes
- B) no
- C) once
- D) only with `deep`

<details>
<summary>Answer</summary>


**B.** `text` was not read. → [Basics](basics.en.md)


</details>

## 4. 🟢 2 was written to `ref(2)`. What happens?

- A) the page is updated
- B) nothing
- C) an error
- D) `watch` works

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why does `const { price } = reactive({ price: 5 })` not update?

<details>
<summary>Answer</summary>


The property was read once, `price` is an ordinary number. → [Basics](basics.en.md)


</details>

## 6. 🟡 `count` was changed three times in a row. How many times does an ordinary `watch` work?

- A) three
- B) one
- C) zero
- D) it depends on the type

<details>
<summary>Answer</summary>


**B.** If the final value differs from the initial one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A list has to be scrolled to a new item. Which `flush`?

- A) `pre`
- B) `post`
- C) `sync`
- D) any

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A `computed` was recomputed, but the result is the same. Are its subscribers run?

- A) yes
- B) no
- C) only the template
- D) only `watch`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A list of 200,000 rows is updated as a whole once a minute. What to choose?

<details>
<summary>Answer</summary>


`shallowRef`: without a wrapper and a subscription to every field. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What do `reactive(obj) === obj` and `reactive(obj) === reactive(obj)` print?

- A) `true`, `true`
- B) `false`, `true`
- C) `false`, `false`
- D) `true`, `false`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `reactive({ at: new Date() })`, then `state.at.setHours(0)`. Is the page updated?

<details>
<summary>Answer</summary>


No: a `Date` is not wrapped. Write a new date. → [Expert](expert.en.md)


</details>

## 12. 🔴 A `watch` was created inside `setTimeout`. Does it stop together with the component?

<details>
<summary>Answer</summary>


No: it is outside the scope of the component. Keep the stopping function and call it in `onUnmounted`. → [Expert](expert.en.md)


</details>
