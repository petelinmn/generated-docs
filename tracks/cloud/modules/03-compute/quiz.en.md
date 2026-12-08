---
title: "Quiz: 03 · Compute"
lang: en
track: cloud
kind: module
doc: quiz
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 03 · Compute

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which operation stops VM compute billing?

- A) `az vm restart`
- B) `az vm deallocate`
- C) `az vm stop`
- D) Shutdown from the OS

<details><summary>Answer</summary>

**B.** Only releasing the hardware.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is billed in App Service (paid tiers)?

- A) Each slot
- B) Requests only
- C) The plan's instances
- D) Each app separately, always

<details><summary>Answer</summary>

**C.** Slots cost nothing extra.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What can scale to zero replicas?

- A) A virtual machine
- B) App Service Standard
- C) An AKS system node pool
- D) Container Apps

<details><summary>Answer</summary>

**D.** It is a built-in capability.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A scale set's orchestration mode:

- A) Cannot be changed after creation
- B) Changes live
- C) Changes while stopped
- D) Is set by the region

<details><summary>Answer</summary>

**A.** Choose up front.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A slot-specific setting during a swap:

- A) Is duplicated
- B) Stays in its slot
- C) Moves
- D) Is deleted

<details><summary>Answer</summary>

**B.** That is what the mark is for.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 HTTP target 10, max 10 replicas, 400 concurrent requests:

- A) 4 replicas
- B) A configuration error
- C) 10 replicas
- D) 40 replicas

<details><summary>Answer</summary>

**C.** The maximum caps it.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The cause of flapping:

- A) Too high a maximum
- B) Stateless instances
- C) A single region
- D) Thresholds too close

<details><summary>Answer</summary>

**D.** Scaling in triggers scaling out.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where does the `Logging__Level` variable appear in .NET?

- A) `Logging:Level`
- B) `Logging__Level`
- C) `Logging.Level`
- D) Nowhere

<details><summary>Answer</summary>

**A.** `__` means nesting.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The Spot VM eviction notice:

- A) None at all
- B) About 30 seconds
- C) 24 hours
- D) 10 minutes

<details><summary>Answer</summary>

**B.** Checkpoints are needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An HTTP function on Flex Consumption runs 10 minutes. The client:

- A) Gets a partial response
- B) The function does not start
- C) Gets no response: the limit is 230 seconds
- D) Gets the response

<details><summary>Answer</summary>

**C.** Use an asynchronous pattern.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 The platform stops an instance mid-message. The right protection:

- A) Forbid stopping
- B) Acknowledge before the work
- C) A bigger disk
- D) Idempotent processing and acknowledging after the work

<details><summary>Answer</summary>

**D.** The message must come back.
→ [Expert theory](expert.en.md)

</details>
