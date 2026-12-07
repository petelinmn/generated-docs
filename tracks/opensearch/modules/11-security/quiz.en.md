---
title: "Quiz: Security"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Quiz: Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What makes up access?

- A) An IP address
- B) A user, a role and a mapping
- C) Only a user
- D) Only a role

<details><summary>Answer</summary>

**B.** All three are needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A wrong password gives:

- A) 404
- B) 200 with an empty reply
- C) 401
- D) 403

<details><summary>Answer</summary>

**C.** 403 means logged in but not permitted.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A reader needs only search in `logs-*`. What to grant?

- A) `all_access`
- B) `read` on `*`
- C) the admin account
- D) `read` on `logs-*`

<details><summary>Answer</summary>

**D.** Least privilege.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 May demo certificates stay in production?

- A) No
- B) Yes
- C) Only behind a proxy
- D) Only on one node

<details><summary>Answer</summary>

**A.** Their keys are public.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Default settings: a user has a DLS role and `readall`. What does the user see?

- A) A conflict error
- B) Only the documents DLS allows
- C) All documents
- D) Nothing

<details><summary>Answer</summary>

**B.** An unrestricted role lifts nothing unless `dfm_empty_overrides_all` is on.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A field is excluded by FLS. An aggregation on it:

- A) always fails
- B) returns masked numbers
- C) sees no values
- D) computes everything

<details><summary>Answer</summary>

**C.** The field is unavailable to aggregations too.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does masking differ from FLS exclusion?

- A) Not at all
- B) Encrypts with the user's key
- C) Removes it from the index
- D) The value is hashed and the field stays

<details><summary>Answer</summary>

**D.** You can group by the hash.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A client gets a 403. The first step?

- A) Check `authinfo` and the role's permissions
- B) Change the password
- C) Grant `all_access`
- D) Disable the plugin

<details><summary>Answer</summary>

**A.** Find what is missing.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The application adds a tenant filter and the service has `read` on everything. The risk?

- A) Slow TLS
- B) A query bug exposes others' data
- C) None
- D) Losing the index

<details><summary>Answer</summary>

**B.** Cluster-side rights are a second line.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `verify_certs=False` unacceptable in production?

- A) It disables authorisation
- B) It breaks DLS
- C) It allows server impersonation (MITM)
- D) It is slower

<details><summary>Answer</summary>

**C.** Verify against your CA.
→ [Expert theory](expert.en.md)

</details>
