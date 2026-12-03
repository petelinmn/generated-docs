---
title: "Quiz: Docker troubleshooting"
lang: en
track: docker
kind: module
doc: quiz
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Quiz: Docker troubleshooting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to start if a container is `Exited` at once?

- A) With a host reboot
- B) With `docker ps -a` and `docker logs`
- C) With a restart
- D) With deleting the image

<details><summary>Answer</summary>

**B.** The exit code and log show the cause.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Can you read a stopped container's logs?

- A) Only with `-f`
- B) Only in Compose
- C) Yes, until it is removed
- D) No

<details><summary>Answer</summary>

**C.** We saw `fatal: config missing`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `docker exec` into a crashed container give?

- A) A shell
- B) Logs
- C) A restart
- D) An error: the container is not running

<details><summary>Answer</summary>

**D.** For the image use `--entrypoint sh`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `Exited (2)` mean?

- A) The process exited with code 2
- B) Two restarts
- C) Two ports
- D) Two minutes

<details><summary>Answer</summary>

**A.** The exit code comes from `docker ps -a`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to run an image with a shell instead of its command?

- A) `docker start sh`
- B) `docker run --rm -it --entrypoint sh image`
- C) `docker exec sh`
- D) `docker logs sh`

<details><summary>Answer</summary>

**B.** This lets you look into the image.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How to confirm OOM?

- A) By image size
- B) By name
- C) `State.OOMKilled` in `docker inspect`
- D) By code 1

<details><summary>Answer</summary>

**C.** We saw `oom=true`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Is 137 always OOM?

- A) Yes
- B) Only in Compose
- C) Only on Windows
- D) No: also `kill` and a `stop` timeout

<details><summary>Answer</summary>

**D.** Check `OOMKilled`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What remains after a failed `docker run -p` with a taken port?

- A) A container in the `Created` state
- B) A running container
- C) Nothing
- D) A deleted image

<details><summary>Answer</summary>

**A.** It must be removed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does reusing a name give?

- A) Nothing
- B) `Conflict`: the name is already in use
- C) The container is overwritten
- D) The name changes itself

<details><summary>Answer</summary>

**B.** Remove the old container or change the name.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to find out what Docker's disk is used for?

- A) `docker top`
- B) `docker diff`
- C) `docker system df`
- D) `docker ps`

<details><summary>Answer</summary>

**C.** Categories: Images, Containers, Local Volumes, Build Cache.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 How does Docker record the OOM cause?

- A) The application writes to the log
- B) The registry reports it
- C) Not at all
- D) The Engine sets `OOMKilled` after the kernel kills the process

<details><summary>Answer</summary>

**D.** The limit is `memory.max` in the cgroup.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What to do if the image has no shell (`scratch`)?

- A) Use a debug image or `docker cp`
- B) `docker exec sh`
- C) Nothing can be done
- D) Delete the image

<details><summary>Answer</summary>

**A.** There is no shell in the image.
→ [Expert theory](expert.en.md)

</details>
