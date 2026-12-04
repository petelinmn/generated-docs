---
title: "Quiz: Deployment strategies"
lang: en
track: cicd
kind: module
doc: quiz
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quiz: Deployment strategies

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which strategy causes downtime during a rollout?

- A) Canary
- B) Recreate
- C) Rolling update
- D) Blue-green

<details><summary>Answer</summary>

**B.** Recreate stops all old copies before starting new ones.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you roll back blue-green?

- A) `kubectl rollout undo`
- B) Roll back the database
- C) Switch traffic back to the old environment
- D) Rebuild the old version

<details><summary>Answer</summary>

**C.** The old environment stays alive until the rollout ends.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why does the smoke test in `switch.sh` go directly to `learn-app-$target` rather than through the proxy?

- A) The proxy does not answer wget
- B) It is faster
- C) Otherwise nginx does not reload
- D) The proxy still points at the old version

<details><summary>Answer</summary>

**D.** You must check what you are about to switch to.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The upstream has weights 9 and 1. What do users get?

- A) About 10% of requests go to the new version
- B) 10% of users are permanently on the new version
- C) The new version after 9 requests to the old one
- D) A configuration error

<details><summary>Answer</summary>

**A.** Weights distribute requests, not users.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does "deployment without release" mean?

- A) A rollout to staging
- B) The code is in production, but the feature is off behind a flag
- C) The code is built but not deployed
- D) A rollout without a tag

<details><summary>Answer</summary>

**B.** Flags separate the rollout from enabling.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A `rollback` job with `if: failure()` and `needs: analyze`. When does it run?

- A) Only if `rollback` itself failed
- B) Never: `needs` and `failure()` are incompatible
- C) When `analyze` (or a job before it) failed
- D) Always after `analyze`

<details><summary>Answer</summary>

**C.** In act with bad metrics this is the job that ran.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you rename a column without downtime during a rolling update?

- A) `ALTER TABLE … RENAME COLUMN` in the same rollout
- B) Recreate with the rename
- C) A 1% canary
- D) Expand → migrate → contract as separate rollouts

<details><summary>Answer</summary>

**D.** The old and new versions work with one schema.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why is a `flag:user` hash better than `random() < p` for a rollout?

- A) A user stays in one bucket, increasing the percentage only adds
- B) A hash is faster
- C) random cannot be used in Python
- D) There is no difference

<details><summary>Answer</summary>

**A.** `everyone from 10% still on at 50%: True`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is the image not rebuilt for production after staging?

- A) Otherwise `environment` does not work
- B) Production must get exactly what was checked
- C) GitHub forbids rebuilding
- D) To save cache

<details><summary>Answer</summary>

**B.** One artifact is promoted, by digest.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does a `pause: {}` step do in Argo Rollouts?

- A) A 10-minute pause by default
- B) Rolls the rollout back
- C) Waits for a manual promote
- D) A 0-second pause

<details><summary>Answer</summary>

**C.** Without `duration` the pause is indefinite.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `replicas: 4`, the default strategy. How many pods can exist during a rolling update?

- A) Exactly 4
- B) From 4 to 8
- C) From 2 to 6
- D) From 3 to 5

<details><summary>Answer</summary>

**D.** 25% of 4 = 1: surge rounds up, unavailable rounds down.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A canary: 140 requests, 0 errors. What should the analysis do?

- A) Not promote: there is not enough data
- B) Promote: 0% errors
- C) Roll back the database
- D) Raise the weight to 100%

<details><summary>Answer</summary>

**A.** A minimum amount of traffic is part of the analysis.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What does Kubernetes do when a rollout exceeds `progressDeadlineSeconds`?

- A) Restarts the node
- B) Only marks `ProgressDeadlineExceeded`; rollback is the pipeline's job
- C) Rolls back automatically
- D) Deletes the Deployment

<details><summary>Answer</summary>

**B.** `kubectl rollout status` exits with an error.
→ [Expert theory](expert.en.md)

</details>
