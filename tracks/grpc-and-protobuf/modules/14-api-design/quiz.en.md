---
title: "Quiz: API design"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
status: draft
updated: 2026-12-16
---

# Quiz: API design

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an empty `next_page_token` mean?

- A) An error
- B) Start over
- C) An empty database
- D) No more pages

<details><summary>Answer</summary>

**D.** The sign of the end.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why `update_mask`?

- A) To name the changed fields
- B) To encrypt
- C) To compress
- D) To number

<details><summary>Answer</summary>

**A.** A partial update.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where is the API version?

- A) In the port
- B) In the package
- C) In a field name
- D) In the deadline

<details><summary>Answer</summary>

**B.** `library.v1`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Who limits the page size?

- A) HTTP/2
- B) protoc
- C) The server
- D) Only the client

<details><summary>Answer</summary>

**C.** `MAX_PAGE`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happened on `CopyFrom` without a mask?

- A) Nothing
- B) An error
- C) The id changed
- D) The author and year were lost

<details><summary>Answer</summary>

**D.** A whole replacement.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does a method have its own request type?

- A) Parameters can be added
- B) Faster serialization
- C) HTTP/2 requires it
- D) Fewer bytes

<details><summary>Answer</summary>

**A.** Evolution.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a key token better than an offset?

- A) No index is needed
- B) It does not skip rows on inserts
- C) It is always shorter
- D) The user sees it

<details><summary>Answer</summary>

**B.** A stable position.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What for a 10-minute job?

- A) Retries
- B) A bigger message limit
- C) A long-running operation
- D) A 10-minute deadline

<details><summary>Answer</summary>

**C.** The result is not lost on a break.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How to make `Create` repeatable?

- A) Switch retries off
- B) Add `Empty`
- C) Raise the deadline
- D) `request_id`

<details><summary>Answer</summary>

**D.** A duplicate is recognized.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is adding pagination later a breaking change?

- A) Old clients will get only the first page
- B) Field numbers change
- C) HTTP/2 stops working
- D) A new language is needed

<details><summary>Answer</summary>

**A.** The meaning of the response changes.
→ [Expert](expert.en.md)

</details>
