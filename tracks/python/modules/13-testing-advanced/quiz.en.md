---
title: "Quiz: Advanced testing"
lang: en
track: python
kind: module
doc: quiz
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Quiz: Advanced testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `m = Mock(return_value=3)`. What does `print(m(1), m.call_count)` print?

- A) `Mock 1`
- B) `3 1`
- C) `1 1`
- D) `3 0`

<details><summary>Answer</summary>

**B.** `return_value` is returned on any call.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `m = Mock(side_effect=[1, 2])`. What do `m(), m()` return?

- A) `1 1`
- B) `StopIteration`
- C) `1 2`
- D) `[1, 2] [1, 2]`

<details><summary>Answer</summary>

**C.** A list gives results in turn.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The module `notify` does `import smtplib`. What do you patch?

- A) `smtplib`
- B) `SMTP`
- C) `test_notify.SMTP`
- D) `notify.smtplib.SMTP`

<details><summary>Answer</summary>

**D.** Where the name is looked up.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is a fake?

- A) A simplified working implementation of a dependency
- B) A mock with `spec`
- C) A skipped test
- D) A test that always passes

<details><summary>Answer</summary>

**A.** For example, a dict instead of a DB.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does Hypothesis do when a test fails?

- A) Nothing special
- B) Shrinks the counterexample to a minimal one
- C) Repeats the test 100 times
- D) Skips the test

<details><summary>Answer</summary>

**B.** Shrinking.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `create_autospec(Cls, instance=True)` give?

- A) A mock without attributes
- B) A fake
- C) A mock with the real class's signatures
- D) A real object

<details><summary>Answer</summary>

**C.** Typos and wrong arguments are errors.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you check that an async method was awaited once?

- A) `assert_called_once()` on a `Mock`
- B) `await_count == 0`
- C) It is impossible
- D) `assert_awaited_once()` on an `AsyncMock`

<details><summary>Answer</summary>

**D.** A call without `await` does not count.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `assume(b != 0)` do in a Hypothesis test?

- A) Discards an unsuitable example
- B) Checks the condition like `assert`
- C) Sets an example
- D) Changes the strategy

<details><summary>Answer</summary>

**A.** The example counts as neither a pass nor a failure.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you organize a test that needs PostgreSQL?

- A) Delete the test
- B) A marker + a fixture that skips without the service
- C) Always fail without a DB
- D) Mock the driver

<details><summary>Answer</summary>

**B.** In CI the DB is started as a container.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 The best way to test time-dependent code?

- A) Patch `datetime.datetime.now`
- B) Do not test it
- C) Pass the clock as a parameter
- D) `time.sleep` in the test

<details><summary>Answer</summary>

**C.** A fake clock is deterministic.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does `m.was_called_with("y")` not fail?

- A) The check passed
- B) The mock is lazy
- C) `-v` is needed
- D) It is a new mock attribute, not an assertion

<details><summary>Answer</summary>

**D.** Assertions start with `assert_`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does an unconfigured `repo.find(42)` return on a `Mock`?

- A) A new truthy `Mock`
- B) `None`
- C) `AttributeError`
- D) `False`

<details><summary>Answer</summary>

**A.** `spec` or `seal` helps.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does `patch("datetime.datetime.now")` fail?

- A) `autospec` is needed
- B) A built-in C type's attributes cannot be changed
- C) A wrong path
- D) `now` is a property

<details><summary>Answer</summary>

**B.** Patch the name in the module under test.
→ [Expert theory](expert.en.md)

</details>
