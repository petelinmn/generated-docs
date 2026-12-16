---
title: "Quiz: security"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
status: draft
updated: 2026-12-16
---

# Quiz: security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did a call without a token return?

- A) `Unavailable`
- B) `Unauthenticated`
- C) `PermissionDenied`
- D) `OK`

<details><summary>Answer</summary>

**B.** The token did not pass.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did a call without a client certificate return?

- A) `OK`
- B) `Internal`
- C) `Unavailable`
- D) `Unauthenticated`

<details><summary>Answer</summary>

**C.** The connection was not established.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does mTLS identify in addition?

- A) Only the server
- B) The database
- C) The schema
- D) The client

<details><summary>Answer</summary>

**D.** Mutual checking.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is a token usually sent?

- A) In the `authorization` metadata
- B) In the method path
- C) In the service name
- D) In `.proto`

<details><summary>Answer</summary>

**A.** A call header.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Does mTLS replace a user token?

- A) Only without TLS
- B) No
- C) Yes
- D) Only in Python

<details><summary>Answer</summary>

**B.** Different questions.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `CustomRootTrust` check?

- A) The key size
- B) Nothing
- C) The chain up to your authority
- D) Only a file name

<details><summary>Answer</summary>

**C.** Explicit trust.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a callback returning `true` bad?

- A) It slows calls
- B) It breaks protobuf
- C) It switches deadlines off
- D) It allows interception

<details><summary>Answer</summary>

**D.** The server is not checked.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is needed besides authentication?

- A) Authorization
- B) Compression
- C) Reflection
- D) A health check

<details><summary>Answer</summary>

**A.** Rights.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why ALPN?

- A) To balance
- B) To choose HTTP/2 under TLS
- C) To encrypt metadata
- D) To check a token

<details><summary>Answer</summary>

**B.** It does not exist without TLS.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When can a proxy header about the client be trusted?

- A) It is never needed
- B) If it is long
- C) When the proxy cannot be bypassed
- D) Always

<details><summary>Answer</summary>

**C.** Otherwise it is forged.
→ [Expert](expert.en.md)

</details>
