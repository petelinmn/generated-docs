---
title: "Quiz: Preview environments for pull requests"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Quiz: Preview environments for pull requests

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What removes a whole environment at once?

- A) Deleting the image
- B) Deleting the namespace
- C) Deleting a pod
- D) `rollout undo`

<details><summary>Answer</summary>

**B.** Everything inside goes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 On which event should the environment be removed?

- A) `release`
- B) `fork`
- C) `pull_request` of type `closed`
- D) `push`

<details><summary>Answer</summary>

**C.** Close or merge.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why `--ignore-not-found`?

- A) Deletes faster
- B) Skips permissions
- C) Finds similar ones
- D) A rerun does not fail

<details><summary>Answer</summary>

**D.** Idempotence.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a `ResourceQuota` limit?

- A) Total resources and objects of a namespace
- B) One container
- C) The whole cluster
- D) The number of pull requests

<details><summary>Answer</summary>

**A.** It applies per namespace.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Scaling beyond the quota:

- A) The namespace is deleted
- B) The command succeeds, extra pods are not created
- C) The command fails
- D) The quota grows

<details><summary>Answer</summary>

**B.** The refusal shows in events.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A quota on `requests`, a pod without them:

- A) Takes the whole quota
- B) Moves elsewhere
- C) Is not created
- D) Is created unrestricted

<details><summary>Answer</summary>

**C.** The values are mandatory.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is a bare `pr-7` tag bad for updates?

- A) Too short
- B) Forbidden in GHCR
- C) Deleted at once
- D) The manifest is unchanged, no rollout

<details><summary>Answer</summary>

**D.** The pod template is the same.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the sweep do?

- A) Removes environments without an open PR
- B) Restarts pods
- C) Closes pull requests
- D) Cleans logs

<details><summary>Answer</summary>

**A.** A safety net for missed events.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `pull_request_target` with a PR checkout dangerous?

- A) It is not
- B) Foreign code gets the base repository's secrets
- C) It is slower
- D) It cannot see the PR

<details><summary>Answer</summary>

**B.** It runs in a trusted context.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A merge conflict in a PR. The `pull_request` workflow:

- A) Resolves the conflict
- B) Deletes the branch
- C) Does not run
- D) Runs twice

<details><summary>Answer</summary>

**C.** There is no merge commit to check.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How to keep the preview pipeline from harming production?

- A) A different namespace name
- B) A pod label
- C) A timeout
- D) A separate cluster and credentials

<details><summary>Answer</summary>

**D.** Isolation must be real.
→ [Expert theory](expert.en.md)

</details>
