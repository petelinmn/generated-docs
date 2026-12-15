---
title: "Quiz: incident response"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
status: draft
updated: 2026-12-15
---

# Quiz: incident response

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is done in the containment phase?

- A) delete logs
- B) stop spreading
- C) write a report
- D) update software

<details><summary>Answer</summary>

**B.** Isolation, revoking access.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What matters before rebooting a compromised node?

- A) nothing
- B) wipe the disk
- C) rename
- D) take an image and a memory dump

<details><summary>Answer</summary>

**D.** Evidence.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why hash a disk copy?

- A) to prove it matches the original
- B) to speed up
- C) to compress
- D) to encrypt

<details><summary>Answer</summary>

**A.** `sha256sum`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a response plan give?

- A) not needed
- B) beauty
- C) fast coordinated work
- D) encryption

<details><summary>Answer</summary>

**C.** Roles and channels.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is SEV1?

- A) a trifle
- B) the most serious level
- C) a key type
- D) a report

<details><summary>Answer</summary>

**B.** Data and spread.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is the order of volatility?

- A) logs, disk, memory
- B) disk, memory
- C) memory and connections, disk, logs
- D) any

<details><summary>Answer</summary>

**C.** The most volatile first.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to restore a node?

- A) from a clean image
- B) "treat" in place
- C) return as it was
- D) reboot

<details><summary>Answer</summary>

**A.** After eradicating the cause.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does an incident review need?

- A) a culprit
- B) only a conclusion
- C) only a date
- D) a timeline, causes, actions with owners

<details><summary>Answer</summary>

**D.** Blameless.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why messages over a backup channel?

- A) faster
- B) the main one may be compromised
- C) cheaper
- D) prettier

<details><summary>Answer</summary>

**B.** The attacker reads mail.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Which metrics show progress?

- A) headcount
- B) file count
- C) time to detect and contain
- D) colour

<details><summary>Answer</summary>

**C.** 43 and 14 minutes in the example.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens to a hash chain when a record is edited?

- A) nothing
- B) it lengthens
- C) it encrypts
- D) it breaks at that record

<details><summary>Answer</summary>

**D.** `broken at entry 1`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How to protect the chain from a full rewrite?

- A) store the last record's hash separately
- B) do nothing
- C) delete the chain
- D) compress

<details><summary>Answer</summary>

**A.** An external anchor.
→ [Expert](expert.en.md)

</details>
