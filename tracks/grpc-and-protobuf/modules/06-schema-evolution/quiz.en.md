---
title: "Quiz: schema evolution"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
status: draft
updated: 2026-12-16
---

# Quiz: schema evolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What to do with the number of a removed field?

- A) Give it to a new field
- B) Nothing
- C) Set it to 0
- D) Add it to `reserved`

<details><summary>Answer</summary>

**D.** Protection from reuse.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does new code see in old data for a new field?

- A) The field is not set
- B) An error
- C) Garbage
- D) A copy of another field

<details><summary>Answer</summary>

**A.** The default value.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does old code do with an unknown field?

- A) Renames it
- B) Keeps and skips it
- C) Crashes
- D) Deletes the service

<details><summary>Answer</summary>

**B.** Visible after the relay.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What identifies a field during evolution?

- A) The order in the file
- B) A comment
- C) The number
- D) The name

<details><summary>Answer</summary>

**C.** A rename is invisible on the wire.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did `id` become `-4`?

- A) An `int64` overflow
- B) A network error
- C) A wrong package
- D) `sint32` encodes differently

<details><summary>Answer</summary>

**D.** ZigZag.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why did the email become a phone?

- A) Number 3 was reused
- B) Names matched
- C) Both fields are optional
- D) An old protoc

<details><summary>Answer</summary>

**A.** The number decides.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to make an incompatible change?

- A) Change the port
- B) A new package version
- C) Edit in place
- D) Restart everyone at once

<details><summary>Answer</summary>

**B.** Old clients keep working.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a rename break?

- A) Numbers
- B) HTTP/2
- C) JSON and source code
- D) Binary parsing

<details><summary>Answer</summary>

**C.** Names exist in JSON.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is presence by default in edition 2023?

- A) Implicit
- B) There is none
- C) Only for strings
- D) Explicit

<details><summary>Answer</summary>

**D.** Visible by `HasField`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where are unknown fields lost?

- A) On conversion to JSON and back
- B) On forwarding bytes
- C) On serializing the same object again
- D) Never

<details><summary>Answer</summary>

**A.** JSON keeps no numbers.
→ [Expert](expert.en.md)

</details>
