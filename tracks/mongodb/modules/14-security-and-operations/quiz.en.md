---
title: "Quiz: security and operations"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
status: draft
updated: 2026-12-16
---

# Quiz: security and operations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did a query without a password return?

- A) All data
- B) An empty list
- C) A timeout
- D) `Unauthorized`

<details><summary>Answer</summary>

**D.** Rights are checked.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A read-only role?

- A) `read`
- B) `root`
- C) `readWrite`
- D) `dbOwner`

<details><summary>Answer</summary>

**A.** The minimum.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Does replication replace a backup?

- A) Only in Atlas
- B) No
- C) Yes
- D) Only with three nodes

<details><summary>Answer</summary>

**B.** Errors are copied too.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What protects traffic?

- A) TTL
- B) The oplog
- C) TLS
- D) An index

<details><summary>Answer</summary>

**C.** Channel encryption.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `mongorestore` do?

- A) Takes a disk snapshot
- B) Migrates the schema
- C) Cleans the oplog
- D) Restores from a dump

<details><summary>Answer</summary>

**D.** The pair of dump.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why could the reader not insert?

- A) A read-only role
- B) No collection
- C) No index
- D) It is root

<details><summary>Answer</summary>

**A.** Role rights.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to keep the application password?

- A) In the database name
- B) As a secret outside the repository
- C) In the code
- D) In the README

<details><summary>Answer</summary>

**B.** Environment variables or a vault.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The default mechanism?

- A) MD5-CR
- B) None
- C) SCRAM-SHA-256
- D) Basic

<details><summary>Answer</summary>

**C.** Password authentication.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is switched off if server JS is not needed?

- A) `net.tls`
- B) `replication`
- C) `storage`
- D) `security.javascriptEnabled`

<details><summary>Answer</summary>

**D.** A smaller attack surface.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does Client-Side Field Level Encryption give?

- A) The server does not see clear field values
- B) It encrypts the disk
- C) It encrypts only backups
- D) It cancels TLS

<details><summary>Answer</summary>

**A.** The client holds the keys.
→ [Expert](expert.en.md)

</details>
