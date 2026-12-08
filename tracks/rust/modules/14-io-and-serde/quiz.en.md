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
updated: 2026-12-08
---

# Quiz: 14 · I/O and serde

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fs::write` to an existing file:

- A) Creates a copy
- B) Replaces the contents
- C) Appends
- D) Returns an error

<details><summary>Answer</summary>

**B.** Appending needs `append`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 An `Option<String>` field is missing from the JSON:

- A) An empty string
- B) A panic
- C) It becomes `None`
- D) An error

<details><summary>Answer</summary>

**C.** A special rule for `Option`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `data["missing"]` on a `Value` returns:

- A) A panic
- B) `None`
- C) An error
- D) `Null`

<details><summary>Answer</summary>

**D.** Read indexing does not panic.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A child exited with code 1. `output()?`:

- A) Returns `Ok`
- B) Returns `Err`
- C) Panics
- D) Retries

<details><summary>Answer</summary>

**A.** Check `status`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `Path::new("reports/a").starts_with("rep")`:

- A) Does not compile
- B) `false`
- C) `true`
- D) A panic

<details><summary>Answer</summary>

**B.** Whole components are compared.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What stops a typo in a config from passing silently?

- A) `flatten`
- B) `untagged`
- C) `deny_unknown_fields`
- D) `default`

<details><summary>Answer</summary>

**C.** An extra field becomes an error.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `#[serde(tag = "type")]` produces:

- A) `{"Circle":{"r":1}}`
- B) `["Circle",1]`
- C) `{"r":1}`
- D) `{"type":"Circle","r":1}`

<details><summary>Answer</summary>

**D.** Internal tagging.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A `&'a str` field and a JSON string containing `\n`:

- A) A parse error
- B) Text with a backslash
- C) A heap copy
- D) A panic

<details><summary>Answer</summary>

**A.** The result needs new memory.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What happens to a write error when a `BufWriter` is dropped?

- A) The write is retried
- B) It is lost
- C) A panic
- D) It returns from `main`

<details><summary>Answer</summary>

**B.** Call `flush` explicitly.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `serde_json::to_string(&f64::NAN)`:

- A) An error
- B) `0`
- C) `null`
- D) `NaN`

<details><summary>Answer</summary>

**C.** JSON has no `NaN`.
→ [Expert theory](expert.en.md)

</details>
