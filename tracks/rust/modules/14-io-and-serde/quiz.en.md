---
title: "Quiz: 14 · I/O and serde"
lang: en
track: rust
kind: module
doc: quiz
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-07
---

# Quiz: 14 · I/O and serde

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 An `Option<String>` field is missing from the JSON:

- A) A panic
- B) It becomes `None`
- C) An error
- D) An empty string

<details><summary>Answer</summary>

**B.** A special rule for `Option`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `data["missing"]` on a `Value` returns:

- A) `None`
- B) An error
- C) `Null`
- D) A panic

<details><summary>Answer</summary>

**C.** Read indexing does not panic.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A child exited with code 1. `output()?`:

- A) Returns `Err`
- B) Panics
- C) Retries
- D) Returns `Ok`

<details><summary>Answer</summary>

**D.** Check `status`.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `Path::new("reports/a").starts_with("rep")`:

- A) `false`
- B) `true`
- C) A panic
- D) Does not compile

<details><summary>Answer</summary>

**A.** Whole components are compared.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What stops a typo in a config from passing silently?

- A) `untagged`
- B) `deny_unknown_fields`
- C) `default`
- D) `flatten`

<details><summary>Answer</summary>

**B.** An extra field becomes an error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `#[serde(tag = "type")]` produces:

- A) `["Circle",1]`
- B) `{"r":1}`
- C) `{"type":"Circle","r":1}`
- D) `{"Circle":{"r":1}}`

<details><summary>Answer</summary>

**C.** Internal tagging.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A `&'a str` field and a JSON string containing `\n`:

- A) Text with a backslash
- B) A heap copy
- C) A panic
- D) A parse error

<details><summary>Answer</summary>

**D.** The result needs new memory.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What happens to a write error when a `BufWriter` is dropped?

- A) It is lost
- B) A panic
- C) It returns from `main`
- D) The write is retried

<details><summary>Answer</summary>

**A.** Call `flush` explicitly.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `serde_json::to_string(&f64::NAN)`:

- A) `0`
- B) `null`
- C) `NaN`
- D) An error

<details><summary>Answer</summary>

**B.** JSON has no `NaN`.
→ [Expert theory](expert.en.md)

</details>
