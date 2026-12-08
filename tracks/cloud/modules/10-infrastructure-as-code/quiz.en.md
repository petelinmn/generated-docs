---
title: "Quiz: 10 · Infrastructure as code"
lang: en
track: cloud
kind: module
doc: quiz
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 10 · Infrastructure as code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 IaC describes:

- A) Application source code
- B) The desired state
- C) A sequence of clicks
- D) Only networking

<details><summary>Answer</summary>

**B.** The tool works out the actions.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `param` declare?

- A) An output
- B) A module
- C) An input value
- D) A resource

<details><summary>Answer</summary>

**C.** `resource` declares resources.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `@allowed` is for:

- A) Granting permissions
- B) Opening a port
- C) Allowing deletion
- D) Restricting permitted values

<details><summary>Answer</summary>

**D.** It validates a parameter.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A resource was removed from the file and deployed incrementally:

- A) It stays
- B) It is deleted
- C) It stops
- D) The deployment fails

<details><summary>Answer</summary>

**A.** Stacks handle deletion.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Two independent resources deploy:

- A) Only with `dependsOn`
- B) In parallel
- C) Strictly in file order
- D) Only one at random

<details><summary>Answer</summary>

**B.** File order does not matter.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does what-if not evaluate?

- A) A literal SKU
- B) The resource type
- C) `utcNow()`
- D) A literal resource name

<details><summary>Answer</summary>

**C.** Nondeterministic functions.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A `@secure()` secret is sent to an `output`:

- A) It stays hidden
- B) It is encrypted
- C) Bicep always forbids it
- D) It lands in deployment history

<details><summary>Answer</summary>

**D.** Only the parameter itself is protected.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Loops in Bicep are written with:

- A) `for`
- B) `foreach`
- C) `while`
- D) `repeat`

<details><summary>Answer</summary>

**A.** `[for i in range(…): {…}]`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The default `actionOnUnmanage`:

- A) Block
- B) Detach without deleting
- C) Delete everything
- D) Ask

<details><summary>Answer</summary>

**B.** The safe behaviour.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The Terraform state file is lost. The infrastructure:

- A) Restores itself
- B) Is stopped
- C) Exists but Terraform no longer knows it
- D) Is deleted

<details><summary>Answer</summary>

**C.** Importing is needed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `denyWriteAndDelete` forbids:

- A) Reading data
- B) Writing blobs
- C) User sign-ins
- D) Changing and deleting through the control plane

<details><summary>Answer</summary>

**D.** The data plane is unaffected.
→ [Expert theory](expert.en.md)

</details>
