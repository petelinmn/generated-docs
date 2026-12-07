---
title: "Quiz: lazydocker"
lang: en
track: docker
kind: library
doc: quiz
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Quiz: lazydocker

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which panel is on key `4`?

- A) Services
- B) Images
- C) Volumes
- D) Networks

<details><summary>Answer</summary>

**B.** Project, services, containers, images.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The `m` key on a container:

- A) Move
- B) Removal menu
- C) Logs
- D) Memory

<details><summary>Answer</summary>

**C.** It shows logs.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to filter a list?

- A) `?`
- B) `f`
- C) `Tab`
- D) `/`

<details><summary>Answer</summary>

**D.** Like a search.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Where do custom commands live?

- A) `customCommands` in `config.yml`
- B) In `compose.yaml`
- C) In the `Dockerfile`
- D) In `PATH`

<details><summary>Answer</summary>

**A.** Run with `c`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `docker compose down` without `-v`:

- A) Only stops
- B) Keeps volumes
- C) Removes volumes
- D) Removes images

<details><summary>Answer</summary>

**B.** Data survives.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A stopped container after `stop`:

- A) Keeps running
- B) Became an image
- C) Exists, shown with `-a`
- D) Is removed

<details><summary>Answer</summary>

**C.** Removal is separate.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 What is risky about prune from the UI?

- A) It removes Docker
- B) Nothing
- C) Only the current project
- D) It affects all unused objects

<details><summary>Answer</summary>

**D.** It is not scoped to the project.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `volume prune` without `-a` remove?

- A) Only unused anonymous volumes
- B) All volumes
- C) Only named ones
- D) Volumes in use

<details><summary>Answer</summary>

**A.** Named ones need `-a`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Running lazydocker in a container requires:

- A) A separate daemon
- B) The Docker socket
- C) Only host networking
- D) Nothing

<details><summary>Answer</summary>

**B.** That grants broad power.
→ [Expert theory](expert.en.md)

</details>
