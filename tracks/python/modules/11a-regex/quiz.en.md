---
title: "Quiz: Regular expressions"
lang: en
track: python
kind: module
doc: quiz
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Quiz: Regular expressions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `re.match(r"\d+", "id 42")` print?

<details><summary>Answer</summary>

`None`: `match` looks only from the start.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the `r` prefix for?

- A) makes the search case-insensitive
- B) turns off escape processing in the Python string
- C) compiles the pattern
- D) searches right to left

<details><summary>Answer</summary>

**B.**

</details>

## 3. 🟢 What does `re.split(r"([;,])", "a,b;c")` return?

<details><summary>Answer</summary>

```text
['a', ',', 'b', ';', 'c']
```

Captured separators remain.

</details>

## 4. 🟢 How do you check that the whole string is a number?

<details><summary>Answer</summary>

`re.fullmatch`.

</details>

## 5. 🟡 What does `re.findall(r"<.+>", "<a><b>")` print?

<details><summary>Answer</summary>

```text
['<a><b>']
```

A greedy `+`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) `DOTALL` makes `.` match `\n`.
- [ ] B) `MULTILINE` changes the meaning of `.`.
- [ ] C) `re.escape` is needed for foreign text in a pattern.
- [ ] D) `(a+)+$` runs in linear time.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 How do you double all numbers in a string?

<details><summary>Answer</summary>

`re.sub` with a replacement function.

</details>

## 8. 🔴 Find the bug: `re.match(r"^\d+$", value)` for input validation.

<details><summary>Answer</summary>

It lets `"42\n"` and non-ASCII digits through. Use `re.fullmatch(r"[0-9]+", value)`.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 What does `re.findall(r"(ab)+", "ababab")` print?

<details><summary>Answer</summary>

```text
['ab']
```

</details>

## 10. 🔴 Why is `(a+)+$` dangerous?

<details><summary>Key points of a good answer</summary>

- many ways to split the same characters;
- on failure all are tried;
- time grows exponentially.

</details>
