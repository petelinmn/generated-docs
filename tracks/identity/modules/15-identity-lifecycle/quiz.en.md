---
title: "Quiz: identity lifecycle"
lang: en
track: identity
kind: module
doc: quiz
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
status: draft
updated: 2026-12-15
---

# Quiz: identity lifecycle

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does mover mean?

- A) hiring
- B) termination
- C) a transfer to another role
- D) a password change

<details><summary>Answer</summary>

**C.** On a transfer the old rights must be removed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the typical risk on transfers?

- A) accumulating rights
- B) a lost password
- C) token leakage
- D) a SCIM failure

<details><summary>Answer</summary>

**A.** Verified: `ada` kept `ci`, `git`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must happen on termination?

- A) nothing
- B) change the role
- C) delete the log
- D) disable everywhere: the account, sessions, tokens, keys

<details><summary>Answer</summary>

**D.** The directory alone is not enough.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does an access review find?

- A) new passwords
- B) rights not due by role
- C) network errors
- D) duplicate files

<details><summary>Answer</summary>

**B.** The result goes to the owner.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is JIT access?

- A) eternal access
- B) access without a reason
- C) privileges for a time, with a reason
- D) guest access

<details><summary>Answer</summary>

**C.** Verified: `+31 min: False`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How to detect an edit of the log?

- A) by file size
- B) by colour
- C) no way
- D) a hash chain: each entry includes the hash of the previous

<details><summary>Answer</summary>

**D.** Verified: `broken at entry 1`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What must a service account have?

- A) a shared password
- B) an owner and a review date
- C) zero rights
- D) a public key

<details><summary>Answer</summary>

**B.** Otherwise it is left unattended.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What data is not written to the audit log?

- A) secrets
- B) the action name
- C) the time
- D) the result

<details><summary>Answer</summary>

**A.** The log must not store passwords and tokens.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which metric shows the health of the leaver process?

- A) the number of pages
- B) the directory size
- C) the time to disable after termination
- D) the number of roles

<details><summary>Answer</summary>

**C.** The smaller, the better.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Why are review records needed?

- A) for speed
- B) to prove who confirmed rights and when
- C) for encryption
- D) for the cache

<details><summary>Answer</summary>

**B.** This is part of proving compliance.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why is a JIT request without a reason rejected?

- A) it is slower
- B) it is simpler
- C) for encryption
- D) a reason is needed for audit and accountability

<details><summary>Answer</summary>

**D.** Verified: `no reason -> reason required`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does automating leaver give besides speed?

- A) completeness: nothing is forgotten
- B) fewer users
- C) more roles
- D) disabling the log

<details><summary>Answer</summary>

**A.** Manual processes forget access points.
→ [Expert](expert.en.md)

</details>
