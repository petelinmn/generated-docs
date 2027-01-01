---
title: "Quiz: 03 · Templates"
lang: en
track: vue
kind: module
doc: quiz
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Templates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which key to choose for a list of products?

- A) the row number
- B) `product.id`
- C) `Math.random()`
- D) no key is needed

<details>
<summary>Answer</summary>


**B.** The identifier does not change on sorting and insertion. → [Basics](basics.en.md)


</details>

## 2. 🟢 What remains on the page with `v-if="false"`?

- A) a hidden element
- B) there is no element
- C) an empty element
- D) an element with `hidden`

<details>
<summary>Answer</summary>


**B.** A is about `v-show`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why `@submit.prevent`?

- A) so that the form is not sent twice
- B) so that the browser does not reload the page
- C) to check the fields
- D) to clear the form

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Which class does `<p class="a" :class="{ b: 1 > 2, c: true }">` get?

- A) `a b c`
- B) `c`
- C) `a c`
- D) `a`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Only products in stock have to be shown. Where is the filter?

<details>
<summary>Answer</summary>


In `computed`; `v-for` goes over the ready list. → [Basics](basics.en.md)


</details>

## 6. 🟡 A panel is opened and closed dozens of times, and there is a form with input inside. What to take?

- A) `v-if`
- B) `v-show`
- C) `v-once`
- D) `v-html`

<details>
<summary>Answer</summary>


**B.** Switching is cheap, and the input is kept. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A button inside a card must not call the handler of the card:

- A) `@click.prevent`
- B) `@click.stop`
- C) `@click.once`
- D) `@click.exact`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A visitor's review is shown through `v-html`. What is the danger?

- A) the styles do not apply
- B) the review may contain code that runs for others
- C) it is slow
- D) there is no danger

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When to write a directive and not a component?

<details>
<summary>Answer</summary>


When work with the element itself is needed (focus, a measurement, someone else's library) on different tags, without its own markup. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A client form is not cleared on moving to another client. A simple solution?

- A) `v-show`
- B) `:key="client.id"` on the form
- C) `v-memo`
- D) a page reload

<details>
<summary>Answer</summary>


**B.** A new key is a new element. → [Expert](expert.en.md)


</details>

## 11. 🔴 `<p v-if="count">{{ count }} items</p>` does not show zero. Why?

<details>
<summary>Answer</summary>


`0` is false. `v-if="count !== undefined"` or another explicit condition is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 A row with `v-memo="[row.id === selected]"` does not show the new price. Why?

<details>
<summary>Answer</summary>


The price is not in the list of dependencies, and Vue considers the row unchanged. → [Expert](expert.en.md)


</details>
