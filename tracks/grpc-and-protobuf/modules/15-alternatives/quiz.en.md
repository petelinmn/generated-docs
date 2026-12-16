---
title: "Quiz: alternatives"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
status: draft
updated: 2026-12-16
---

# Quiz: alternatives

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What turned out the biggest?

- A) Avro
- B) MessagePack
- C) JSON
- D) Protobuf

<details><summary>Answer</summary>

**C.** 56001 bytes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What repeats field names in every record?

- A) Protobuf
- B) Avro
- C) FlatBuffers
- D) JSON and MessagePack

<details><summary>Answer</summary>

**D.** A self-describing format.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is needed to read Avro without a file?

- A) The writer's schema
- B) Field numbers
- C) JSON
- D) A password

<details><summary>Answer</summary>

**A.** The data holds values only.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does Connect use?

- A) Avro
- B) The same `.proto`
- C) XML Schema
- D) Only JSON without a schema

<details><summary>Answer</summary>

**B.** Compatible with gRPC.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a zero-copy format give?

- A) Encryption
- B) No schema
- C) Reading without parsing
- D) Always a smaller size

<details><summary>Answer</summary>

**C.** Access by offsets.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is the Avro file a bit bigger than the values?

- A) Numbers as strings
- B) Names in every record
- C) Padding
- D) It has the schema and service blocks

<details><summary>Answer</summary>

**D.** 20256 against 20000.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where is a schema registry typical?

- A) Kafka
- B) DNS
- C) TLS
- D) HTTP/2

<details><summary>Answer</summary>

**A.** Writers and readers are separated.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to take for a public API?

- A) Thrift
- B) REST + JSON
- C) FlatBuffers
- D) Avro

<details><summary>Answer</summary>

**B.** Simple clients.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does Avro match schemas?

- A) Only by order in the file
- B) It does not
- C) By names with default values
- D) By numbers

<details><summary>Answer</summary>

**C.** Schema resolution.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What cannot be concluded from the size table?

- A) What is smaller on this data
- B) What writes names
- C) What stores the schema
- D) What is faster

<details><summary>Answer</summary>

**D.** Speed was not measured.
→ [Expert](expert.en.md)

</details>
