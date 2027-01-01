---
title: "Quiz: 11 · Testing"
lang: en
track: vue
kind: module
doc: quiz
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 After `wrapper.get('button').trigger('click')` the text is the same. What is missing?

- A) `key`
- B) `await`
- C) `deep`
- D) `mount`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is better to check after buying?

- A) `wrapper.vm.count`
- B) the emitted event and the text
- C) the number of `render` calls
- D) the class name of the button

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does `emitted('buy')` equal `[[3]]` and not `3`?

- A) a library error
- B) the outer list is the emissions, the inner one is the data of each
- C) the number was turned into an array
- D) the event was sent twice

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How does `get` differ from `find`?

- A) in nothing
- B) `get` fails if there is no element
- C) `find` is faster
- D) `get` searches for components

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Does a test in jsdom show that a button went off the edge of the screen?

<details>
<summary>Answer</summary>


No: there is no layout there. A browser test is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to wait for the answer of a replaced `fetch`?

- A) `setTimeout(500)`
- B) `flushPromises()`
- C) `nextTick()` is always enough
- D) with nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The tests of a store pass one by one but fail together. What is the reason?

- A) a lack of memory
- B) a common Pinia instance
- C) there is no `await`
- D) the version of Vitest

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to check a delay of 300 ms?

- A) wait 300 ms
- B) with a fake clock
- C) reduce the delay in the code
- D) in no way

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is there a real router with an in-memory history in a page test?

<details>
<summary>Answer</summary>


Both the address pattern and passing the parameter to the props are checked, and no browser is needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A message is shown through `Teleport`, and `wrapper.find` does not see it. Why?

- A) it does not exist
- B) it is outside the wrapper, in `document.body`
- C) `shallowMount` is needed
- D) `Teleport` does not work in tests

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The coverage is 100%. May everything be considered checked?

<details>
<summary>Answer</summary>


No: the lines were executed, but there may be no checks. Break the code and see whether a test fails. → [Expert](expert.en.md)


</details>

## 12. 🔴 A test fails once in twenty runs. A repeat helps. What to do?

<details>
<summary>Answer</summary>


Look for the source: time, order, network, common state. A repeat hides an error, possibly in the application too. → [Expert](expert.en.md)


</details>
