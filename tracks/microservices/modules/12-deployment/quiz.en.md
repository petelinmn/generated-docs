---
title: "Quiz: Deploying microservices"
lang: en
track: microservices
kind: module
doc: quiz
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Deploying microservices

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a rolling update do when health degrades?

- A) Keeps replacing
- B) Stops
- C) Deletes the cluster
- D) Restarts the database

<details><summary>Answer</summary>

**B.** So the remaining instances stay on the working version.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does blue-green work?

- A) One set, updated instance by instance
- B) Two sets, traffic is switched entirely
- C) A small share of traffic to the new version
- D) Only a feature flag

<details><summary>Answer</summary>

**B.** Rollback is switching back.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a canary?

- A) Database monitoring
- B) A small share of traffic to the new version with metric comparison
- C) An image type
- D) A protocol

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a feature flag give?

- [ ] A) Enable a feature without deployment
- [ ] B) Switch it off instantly on problems
- [ ] C) Replace tests
- [ ] D) Enable by user group

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is expand/contract?

- A) Image compression
- B) A staged compatible migration: add the new, switch, remove the old
- C) Scaling
- D) A canary

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why a readiness probe during an update?

- A) For logs
- B) So a new instance gets no traffic until ready
- C) For encryption
- D) For building

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When is a release flag removed?

- A) Never
- B) After full enablement and confirmed stability
- C) Immediately
- D) Before the release

<details><summary>Answer</summary>

**B.** Otherwise conditional code accumulates.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is GitOps?

- A) A version control system
- B) The desired environment state in Git, an operator brings the cluster to it
- C) A testing method
- D) A protocol

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is rolling back code not always safe?

- A) It is slow
- B) The new version could have written data in a new format
- C) A restart is needed
- D) It is expensive

<details><summary>Answer</summary>

**B.** Rolling back data is harder than rolling back code.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a canary need observability and enough traffic?

<details><summary>Answer</summary>

The decision is made by comparing the metrics of the new and stable versions. Without metrics there is nothing to compare, and on small traffic the difference is statistically invisible.

→ [Expert](expert.en.md)

</details>
