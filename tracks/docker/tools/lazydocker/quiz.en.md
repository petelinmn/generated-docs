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
updated: 2026-12-08
---

# Quiz: lazydocker

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is lazydocker?

- A) A linter
- B) A terminal UI over Docker
- C) A Docker Engine replacement
- D) Registry

<details><summary>Answer</summary>

**B.** It talks to the same daemon.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which panel is on key `4`?

- A) Networks
- B) Services
- C) Images
- D) Volumes

<details><summary>Answer</summary>

**C.** Project, services, containers, images.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The `m` key on a container:

- A) Memory
- B) Move
- C) Removal menu
- D) Logs

<details><summary>Answer</summary>

**D.** It shows logs.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to filter a list?

- A) `/`
- B) `?`
- C) `f`
- D) `Tab`

<details><summary>Answer</summary>

**A.** Like a search.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Where do custom commands live?

- A) In `PATH`
- B) `customCommands` in `config.yml`
- C) In `compose.yaml`
- D) In the `Dockerfile`

<details><summary>Answer</summary>

**B.** Run with `c`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `docker compose down` without `-v`:

- A) Removes images
- B) Only stops
- C) Keeps volumes
- D) Removes volumes

<details><summary>Answer</summary>

**C.** Data survives.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A stopped container after `stop`:

- A) Is removed
- B) Keeps running
- C) Became an image
- D) Exists, shown with `-a`

<details><summary>Answer</summary>

**D.** Removal is separate.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What is risky about prune from the UI?

- A) It affects all unused objects
- B) It removes Docker
- C) Nothing
- D) Only the current project

<details><summary>Answer</summary>

**A.** It is not scoped to the project.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `volume prune` without `-a` remove?

- A) Volumes in use
- B) Only unused anonymous volumes
- C) All volumes
- D) Only named ones

<details><summary>Answer</summary>

**B.** Named ones need `-a`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Running lazydocker in a container requires:

- A) Nothing
- B) A separate daemon
- C) The Docker socket
- D) Only host networking

<details><summary>Answer</summary>

**C.** That grants broad power.
→ [Expert theory](expert.en.md)

</details>
