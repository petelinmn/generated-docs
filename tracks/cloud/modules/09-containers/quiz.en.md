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
updated: 2026-12-08
---

# Quiz: 09 · Containers in Azure

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where are private images kept in Azure?

- A) App Configuration
- B) Container Registry
- C) Key Vault
- D) Table Storage

<details><summary>Answer</summary>

**B.** That is its purpose.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which registry SKU supports geo-replication?

- A) Standard
- B) Any
- C) Premium
- D) Basic

<details><summary>Answer</summary>

**C.** Premium only.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Two different images were pushed as `v1`. `v1` points to:

- A) The first
- B) Both
- C) Nothing
- D) The latest push

<details><summary>Answer</summary>

**D.** A tag is reassigned.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Containers scaling to zero without Kubernetes:

- A) Container Apps
- B) AKS
- C) Container Instances
- D) Virtual machines

<details><summary>Answer</summary>

**A.** A serverless platform.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Only traffic splitting changed. A new revision:

- A) Deletes old ones
- B) Is not created
- C) Is created
- D) Replaces all

<details><summary>Answer</summary>

**B.** It is a configuration change.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An app warms up for 30 seconds. How to avoid early traffic?

- A) More replicas
- B) Another tag
- C) Readiness probe
- D) Liveness probe

<details><summary>Answer</summary>

**C.** Only ready instances get traffic.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Repeated liveness failure leads to:

- A) Deleting the image
- B) A log entry only
- C) Stopping the cluster
- D) A container restart

<details><summary>Answer</summary>

**D.** That is how a stuck process is healed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A canary rollout in Container Apps needs the mode:

- A) Multiple
- B) Single
- C) Off
- D) Static

<details><summary>Answer</summary>

**A.** Two active revisions are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is mandatory on a pod for workload identity?

- A) A public IP
- B) The `azure.workload.identity/use` label
- C) A password in a Secret
- D) Privileged mode

<details><summary>Answer</summary>

**B.** The webhook mutates only labelled pods.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What do you pay for in AKS at minimum?

- A) Only API calls
- B) Nothing at all on Free
- C) The node VMs
- D) Only pods

<details><summary>Answer</summary>

**C.** Nodes are ordinary VMs.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Who is responsible for upgrading the Kubernetes version?

- A) Nobody
- B) Only image authors
- C) The registry
- D) You, even with Azure automation

<details><summary>Answer</summary>

**D.** Plan upgrades.
→ [Expert theory](expert.en.md)

</details>
