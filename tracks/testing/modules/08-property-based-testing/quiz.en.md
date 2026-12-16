---
title: "Quiz: property-based testing"
lang: en
track: testing
kind: module
doc: quiz
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
status: draft
updated: 2026-12-16
---

# Quiz: property-based testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the library generate?

- A) Asserts
- B) Input data
- C) Function code
- D) Documentation

<details><summary>Answer</summary>

**B.** You write the property.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is shrinking?

- A) Reducing coverage
- B) Deleting tests
- C) Looking for a minimal counterexample
- D) Compressing code

<details><summary>Answer</summary>

**C.** The bug is easier to understand so.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 A property for `encode`/`decode`?

- A) `encode(x) == x`
- B) `len(x) > 0`
- C) `decode(x) == x`
- D) `decode(encode(x)) == x`

<details><summary>Answer</summary>

**D.** Reversibility.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 The Hypothesis decorator for inputs?

- A) `@given`
- B) `@fixture`
- C) `@patch`
- D) `@property`

<details><summary>Answer</summary>

**A.** Strategies are passed to it.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does comparing `Counter` check?

- A) Speed
- B) The same elements in the same quantities
- C) Order
- D) Types

<details><summary>Answer</summary>

**B.** Order is checked separately.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a stateful test generate?

- A) HTML
- B) Threads
- C) Sequences of actions
- D) Only numbers

<details><summary>Answer</summary>

**C.** Compared with a model.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `@example([])` do?

- A) Forbids an empty list
- B) Switches generation off
- C) Sets the seed
- D) Always checks this case

<details><summary>Answer</summary>

**D.** In addition to random ones.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is bad about frequent `assume`?

- A) Few examples pass, a health check
- B) Nothing
- C) It breaks coverage
- D) It switches shrinking off

<details><summary>Answer</summary>

**A.** Better build with a strategy.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where does Hypothesis keep failures?

- A) Nowhere
- B) `.hypothesis/`
- C) In the registry
- D) In `conftest.py`

<details><summary>Answer</summary>

**B.** And tries them first.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can `st.floats()` break an equality?

- A) There are no negatives
- B) Always integers
- C) `NaN != NaN`
- D) Floats are forbidden

<details><summary>Answer</summary>

**C.** Switch off `allow_nan`.
→ [Expert](expert.en.md)

</details>
