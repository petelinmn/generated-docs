---
title: "Quiz: 16 · Governance"
lang: en
track: cloud
kind: module
doc: quiz
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 16 · Governance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 To forbid resources in other regions:

- A) Resource lock
- B) Azure Policy
- C) RBAC
- D) A tag

<details><summary>Answer</summary>

**B.** It is a resource property.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A CanNotDelete lock allows:

- A) Reading only
- B) Nothing
- C) Reading and modifying
- D) Deletion by the owner

<details><summary>Answer</summary>

**C.** Only deletion is blocked.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A lock on a storage account and deleting a blob:

- A) It is rejected
- B) It needs two admins
- C) It removes the lock
- D) The deletion succeeds

<details><summary>Answer</summary>

**D.** Locks do not act on the data plane.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 How to start a new restrictive policy:

- A) `audit`
- B) `deny` at the root
- C) `deployIfNotExists`
- D) A ReadOnly lock

<details><summary>Answer</summary>

**A.** See the impact first.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 To add a tag to every new resource:

- A) RBAC
- B) The `modify` effect
- C) The `audit` effect
- D) A group tag flows by itself

<details><summary>Answer</summary>

**B.** Resources do not inherit tags.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After assigning `deny`, old offending resources:

- A) Are stopped
- B) Fix themselves
- C) Remain, reported non-compliant
- D) Are deleted

<details><summary>Answer</summary>

**C.** `deny` acts on requests.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Tag values `Prod` and `prod`:

- A) Are the same
- B) Are forbidden
- C) Get merged
- D) Differ

<details><summary>Answer</summary>

**D.** Values are case-sensitive.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Effect order on creation:

- A) `modify` before `deny`
- B) `deny` before `modify`
- C) `audit` first
- D) Random

<details><summary>Answer</summary>

**A.** A fix can precede the check.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A ReadOnly lock on a group can:

- A) Encrypt data
- B) Break scaling and POST operations
- C) Only forbid deletion
- D) Speed up deployment

<details><summary>Answer</summary>

**B.** It is broader than it looks.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Azure Blueprints:

- A) Replaced Policy
- B) Is the new name of ARM
- C) Is being retired
- D) Is recommended for new projects

<details><summary>Answer</summary>

**C.** Use deployment stacks and template specs.
→ [Expert theory](expert.en.md)

</details>
