---
title: "Quiz: protocol Buffers"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
status: draft
updated: 2026-12-16
---

# Quiz: protocol Buffers

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What identifies a field in bytes?

- A) The name
- B) The position in the file
- C) The type
- D) The number

<details><summary>Answer</summary>

**D.** The name exists only in the schema.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does reading an unset `int64` return?

- A) `0`
- B) `None`
- C) An error
- D) An empty string

<details><summary>Answer</summary>

**A.** The default value.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to declare a list?

- A) `[]`
- B) `repeated`
- C) `list`
- D) `array`

<details><summary>Answer</summary>

**B.** A protobuf keyword.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What did serializing an empty `Order` return?

- A) An error
- B) The type name
- C) Empty bytes
- D) All fields with zeros

<details><summary>Answer</summary>

**C.** Defaults are not written.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why `optional`?

- A) To speed parsing
- B) To allow repetition
- C) To compress the field
- D) To tell absence from the default value

<details><summary>Answer</summary>

**D.** `HasField` appears.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens on writing a second `oneof` field?

- A) The first is cleared
- B) An error
- C) Both stay
- D) The second is ignored

<details><summary>Answer</summary>

**A.** Visible in `oneof.py`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens with `status=42`?

- A) The field is removed
- B) The value is accepted
- C) `ValueError`
- D) Replaced with 0

<details><summary>Answer</summary>

**B.** proto3 enums are open.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `int64` look like in ProtoJSON?

- A) Bytes
- B) An object
- C) A string
- D) A number

<details><summary>Answer</summary>

**C.** Precision is not lost this way.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why must a number not be reused?

- A) The compiler always catches it
- B) Numbers will run out
- C) It slows parsing
- D) Old data will be read as the new field

<details><summary>Answer</summary>

**D.** `reserved` protects from it.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Are equal bytes guaranteed for equal messages?

- A) No
- B) Yes, always
- C) Only in Python
- D) Only without strings

<details><summary>Answer</summary>

**A.** The standard promises no canonical form.
→ [Expert](expert.en.md)

</details>
