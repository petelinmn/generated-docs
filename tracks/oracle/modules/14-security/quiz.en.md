---
title: "Quiz: security"
lang: en
track: oracle
kind: module
doc: quiz
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is needed to log in?

- A) `DBA`
- B) `CREATE TABLE`
- C) `SELECT ANY TABLE`
- D) `CREATE SESSION`

<details><summary>Answer</summary>

**D.** The right to log in.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a role?

- A) A set of privileges
- B) A user
- C) A table
- D) A schema

<details><summary>Answer</summary>

**A.** Grouping.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an `UPDATE` without the privilege get?

- A) A hang
- B) ORA-41900
- C) Success
- D) An empty result

<details><summary>Answer</summary>

**B.** As in the example.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does TDE encrypt?

- A) SQL texts in the application
- B) Always the network
- C) Data on disk
- D) Client passwords

<details><summary>Answer</summary>

**C.** Files.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a VPD policy do?

- A) Deletes rows
- B) Encrypts a column
- C) Grants a role
- D) Adds a condition to the query

<details><summary>Answer</summary>

**D.** Transparent to the application.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to allow one particular change?

- A) `EXECUTE` on a procedure
- B) `UPDATE ANY TABLE`
- C) The `DBA` role
- D) `PUBLIC`

<details><summary>Answer</summary>

**A.** A definer's rights procedure.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is a rolled back `DELETE` audited?

- A) Only an error
- B) Yes
- C) No
- D) Only on `COMMIT`

<details><summary>Answer</summary>

**B.** Audit does not depend on the transaction.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Roles in a definer procedure…

- A) are in effect for `SELECT`
- B) depend on the profile
- C) are not in effect
- D) are in effect

<details><summary>Answer</summary>

**C.** Direct grants are needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `GRANT SELECT ANY TABLE ON SCHEMA` give?

- A) All tables of the database
- B) Only existing ones
- C) Only the dictionary
- D) Future tables of the schema too

<details><summary>Answer</summary>

**D.** A schema privilege.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Who is not limited by VPD?

- A) `SYS`
- B) `app_reader`
- C) Any role
- D) The session owner

<details><summary>Answer</summary>

**A.** And `EXEMPT ACCESS POLICY`.
→ [Expert](expert.en.md)

</details>
