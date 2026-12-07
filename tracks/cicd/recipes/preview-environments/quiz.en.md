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
updated: 2026-12-07
---

# Quiz: Preview environments for pull requests

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 On which event should the environment be removed?

- A) `fork`
- B) `pull_request` of type `closed`
- C) `push`
- D) `release`

<details><summary>Answer</summary>

**B.** Close or merge.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why `--ignore-not-found`?

- A) Skips permissions
- B) Finds similar ones
- C) A rerun does not fail
- D) Deletes faster

<details><summary>Answer</summary>

**C.** Idempotence.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a `ResourceQuota` limit?

- A) One container
- B) The whole cluster
- C) The number of pull requests
- D) Total resources and objects of a namespace

<details><summary>Answer</summary>

**D.** It applies per namespace.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Scaling beyond the quota:

- A) The command succeeds, extra pods are not created
- B) The command fails
- C) The quota grows
- D) The namespace is deleted

<details><summary>Answer</summary>

**A.** The refusal shows in events.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A quota on `requests`, a pod without them:

- A) Moves elsewhere
- B) Is not created
- C) Is created unrestricted
- D) Takes the whole quota

<details><summary>Answer</summary>

**B.** The values are mandatory.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is a bare `pr-7` tag bad for updates?

- A) Forbidden in GHCR
- B) Deleted at once
- C) The manifest is unchanged, no rollout
- D) Too short

<details><summary>Answer</summary>

**C.** The pod template is the same.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does the sweep do?

- A) Restarts pods
- B) Closes pull requests
- C) Cleans logs
- D) Removes environments without an open PR

<details><summary>Answer</summary>

**D.** A safety net for missed events.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why is `pull_request_target` with a PR checkout dangerous?

- A) Foreign code gets the base repository's secrets
- B) It is slower
- C) It cannot see the PR
- D) It is not

<details><summary>Answer</summary>

**A.** It runs in a trusted context.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A merge conflict in a PR. The `pull_request` workflow:

- A) Deletes the branch
- B) Does not run
- C) Runs twice
- D) Resolves the conflict

<details><summary>Answer</summary>

**B.** There is no merge commit to check.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to keep the preview pipeline from harming production?

- A) A pod label
- B) A timeout
- C) A separate cluster and credentials
- D) A different namespace name

<details><summary>Answer</summary>

**C.** Isolation must be real.
→ [Expert theory](expert.en.md)

</details>
