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
updated: 2026-12-07
---

# Quiz: 10 · Infrastructure as code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `param` declare?

- A) A module
- B) An input value
- C) A resource
- D) An output

<details><summary>Answer</summary>

**B.** `resource` declares resources.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `@allowed` is for:

- A) Opening a port
- B) Allowing deletion
- C) Restricting permitted values
- D) Granting permissions

<details><summary>Answer</summary>

**C.** It validates a parameter.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A resource was removed from the file and deployed incrementally:

- A) It is deleted
- B) It stops
- C) The deployment fails
- D) It stays

<details><summary>Answer</summary>

**D.** Stacks handle deletion.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Two independent resources deploy:

- A) In parallel
- B) Strictly in file order
- C) Only one at random
- D) Only with `dependsOn`

<details><summary>Answer</summary>

**A.** File order does not matter.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does what-if not evaluate?

- A) The resource type
- B) `utcNow()`
- C) A literal resource name
- D) A literal SKU

<details><summary>Answer</summary>

**B.** Nondeterministic functions.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A `@secure()` secret is sent to an `output`:

- A) It is encrypted
- B) Bicep always forbids it
- C) It lands in deployment history
- D) It stays hidden

<details><summary>Answer</summary>

**C.** Only the parameter itself is protected.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Loops in Bicep are written with:

- A) `foreach`
- B) `while`
- C) `repeat`
- D) `for`

<details><summary>Answer</summary>

**D.** `[for i in range(…): {…}]`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The default `actionOnUnmanage`:

- A) Detach without deleting
- B) Delete everything
- C) Ask
- D) Block

<details><summary>Answer</summary>

**A.** The safe behaviour.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The Terraform state file is lost. The infrastructure:

- A) Is stopped
- B) Exists but Terraform no longer knows it
- C) Is deleted
- D) Restores itself

<details><summary>Answer</summary>

**B.** Importing is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `denyWriteAndDelete` forbids:

- A) Writing blobs
- B) User sign-ins
- C) Changing and deleting through the control plane
- D) Reading data

<details><summary>Answer</summary>

**C.** The data plane is unaffected.
→ [Expert theory](expert.en.md)

</details>
