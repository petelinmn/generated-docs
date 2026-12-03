---
title: "Quiz: Docker internals"
lang: en
track: docker
kind: module
doc: quiz
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Quiz: Docker internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which component creates namespaces and cgroups?

- A) The image
- B) `runc`
- C) the `docker` CLI
- D) The registry

<details><summary>Answer</summary>

**B.** CLI → `dockerd` → `containerd` → `runc`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What file system is the container root?

- A) `tmpfs`
- B) `ntfs`
- C) `overlay`
- D) `ext4` from the image

<details><summary>Answer</summary>

**C.** Image layers + a writable layer.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `/proc/self/cgroup` show in a container on cgroup v2?

- A) All host cgroups
- B) Empty
- C) The image name
- D) `0::/`

<details><summary>Answer</summary>

**D.** The container sees its cgroup as the root.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How many namespace links did we see in `/proc/self/ns`?

- A) 10: from `cgroup` to `uts`
- B) 2
- C) 1
- D) 100

<details><summary>Answer</summary>

**A.** Including `pid_for_children` and `time_for_children`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is OCI?

- A) A file system
- B) Open specifications of images, runtime and distribution
- C) An image registry
- D) An orchestrator

<details><summary>Answer</summary>

**B.** The specifications are used by Docker, Podman, containerd.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What do containers with `--network container:learn-a` share?

- A) The file system
- B) Processes
- C) The net namespace
- D) The host name

<details><summary>Answer</summary>

**C.** `uts` stayed different.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why did `unshare --pid` fail in an ordinary container?

- A) No such utility
- B) Not enough memory
- C) The network is off
- D) No `CAP_SYS_ADMIN`; seccomp forbids the call

<details><summary>Answer</summary>

**D.** It worked with `--privileged` in a disposable container.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens first after `docker run`?

- A) A request to the `dockerd` API
- B) `runc` starts the process
- C) The overlay is created
- D) seccomp is applied

<details><summary>Answer</summary>

**A.** Then `containerd`, then `runc`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does the container's main process get?

- A) A random PID
- B) PID 1 in its own namespace
- C) The host PID
- D) PID 0

<details><summary>Answer</summary>

**B.** So SIGTERM handling matters.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why avoid `--privileged` on a shared machine?

- A) It enlarges the image
- B) It breaks DNS
- C) It removes key isolation barriers
- D) It slows the network

<details><summary>Answer</summary>

**C.** The container gets almost all host rights.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is the shim between `containerd` and `runc`?

- A) A network driver
- B) An image type
- C) A registry
- D) An intermediary process that lets the daemon restart without stopping containers

<details><summary>Answer</summary>

**D.** It keeps the container process independent of the daemon.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 In overlayfs, what is `upperdir`?

- A) The container's writable layer
- B) The image layers
- C) The log directory
- D) The network

<details><summary>Answer</summary>

**A.** `lowerdir` is the read-only image layers.
→ [Expert theory](expert.en.md)

</details>
