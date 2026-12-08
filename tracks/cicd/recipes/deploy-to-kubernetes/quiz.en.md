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
updated: 2026-12-08
---

# Quiz: Deploying to Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `kubectl apply -k` do?

- A) Only validates
- B) Applies a Kustomize build
- C) Deletes a namespace
- D) Builds an image

<details><summary>Answer</summary>

**B.** `-k` takes a kustomization directory.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How does the pipeline learn of success?

- A) `kubectl version`
- B) It cannot
- C) `rollout status`
- D) The `apply` code is enough

<details><summary>Answer</summary>

**C.** `apply` does not wait.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where to set 3 replicas for production only?

- A) In the base
- B) In the Service
- C) In the Dockerfile
- D) In the overlay

<details><summary>Answer</summary>

**D.** Differences live in overlays.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `rollout undo` do?

- A) Restores the previous pod template
- B) Reverts git
- C) Deletes the Deployment
- D) Rolls back the database

<details><summary>Answer</summary>

**A.** Only the cluster object.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The image cannot be pulled, `maxUnavailable: 0`:

- A) The cluster crashes
- B) The old version keeps serving
- C) All pods are removed
- D) Automatic rollback

<details><summary>Answer</summary>

**B.** The new pods never become ready.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `kubectl diff` under `set -e`:

- A) Changes the cluster
- B) Needs root
- C) Aborts the script when there are differences
- D) Always 0

<details><summary>Answer</summary>

**C.** Code 1 is not an error in meaning.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--dry-run=server` check?

- A) That the app starts
- B) That the image exists
- C) Dockerfile syntax
- D) Validation and admission on the server

<details><summary>Answer</summary>

**D.** Nothing is stored or started.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `cancel-in-progress: false`?

- A) Not to interrupt a running rollout
- B) To speed up the queue
- C) To allow parallelism
- D) To cancel old ones

<details><summary>Answer</summary>

**A.** A half rollout is worse than a delay.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Who can obtain a namespace secret?

- A) Only a cluster admin
- B) Also anyone who can change Deployments
- C) Only with `get secrets`
- D) Nobody

<details><summary>Answer</summary>

**B.** The secret can be mounted into a pod.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Tag `main` was overwritten, the manifest is unchanged:

- A) An error
- B) Pods are deleted
- C) No rollout
- D) A rollout starts by itself

<details><summary>Answer</summary>

**C.** The pod template is the same.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How does GitOps differ in access?

- A) The pipeline gets more rights
- B) Nobody needs access
- C) Not at all
- D) An in-cluster agent pulls changes

<details><summary>Answer</summary>

**D.** Cluster credentials stay inside.
→ [Expert theory](expert.en.md)

</details>
