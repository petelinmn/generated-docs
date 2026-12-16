---
title: "Quiz: the wire format"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
status: draft
updated: 2026-12-16
---

# Quiz: the wire format

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How is 150 encoded?

- A) `96`
- B) `01 50`
- C) `96 01`
- D) `00 96`

<details><summary>Answer</summary>

**C.** A two-byte varint.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a tag contain?

- A) The field name
- B) The message length
- C) The schema version
- D) The number and the wire type

<details><summary>Answer</summary>

**D.** Enough to skip a field.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the first byte of the gRPC prefix mean?

- A) Whether the message is compressed
- B) The version
- C) The call type
- D) The status

<details><summary>Answer</summary>

**A.** The compression flag.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where does `grpc-status` arrive?

- A) In the prefix
- B) In the final `HEADERS`
- C) In the first `DATA`
- D) In the path

<details><summary>Answer</summary>

**B.** Trailers.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many bytes is `d = -1` of type `int32`?

- A) 5
- B) 1
- C) 11
- D) 2

<details><summary>Answer</summary>

**C.** A tag and a 10-byte varint.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does `sint32` help?

- A) It encrypts
- B) It is always 4 bytes
- C) It removes the tag
- D) ZigZag makes small negatives short

<details><summary>Answer</summary>

**D.** 2 bytes instead of 11.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 For random 64-bit identifiers the better type is…

- A) `fixed64`
- B) `int64`
- C) `string`
- D) `sint64`

<details><summary>Answer</summary>

**A.** A varint of a big number is longer than 8 bytes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How is `[1, 2, 300]` packed?

- A) As JSON
- B) One record with a length
- C) Three records with tags
- D) As a string

<details><summary>Answer</summary>

**B.** `2a 04 01 02 ac 02`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A scalar field occurs twice. Which is taken?

- A) The sum
- B) An error
- C) The last
- D) The first

<details><summary>Answer</summary>

**C.** The merge rule.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does the proxy not print the path from `HEADERS`?

- A) protobuf encrypts them
- B) There is no path there
- C) They go over UDP
- D) Headers are compressed with HPACK

<details><summary>Answer</summary>

**D.** Decoder state is needed.
→ [Expert](expert.en.md)

</details>
