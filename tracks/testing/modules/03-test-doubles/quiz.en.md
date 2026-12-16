---
title: "Quiz: test doubles"
lang: en
track: testing
kind: module
doc: quiz
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
status: draft
updated: 2026-12-16
---

# Quiz: test doubles

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a stub?

- A) A real database
- B) An empty test
- C) A double with canned answers
- D) A double that verifies calls

<details><summary>Answer</summary>

**C.** It is used to control the input.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 An in-memory database instead of the real one is?

- A) A dummy
- B) A mock
- C) A spy
- D) A fake

<details><summary>Answer</summary>

**D.** A working simplified implementation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How does the code get its dependencies in the example?

- A) As parameters
- B) From global variables
- C) By `import` inside the function
- D) From a file

<details><summary>Answer</summary>

**A.** So they are easy to replace.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a spy do?

- A) Deletes data
- B) Records calls
- C) Raises exceptions
- D) Speeds up code

<details><summary>Answer</summary>

**B.** It is checked after the action.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `create_autospec` give?

- A) A parallel run
- B) Coverage
- C) An error for a missing method
- D) Real calls

<details><summary>Answer</summary>

**C.** Signatures come from the real object.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why did `test_brittle` fail?

- A) The mail was not sent
- B) There is no order
- C) An import error
- D) It checked a keyword argument

<details><summary>Answer</summary>

**D.** The call was positional.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is better to check?

- A) Observable behaviour
- B) Every internal call
- C) The order of code lines
- D) Variable names

<details><summary>Answer</summary>

**A.** Then refactoring does not break tests.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to set an exception in a `Mock`?

- A) `assert_called`
- B) `side_effect`
- C) `return_value`
- D) `call_args`

<details><summary>Answer</summary>

**B.** `return_value` would return the exception object.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What to patch after `from smtp import send` in `orders`?

- A) `send`
- B) Nothing can be
- C) `orders.send`
- D) `smtp.send`

<details><summary>Answer</summary>

**C.** The name is already copied into `orders`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why cannot NSubstitute replace an ordinary class method?

- A) The licence forbids it
- B) The method is always private
- C) Python is needed
- D) A proxy overrides only virtual and interface members

<details><summary>Answer</summary>

**D.** A limit of dynamic proxies.
→ [Expert](expert.en.md)

</details>
