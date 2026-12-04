---
title: "Quiz: Testing with pytest"
lang: en
track: python
kind: module
doc: quiz
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Quiz: Testing with pytest

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which function will pytest find in the file `test_calc.py`?

- A) `TestAdd` with an unprefixed method
- B) `test_add`
- C) `check_add`
- D) `add_test`

<details><summary>Answer</summary>

**B.** Functions `test_*`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `assert add(0.1, 0.2) == pytest.approx(0.3)` check?

- A) That the result is a `float`
- B) That the function is fast
- C) Equality within a tolerance
- D) Exact equality

<details><summary>Answer</summary>

**C.** `0.1 + 0.2 == 0.3` is `False`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does a fixture get into a test?

- A) Importing the fixture
- B) A global variable
- C) Calling `fixture()` in the test
- D) A test parameter with the fixture's name

<details><summary>Answer</summary>

**D.** pytest injects by name.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How many tests does a `parametrize` with four sets create?

- A) Four
- B) One
- C) Sixteen
- D) Depends on `-v`

<details><summary>Answer</summary>

**A.** One test per set.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does the `tmp_path` fixture provide?

- A) The `/tmp` directory
- B) A unique temporary directory per test
- C) The project path
- D) A temporary file

<details><summary>Answer</summary>

**B.** Its type is `pathlib.Path`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 When does the code after `yield` in a fixture run?

- A) Before the test
- B) Never
- C) After the test, even if it failed
- D) Only on success

<details><summary>Answer</summary>

**C.** It is the teardown.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How many times is a `scope="session"` fixture created?

- A) For each test
- B) For each file
- C) For each class
- D) Once per run

<details><summary>Answer</summary>

**D.** Handy for expensive resources.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where do you patch `random` with `monkeypatch` if the module `weather` does `import random`?

- A) `weather.random`
- B) Only in the test
- C) In `sys.modules`
- D) Nowhere, it is impossible

<details><summary>Answer</summary>

**A.** Patch where it is used.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How does `skip` differ from `xfail`?

- A) `skip` expects an exception
- B) `skip` does not run the test, `xfail` runs it and expects a failure
- C) No difference
- D) `xfail` does not run the test

<details><summary>Answer</summary>

**B.** With `strict=True` XPASS is an error.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why `--strict-markers`?

- A) Forbids `skip`
- B) Requires a marker on every test
- C) An unregistered marker becomes an error
- D) Speeds up tests

<details><summary>Answer</summary>

**C.** It catches typos.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why do detailed `assert` messages exist only in test modules?

- A) It is a Python feature
- B) Because of `-O`
- C) A plugin is needed
- D) pytest rewrites asserts when importing them

<details><summary>Answer</summary>

**D.** For others — `register_assert_rewrite`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A `config` fixture exists in `conftest.py` and in the test module. Which one is used?

- A) The module's — the closest
- B) The `conftest.py` one
- C) A conflict error
- D) Both in turn

<details><summary>Answer</summary>

**A.** The closest wins.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 A `scope="module"` fixture returns a list, tests append to it. What is the problem?

- A) There is no problem
- B) State leaks between tests
- C) The list is recreated
- D) The tests do not run

<details><summary>Answer</summary>

**B.** Tests depend on the order.
→ [Expert theory](expert.en.md)

</details>
