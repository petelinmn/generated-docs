---
title: "Quiz: Deploying to Kubernetes"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Quiz: Deploying to Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does the pipeline learn of success?

- A) It cannot
- B) `rollout status`
- C) The `apply` code is enough
- D) `kubectl version`

<details><summary>Answer</summary>

**B.** `apply` does not wait.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where to set 3 replicas for production only?

- A) In the Service
- B) In the Dockerfile
- C) In the overlay
- D) In the base

<details><summary>Answer</summary>

**C.** Differences live in overlays.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `rollout undo` do?

- A) Reverts git
- B) Deletes the Deployment
- C) Rolls back the database
- D) Restores the previous pod template

<details><summary>Answer</summary>

**D.** Only the cluster object.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The image cannot be pulled, `maxUnavailable: 0`:

- A) The old version keeps serving
- B) All pods are removed
- C) Automatic rollback
- D) The cluster crashes

<details><summary>Answer</summary>

**A.** The new pods never become ready.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `kubectl diff` under `set -e`:

- A) Needs root
- B) Aborts the script when there are differences
- C) Always 0
- D) Changes the cluster

<details><summary>Answer</summary>

**B.** Code 1 is not an error in meaning.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `--dry-run=server` check?

- A) That the image exists
- B) Dockerfile syntax
- C) Validation and admission on the server
- D) That the app starts

<details><summary>Answer</summary>

**C.** Nothing is stored or started.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `cancel-in-progress: false`?

- A) To speed up the queue
- B) To allow parallelism
- C) To cancel old ones
- D) Not to interrupt a running rollout

<details><summary>Answer</summary>

**D.** A half rollout is worse than a delay.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Who can obtain a namespace secret?

- A) Also anyone who can change Deployments
- B) Only with `get secrets`
- C) Nobody
- D) Only a cluster admin

<details><summary>Answer</summary>

**A.** The secret can be mounted into a pod.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Tag `main` was overwritten, the manifest is unchanged:

- A) Pods are deleted
- B) No rollout
- C) A rollout starts by itself
- D) An error

<details><summary>Answer</summary>

**B.** The pod template is the same.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How does GitOps differ in access?

- A) Nobody needs access
- B) Not at all
- C) An in-cluster agent pulls changes
- D) The pipeline gets more rights

<details><summary>Answer</summary>

**C.** Cluster credentials stay inside.
→ [Expert theory](expert.en.md)

</details>
