---
title: "Quiz: infrastructure as code security"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
status: draft
updated: 2026-12-15
---

# Quiz: infrastructure as code security

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why scan IaC?

- A) for beauty
- B) to find mistakes before deployment
- C) for speed
- D) for reports

<details><summary>Answer</summary>

**B.** Cheaper than in production.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is drift?

- A) network speedup
- B) a key type
- C) a policy language
- D) a divergence of the real state from code

<details><summary>Answer</summary>

**D.** Manual edits.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must a scanner return on critical findings in CI?

- A) a non-zero exit code
- B) zero
- C) an empty file
- D) nothing

<details><summary>Answer</summary>

**A.** Stop the merge.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is dangerous in IaC code?

- A) comments
- B) tags
- C) a hard-coded password
- D) indents

<details><summary>Answer</summary>

**C.** Rule IAC004.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 How to fix drift?

- A) with another manual edit
- B) by changing code and applying
- C) ignoring
- D) a reboot

<details><summary>Answer</summary>

**B.** The code is the source of truth.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Where to apply IaC changes?

- A) from a laptop
- B) in the console
- C) from the pipeline with minimal rights
- D) in chat

<details><summary>Answer</summary>

**C.** Review is mandatory.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is policy as code?

- A) security rules written as code and checked automatically
- B) a comment
- C) a report
- D) a Word document

<details><summary>Answer</summary>

**A.** OPA/Rego.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is risky about a state file?

- A) large size
- B) slow
- C) unreadable
- D) secrets in clear text

<details><summary>Answer</summary>

**D.** Encrypt and restrict access.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What to do about a false positive?

- A) disable all rules
- B) triage and record an exception with an expiry
- C) delete the scanner
- D) ignore

<details><summary>Answer</summary>

**B.** Do not disable the whole rule.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Why pin module versions?

- A) for beauty
- B) for speed
- C) against substitution and unexpected changes
- D) not needed

<details><summary>Answer</summary>

**C.** Supply chain.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why check the `plan` and not only the code?

- A) faster
- B) cheaper
- C) shorter
- D) it contains computed values

<details><summary>Answer</summary>

**D.** Not statically visible.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Which classes of divergence does the "desired — actual" comparison give?

- A) missing, unmanaged, changed
- B) only added
- C) only deleted
- D) one category

<details><summary>Answer</summary>

**A.** Verified by the model.
→ [Expert](expert.en.md)

</details>
