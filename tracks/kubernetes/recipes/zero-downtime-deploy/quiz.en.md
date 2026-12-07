---
title: "Quiz: Zero-downtime deployment"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Quiz: Zero-downtime deployment

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What primarily keeps traffic away from an unready pod?

- A) `replicas`
- B) A readiness probe
- C) A liveness probe
- D) A PDB

<details><summary>Answer</summary>

**B.** Liveness restarts, a PDB limits evictions.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `maxUnavailable: 0` mean?

- A) No new pods are created
- B) Old pods are never removed
- C) All desired pods stay available during the update
- D) Updates are forbidden

<details><summary>Answer</summary>

**C.** New ones are created above the norm (`maxSurge`).
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which command rolls a Deployment back?

- A) `kubectl rollback`
- B) `kubectl delete rs`
- C) `kubectl set image --previous`
- D) `kubectl rollout undo`

<details><summary>Answer</summary>

**D.** History is `kubectl rollout history`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is there a `sleep 5` before nginx in the example?

- A) To simulate a slow start
- B) nginx requires it
- C) For the PDB
- D) For the logs

<details><summary>Answer</summary>

**A.** It shows why readiness matters.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why a `preStop` pause?

- A) The PDB requires it
- B) The pod is removed from the Service while terminating
- C) To start faster
- D) To keep logs

<details><summary>Answer</summary>

**B.** Until the rules update, requests still reach the pod.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a PDB limit?

- A) `kubectl delete pod`
- B) The number of replicas
- C) Voluntary evictions
- D) Node crashes

<details><summary>Answer</summary>

**C.** The eviction API checks the budget.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The image does not exist, `maxUnavailable: 0`. What do users see?

- A) A full outage
- B) Half the requests failing
- C) The new version
- D) The old version keeps working

<details><summary>Answer</summary>

**D.** Old pods are not removed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is wrong with a PDB `minAvailable` equal to the replica count?

- A) It blocks eviction and node maintenance
- B) It doubles the pods
- C) It disables probes
- D) Nothing

<details><summary>Answer</summary>

**A.** Eviction is always rejected.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 When is SIGKILL sent?

- A) Never
- B) After `terminationGracePeriodSeconds`
- C) Together with SIGTERM
- D) After `minReadySeconds`

<details><summary>Answer</summary>

**B.** The `preStop` pause counts within it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `rollout undo` restore?

- A) The database data
- B) The ConfigMap
- C) The pod template of a previous revision
- D) All objects of the namespace

<details><summary>Answer</summary>

**C.** External state is not rolled back.
→ [Expert theory](expert.en.md)

</details>
