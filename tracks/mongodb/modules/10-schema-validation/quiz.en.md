---
title: "Quiz: schema validation and evolution"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
status: draft
updated: 2026-12-16
---

# Quiz: schema validation and evolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 With what are rules set?

- A) Only an index
- B) An SQL trigger
- C) It cannot be done
- D) A `validator` with `$jsonSchema`

<details><summary>Answer</summary>

**D.** Rules per collection.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 When is a document checked?

- A) On insert and update
- B) On read
- C) Once a day
- D) Never

<details><summary>Answer</summary>

**A.** Not on read.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the server return on a violation?

- A) Restarts
- B) Error 121 with details
- C) Accepts silently
- D) Deletes

<details><summary>Answer</summary>

**B.** `Document failed validation`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `required` mean?

- A) The field is indexed
- B) The field is hidden
- C) The field must be present
- D) The field is unique

<details><summary>Answer</summary>

**C.** The type is set by `bsonType`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `moderate` give?

- A) Switches all off
- B) Checks only reads
- C) Doubles the rules
- D) Does not check updates of already bad ones

<details><summary>Answer</summary>

**D.** A soft transition.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `warn` do?

- A) Accepts and logs
- B) Rejects
- C) Deletes
- D) Migrates

<details><summary>Answer</summary>

**A.** For observation.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to find non-conforming ones?

- A) It cannot be done
- B) A `$nor` query with `$jsonSchema`
- C) Only by hand
- D) Through an index

<details><summary>Answer</summary>

**B.** The rules as a filter.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to rename a field in bulk?

- A) `drop`
- B) An index
- C) A pipeline update
- D) `renameCollection`

<details><summary>Answer</summary>

**C.** `$set` and `$unset`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `additionalProperties: false` dangerous?

- A) It slows reads
- B) It switches indexes off
- C) It is always safe
- D) It rejects `_id` if not described

<details><summary>Answer</summary>

**D.** Describe `_id`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 The order of a breaking change?

- A) Read both, write new, migrate, remove old
- B) Remove the old at once
- C) Migrate first, then code
- D) Switch checks off

<details><summary>Answer</summary>

**A.** Without downtime.
→ [Expert](expert.en.md)

</details>
