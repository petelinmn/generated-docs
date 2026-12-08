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
updated: 2026-12-08
---

# Quiz: 16 · Governance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A policy is assigned to a management group. It applies:

- A) To the whole directory
- B) To everything below it
- C) Only to the group itself
- D) Only to new subscriptions

<details><summary>Answer</summary>

**B.** Assignments inherit.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 To forbid resources in other regions:

- A) A tag
- B) Resource lock
- C) Azure Policy
- D) RBAC

<details><summary>Answer</summary>

**C.** It is a resource property.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A CanNotDelete lock allows:

- A) Deletion by the owner
- B) Reading only
- C) Nothing
- D) Reading and modifying

<details><summary>Answer</summary>

**D.** Only deletion is blocked.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A lock on a storage account and deleting a blob:

- A) The deletion succeeds
- B) It is rejected
- C) It needs two admins
- D) It removes the lock

<details><summary>Answer</summary>

**A.** Locks do not act on the data plane.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How to start a new restrictive policy:

- A) A ReadOnly lock
- B) `audit`
- C) `deny` at the root
- D) `deployIfNotExists`

<details><summary>Answer</summary>

**B.** See the impact first.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 To add a tag to every new resource:

- A) A group tag flows by itself
- B) RBAC
- C) The `modify` effect
- D) The `audit` effect

<details><summary>Answer</summary>

**C.** Resources do not inherit tags.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 After assigning `deny`, old offending resources:

- A) Are deleted
- B) Are stopped
- C) Fix themselves
- D) Remain, reported non-compliant

<details><summary>Answer</summary>

**D.** `deny` acts on requests.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Tag values `Prod` and `prod`:

- A) Differ
- B) Are the same
- C) Are forbidden
- D) Get merged

<details><summary>Answer</summary>

**A.** Values are case-sensitive.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Effect order on creation:

- A) Random
- B) `modify` before `deny`
- C) `deny` before `modify`
- D) `audit` first

<details><summary>Answer</summary>

**B.** A fix can precede the check.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A ReadOnly lock on a group can:

- A) Speed up deployment
- B) Encrypt data
- C) Break scaling and POST operations
- D) Only forbid deletion

<details><summary>Answer</summary>

**C.** It is broader than it looks.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Azure Blueprints:

- A) Is recommended for new projects
- B) Replaced Policy
- C) Is the new name of ARM
- D) Is being retired

<details><summary>Answer</summary>

**D.** Use deployment stacks and template specs.
→ [Expert theory](expert.en.md)

</details>
