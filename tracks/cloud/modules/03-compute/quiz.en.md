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
updated: 2026-12-07
---

# Quiz: 03 · Compute

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is billed in App Service (paid tiers)?

- A) Requests only
- B) The plan's instances
- C) Each app separately, always
- D) Each slot

<details><summary>Answer</summary>

**B.** Slots cost nothing extra.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What can scale to zero replicas?

- A) App Service Standard
- B) An AKS system node pool
- C) Container Apps
- D) A virtual machine

<details><summary>Answer</summary>

**C.** It is a built-in capability.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A scale set's orchestration mode:

- A) Changes live
- B) Changes while stopped
- C) Is set by the region
- D) Cannot be changed after creation

<details><summary>Answer</summary>

**D.** Choose up front.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A slot-specific setting during a swap:

- A) Stays in its slot
- B) Moves
- C) Is deleted
- D) Is duplicated

<details><summary>Answer</summary>

**A.** That is what the mark is for.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 HTTP target 10, max 10 replicas, 400 concurrent requests:

- A) A configuration error
- B) 10 replicas
- C) 40 replicas
- D) 4 replicas

<details><summary>Answer</summary>

**B.** The maximum caps it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The cause of flapping:

- A) Stateless instances
- B) A single region
- C) Thresholds too close
- D) Too high a maximum

<details><summary>Answer</summary>

**C.** Scaling in triggers scaling out.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where does the `Logging__Level` variable appear in .NET?

- A) `Logging__Level`
- B) `Logging.Level`
- C) Nowhere
- D) `Logging:Level`

<details><summary>Answer</summary>

**D.** `__` means nesting.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The Spot VM eviction notice:

- A) About 30 seconds
- B) 24 hours
- C) 10 minutes
- D) None at all

<details><summary>Answer</summary>

**A.** Checkpoints are needed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An HTTP function on Flex Consumption runs 10 minutes. The client:

- A) The function does not start
- B) Gets no response: the limit is 230 seconds
- C) Gets the response
- D) Gets a partial response

<details><summary>Answer</summary>

**B.** Use an asynchronous pattern.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The platform stops an instance mid-message. The right protection:

- A) Acknowledge before the work
- B) A bigger disk
- C) Idempotent processing and acknowledging after the work
- D) Forbid stopping

<details><summary>Answer</summary>

**C.** The message must come back.
→ [Expert theory](expert.en.md)

</details>
