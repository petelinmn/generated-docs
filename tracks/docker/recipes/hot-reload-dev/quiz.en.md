---
title: "Quiz: Development with hot reload"
lang: en
track: docker
kind: recipe
doc: quiz
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Quiz: Development with hot reload

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you see a file edit in a container without rebuilding the image?

- A) You cannot
- B) A bind mount or Compose Watch
- C) `docker commit`
- D) Only by rebuilding

<details><summary>Answer</summary>

**B.** Both deliver the file into the container.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who reloads the application on a file change in the example?

- A) Compose
- B) The browser
- C) Flask itself in debug mode
- D) Docker

<details><summary>Answer</summary>

**C.** Docker only delivers the file.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which command starts Compose Watch?

- A) `docker compose monitor`
- B) `docker watch`
- C) `docker compose reload`
- D) `docker compose watch`

<details><summary>Answer</summary>

**D.** The rules are in `develop.watch`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the `sync` action synchronize?

- A) A host file into the container
- B) An image into a registry
- C) A volume into a volume
- D) Logs

<details><summary>Answer</summary>

**A.** Copying on an event.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is the `rebuild` action for?

- A) For the network
- B) For dependency changes
- C) For logs
- D) For ports

<details><summary>Answer</summary>

**B.** A dependency cannot be copied as a file.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a bind mount hide?

- A) Variables
- B) The network
- C) The image's files at the same path
- D) Ports

<details><summary>Answer</summary>

**C.** Mount only what is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why must `--debug` not be enabled in production?

- A) It slows the network
- B) Docker forbids it
- C) It deletes files
- D) The debugger executes code and exposes data

<details><summary>Answer</summary>

**D.** For development only.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does Compose Watch differ from a bind mount?

- A) It copies files on events and applies rules
- B) It mounts the same directory
- C) It needs no Compose
- D) It works only on Linux

<details><summary>Answer</summary>

**A.** The container files are copies.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What to do if the reloader does not notice edits on a mounted file system?

- A) Nothing
- B) Turn on polling or use Compose Watch
- C) Always restart manually
- D) Disable Docker

<details><summary>Answer</summary>

**B.** File system events do not arrive everywhere.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is the dev configuration not enough to check the image?

- A) It does not use Docker
- B) It is the same thing
- C) The image without mounting may lack the needed files
- D) It is too fast

<details><summary>Answer</summary>

**C.** A mount hides the gaps of the image.
→ [Expert theory](expert.en.md)

</details>
