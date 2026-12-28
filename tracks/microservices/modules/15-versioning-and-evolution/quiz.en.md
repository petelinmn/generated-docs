---
title: "Quiz: Versioning and contract evolution"
lang: en
track: microservices
kind: module
doc: quiz
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Versioning and contract evolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which change is compatible?

- A) Remove a field
- B) Rename a field
- C) Add an optional field
- D) Change a field type

<details><summary>Answer</summary>

**C.** The others break consumers.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a tolerant reader do?

- A) Fails on extra fields
- B) Reads the needed fields and ignores unknown ones
- C) Encrypts data
- D) Removes fields

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to rename a field safely?

- A) Rename at once
- B) Add the new one beside, migrate, then remove the old
- C) Delete the old
- D) Release without warning

<details><summary>Answer</summary>

**B.** This is a parallel change (expand/contract).

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which changes are incompatible?

- [ ] A) Removing a field
- [ ] B) A new required field
- [ ] C) A new optional field
- [ ] D) Changing a type

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does backward compatibility mean?

- A) An old reader reads new data
- B) A new reader reads old data
- C) Data is read backwards
- D) There is no reader

<details><summary>Answer</summary>

**B.** Forward is the opposite.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What must be measured before removing a deprecated field?

- A) Image size
- B) Usage by consumers
- C) CPU load
- D) The number of services

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to carry out an incompatible event change?

- A) Change in place
- B) Publish a new event or a parallel topic and migrate consumers
- C) Delete old events
- D) Stop the broker

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a schema registry do?

- A) Stores user data
- B) Checks schema compatibility before publication
- C) Encrypts messages
- D) Balances traffic

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a schema not protect against a change of units?

- A) The schema is too slow
- B) The type stays the same and the schema does not know the meaning
- C) The schema encrypts
- D) It is impossible

<details><summary>Answer</summary>

**B.** A new field and documentation are needed.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can a new enumeration value break consumers and how to avoid it?

<details><summary>Answer</summary>

A consumer with strict handling does not know the new value and fails or makes a wrong decision. An "unknown value" branch with a safe default behaviour is needed.

→ [Expert](expert.en.md)

</details>
