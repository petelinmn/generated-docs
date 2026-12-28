---
title: "Quiz: Organisation and Conway's law"
lang: en
track: microservices
kind: module
doc: quiz
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Organisation and Conway's law

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does Conway's law state?

- A) Systems are always faster than monoliths
- B) A system's structure copies the communication structure of the organisation designing it
- C) Teams need shared code
- D) Databases must be shared

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the inverse Conway manoeuvre?

- A) A release rollback
- B) Designing teams to get the desired architecture
- C) Merging services
- D) Removing a team

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why are teams by layers bad with microservices?

- A) Cheaper
- B) Every feature needs several teams: handoffs and queues
- C) Cannot test
- D) Cannot deploy

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the principle "you build it, you run it" include?

- [ ] A) Deployment
- [ ] B) Monitoring
- [ ] C) On-call
- [ ] D) Handing operation to another team

<details><summary>Answer</summary>

**A, B, C.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What limits the number of services a team owns?

- A) Image size
- B) Cognitive load
- C) Language version
- D) Logo colour

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a platform team do?

- A) Accepts deployment requests
- B) Provides self-service tools to other teams
- C) Writes business logic
- D) Reviews all changes

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does permanent collaboration between all teams mean?

- A) Healthy work
- B) Wrong boundaries: too many joint changes
- C) No problems
- D) An excessive platform

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to reduce queues for changes in another team's service?

- A) Forbid changes
- B) Accept pull requests while the owner keeps the decision
- C) Give the service to everyone
- D) Merge all teams

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a reorganisation without changing code and data not work?

- A) People resist
- B) The real links remain, and the structure returns to the actual one
- C) It is forbidden
- D) A service mesh is needed

<details><summary>Answer</summary>

**B.**

→ [Expert](expert.en.md)

</details>

## 10. 🔴 When are microservices not justified organisationally?

<details><summary>Answer</summary>

When there is one small team: the costs of a distributed system (deployment, observability, consistency) do not pay off with independence that has nobody to use it. A modular monolith is enough.

→ [Expert](expert.en.md)

</details>
