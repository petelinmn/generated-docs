---
title: "Quiz: 11 · OpenAPI and the contract"
lang: en
track: rest
kind: module
doc: quiz
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · OpenAPI and the contract

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where are addresses described?

- A) `info`
- B) `paths`
- C) `components`
- D) `servers`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What is `$ref` for?

<details><summary>Answer</summary>

To refer to a shared definition. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does design-first mean?

<details><summary>Answer</summary>

The description first, then the implementation. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which of these will a linter not find?

- A) a link leading nowhere
- B) a missing `operationId`
- C) the server sends a string instead of a number
- D) an unused schema

<details><summary>Answer</summary>

**C.** A contract test is needed. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `readOnly: true` do?

<details><summary>Answer</summary>

The server sends the field, the client does not set it. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the checks useful in CI

- [ ] A) a linter
- [ ] B) comparison with the previous description
- [ ] C) contract tests
- [ ] D) hand-editing the generated client

<details><summary>Answer</summary>

**A, B, C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does "optional" differ from "may be null"?

<details><summary>Answer</summary>

An absent field versus the value `null`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```yaml
parameters:
  - name: id
    in: path
    schema:
      type: integer
```

<details><summary>Answer</summary>

`required: true` is missing. → [Basics](basics.en.md)

</details>

## 9. 🔴 What does `security: []` on an operation do?

<details><summary>Answer</summary>

Removes the protection set by default. → [Expert](expert.en.md)

</details>

## 10. 🔴 Will a validator reject a wrong `format: email` by default?

- A) yes, always
- B) no, it is an annotation
- C) only in responses
- D) only in 3.0

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how to keep the description from drifting away from the server?

<details><summary>Key points of the answer</summary>

- Generating one from the other.
- Contract tests in CI.
- Validating requests and responses against the schema on a test stand.

</details>
