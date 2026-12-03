---
title: "Quiz: Docker Compose"
lang: en
track: docker
kind: module
doc: quiz
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Quiz: Docker Compose

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the default network of the project `learn-compose` called?

- A) `learn-net`
- B) `learn-compose_default`
- C) `bridge`
- D) `default`

<details><summary>Answer</summary>

**B.** We saw `Network learn-compose_default Created`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `docker compose down -v` do?

- A) Removes images
- B) Nothing
- C) Removes the project's containers, networks and volumes
- D) Only stops

<details><summary>Answer</summary>

**C.** Without `-v` volumes stay.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does service `web` reach `writer`?

- A) By `localhost`
- B) Only by IP
- C) It cannot
- D) By the service name `writer`

<details><summary>Answer</summary>

**D.** DNS works in the project network.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which command is correct?

- A) `docker compose up -d`
- B) `docker-compose-up`
- C) `docker up compose`
- D) `compose docker up`

<details><summary>Answer</summary>

**A.** Compose v2+ is the `docker compose` plugin.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `docker compose config` show?

- A) Host ports
- B) The resulting configuration
- C) Logs
- D) Images

<details><summary>Answer</summary>

**B.** It substitutes variables and merges files.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does the short `depends_on: [db]` do?

- A) Restarts `db`
- B) Publishes `db`'s port
- C) Sets the start order, does not wait for readiness
- D) Waits for `db` to be ready

<details><summary>Answer</summary>

**C.** `service_healthy` is needed to wait.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to set a default for a variable?

- A) `$VAR=default`
- B) `VAR||default`
- C) `%VAR%`
- D) `${VAR:-default}`

<details><summary>Answer</summary>

**D.** Variables come from the environment and `.env`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `compose.override.yaml` do?

- A) Is merged with `compose.yaml` automatically
- B) Is ignored
- C) Replaces the file entirely
- D) Starts a second project

<details><summary>Answer</summary>

**A.** Fits development settings.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What are profiles for?

- A) For logs
- B) To start some services only on demand
- C) For access rights
- D) For CPU limits

<details><summary>Answer</summary>

**B.** `--profile debug`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is wrong with a `.env` with secrets in the repository?

- A) It slows the build
- B) Nothing
- C) Secrets end up in the repository history
- D) Compose does not read it

<details><summary>Answer</summary>

**C.** Add `.env` to `.gitignore`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 How does Compose find a project's resources?

- A) By folder name
- B) By port
- C) By image
- D) By `com.docker.compose.*` labels

<details><summary>Answer</summary>

**D.** We filtered `docker ps` by the project label.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does a repeated `docker compose up` do with no changes?

- A) Leaves the running services as they are
- B) Recreates everything
- C) Removes volumes
- D) Fails with an error

<details><summary>Answer</summary>

**A.** Only changed services are recreated.
→ [Expert theory](expert.en.md)

</details>
