---
title: "Quiz: 09 · Containers in Azure"
lang: en
track: cloud
kind: module
doc: quiz
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 09 · Containers in Azure

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which registry SKU supports geo-replication?

- A) Any
- B) Premium
- C) Basic
- D) Standard

<details><summary>Answer</summary>

**B.** Premium only.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Two different images were pushed as `v1`. `v1` points to:

- A) Both
- B) Nothing
- C) The latest push
- D) The first

<details><summary>Answer</summary>

**C.** A tag is reassigned.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Containers scaling to zero without Kubernetes:

- A) AKS
- B) Container Instances
- C) Virtual machines
- D) Container Apps

<details><summary>Answer</summary>

**D.** A serverless platform.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Only traffic splitting changed. A new revision:

- A) Is not created
- B) Is created
- C) Replaces all
- D) Deletes old ones

<details><summary>Answer</summary>

**A.** It is a configuration change.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 An app warms up for 30 seconds. How to avoid early traffic?

- A) Another tag
- B) Readiness probe
- C) Liveness probe
- D) More replicas

<details><summary>Answer</summary>

**B.** Only ready instances get traffic.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Repeated liveness failure leads to:

- A) A log entry only
- B) Stopping the cluster
- C) A container restart
- D) Deleting the image

<details><summary>Answer</summary>

**C.** That is how a stuck process is healed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A canary rollout in Container Apps needs the mode:

- A) Single
- B) Off
- C) Static
- D) Multiple

<details><summary>Answer</summary>

**D.** Two active revisions are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What is mandatory on a pod for workload identity?

- A) The `azure.workload.identity/use` label
- B) A password in a Secret
- C) Privileged mode
- D) A public IP

<details><summary>Answer</summary>

**A.** The webhook mutates only labelled pods.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What do you pay for in AKS at minimum?

- A) Nothing at all on Free
- B) The node VMs
- C) Only pods
- D) Only API calls

<details><summary>Answer</summary>

**B.** Nodes are ordinary VMs.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Who is responsible for upgrading the Kubernetes version?

- A) Only image authors
- B) The registry
- C) You, even with Azure automation
- D) Nobody

<details><summary>Answer</summary>

**C.** Plan upgrades.
→ [Expert theory](expert.en.md)

</details>
