---
title: "Quiz: 12 · Versioning and evolution"
lang: en
track: rest
kind: module
doc: quiz
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Versioning and evolution

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [Exercises](exercises.en.md)

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these is compatible?

- A) renaming a field
- B) adding an optional response field
- C) changing a field type
- D) making a parameter required

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Sunset` mean?

<details><summary>Answer</summary>

After that date the resource may stop responding. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `strict` from the basics print for a response with an extra field?

<details><summary>Answer</summary>

`strict failed: Product.__init__() got an unexpected keyword argument 'status'` → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `Deprecation: @1798761600` announce?

- A) a cache period
- B) the moment from which the resource is deprecated
- C) a version number
- D) a release date

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟡 Select the breaking request changes

- [ ] A) a new required field
- [ ] B) a new optional field
- [ ] C) narrowing an `enum`
- [ ] D) widening an `enum`

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The three steps of removing a field without a new version?

<details><summary>Answer</summary>

Expand, migrate clients, contract. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which code to answer after a resource is switched off?

<details><summary>Answer</summary>

`410 Gone`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake

```text
v1.1: field "weight" now means grams (was: ounces)
```

<details><summary>Answer</summary>

Changing the meaning under the same name breaks clients invisibly. A new field is needed. → [Basics](basics.en.md)

</details>

## 9. 🔴 The default page size changed from 100 to 20. Is it a breaking change?

<details><summary>Answer</summary>

Yes, for clients that expect to get everything at once. → [Expert](expert.en.md)

</details>

## 10. 🔴 Why are `Deprecation` and `Sunset` written differently?

<details><summary>Answer</summary>

The first is a structured field of type Date, the second an earlier field with an HTTP date. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: how to retire a version used by other people's old apps?

<details><summary>Key points of the answer</summary>

- A long period and headers.
- Per-client metrics and direct notices.
- Planned short outages.
- A mechanism for forced app updates.

</details>
