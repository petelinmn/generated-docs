---
title: "Quiz: 03 · Contracts and evolution"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Contracts and evolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which change is safe for neighbours?

- A) rename a field in JSON
- B) add an optional field
- C) change `int64` to `string`
- D) make a field required

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `reserved 2;` for?

- A) to speed up parsing
- B) not to let the number of a removed field be taken
- C) to hide a field
- D) to make it required

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What is backward compatibility?

<details>
<summary>Answer</summary>


New code reads messages created by the old one. → [Basics](basics.en.md)


</details>

## 4. 🟢 `buf breaking` passed. May a field be removed?

<details>
<summary>Answer</summary>


One also has to make sure that nobody reads it: the tool checks the form and not the usage. → [Basics](basics.en.md)


</details>

## 5. 🟢 The field `price` is now in kopecks, the type is the same. Does the tool find it?

- A) yes
- B) no, the form did not change
- C) only in JSON
- D) only `oasdiff`

<details>
<summary>Answer</summary>


**B.** The meaning is changed with a new field. → [Basics](basics.en.md)


</details>

## 6. 🟡 A neighbour sent a new field, the client uses `DisallowUnknownFields`. What happens?

<details>
<summary>Answer</summary>


A parsing error: a harmless addition became a breakage. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to tell "0 pieces" from "was not sent"?

- A) impossible
- B) a pointer in Go, `optional` in protobuf
- C) a negative number
- D) an empty string

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why bring old event versions to the new form at the entrance?

<details>
<summary>Answer</summary>


So that the rest of the code knows only one form. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to learn that `v1` may be removed?

- A) a month passed
- B) the counter of `v1` calls by caller is at zero
- C) `v2` was released
- D) the author decided so

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 An old service read a protobuf message and forwarded it. What about the new fields?

<details>
<summary>Answer</summary>


They are kept as unknown bytes if there was no conversion to JSON. → [Expert](expert.en.md)


</details>

## 11. 🔴 `GIFT` was added to an enum. Who is updated first?

- A) the sender
- B) the readers
- C) it does not matter
- D) the database

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A release was rolled back, and the old version falls on the data of the new one. What was missed?

<details>
<summary>Answer</summary>


Forward compatibility of stored data: the former code has to read what the new one has already written. → [Expert](expert.en.md)


</details>
