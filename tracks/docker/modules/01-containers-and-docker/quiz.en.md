---
title: "Quiz: Containers and Docker"
lang: en
track: docker
kind: module
doc: quiz
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Quiz: Containers and Docker

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a container differ from a virtual machine?

- A) It requires a hypervisor
- B) It uses the host kernel, there is no kernel of its own
- C) It runs its own kernel
- D) It works only on a Linux host without a VM

<details><summary>Answer</summary>

**B.** A container is an isolated process on a shared kernel; a VM runs a guest kernel.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 When does a container go to `exited`?

- A) When the terminal is closed
- B) When the image runs out
- C) When the main process finished
- D) After 10 minutes of idleness

<details><summary>Answer</summary>

**C.** A container's life is the life of PID 1.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `docker run --rm alpine:3.20 ps` print?

- A) All host processes
- B) An empty line
- C) An error: no ps command
- D) Only the `ps` process with PID 1

<details><summary>Answer</summary>

**D.** The PID namespace hides other processes.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `-p 18081:80` do?

- A) Host port 18081 → container port 80
- B) Host port 80 → container port 18081
- C) Opens both ports in the container
- D) Sets a connection limit

<details><summary>Answer</summary>

**A.** The format is `host:container`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to run one more command in a running container?

- A) `docker logs`
- B) `docker exec`
- C) `docker run` with the same name
- D) `docker start`

<details><summary>Answer</summary>

**B.** `exec` works in an existing container, `run` creates a new one.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does exit code 137 mean?

- A) Command not found
- B) Success
- C) SIGKILL: 128 + 9
- D) SIGTERM: 128 + 15

<details><summary>Answer</summary>

**C.** 137 is killed by signal 9; 143 is SIGTERM, 127 is command not found.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--memory=64m` write into the cgroup?

- A) `memory.max = 64000000`
- B) `memory.max = 64`
- C) Nothing, it is only a hint
- D) `memory.max = 67108864`

<details><summary>Answer</summary>

**D.** 64 × 1024 × 1024 = 67108864 — we read it inside the container.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does `unless-stopped` differ from `always`?

- A) It does not bring back a manually stopped container
- B) It does not restart on failure
- C) It restarts only once
- D) No difference

<details><summary>Answer</summary>

**A.** Both survive a daemon restart, but `unless-stopped` respects a manual stop.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Do files written into a container remain after `docker rm`?

- A) Yes, if `-d` was used
- B) No, the writable layer is deleted
- C) Yes, in the image
- D) Yes, on the host

<details><summary>Answer</summary>

**B.** Data must be kept in volumes.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What happens on `docker rm` of a running container?

- A) The container restarts
- B) Only the image is removed
- C) An error: container is running
- D) The container is removed

<details><summary>Answer</summary>

**C.** You need `stop` or `rm -f`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Which namespace is responsible for `--hostname`?

- A) pid
- B) mnt
- C) net
- D) uts

<details><summary>Answer</summary>

**D.** UTS holds the host and domain name.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which component creates namespaces and cgroups for a container?

- A) `runc` (requested by `containerd`)
- B) the `docker` CLI
- C) The image registry
- D) The image itself

<details><summary>Answer</summary>

**A.** CLI → `dockerd` → `containerd` → `runc`.
→ [Expert theory](expert.en.md)

</details>
