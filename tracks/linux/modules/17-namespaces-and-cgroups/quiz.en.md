---
title: "Quiz: Namespaces and cgroups"
lang: en
track: linux
kind: module
doc: quiz
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Quiz: Namespaces and cgroups

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What decides "how much memory may be used"?

- A) sudo
- B) cgroups
- C) namespaces
- D) chroot

<details><summary>Answer</summary>

**B.** Namespaces are about visibility.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which command creates a new namespace?

- A) `chroot`
- B) `mount`
- C) `unshare`
- D) `nsenter`

<details><summary>Answer</summary>

**C.** `nsenter` enters an existing one.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where is the cgroup v2 tree?

- A) `/proc/cgroups.d`
- B) `/etc/cgroup`
- C) `/var/cgroup`
- D) `/sys/fs/cgroup`

<details><summary>Answer</summary>

**D.** It is a virtual file system.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The host name is isolated by:

- A) `uts`
- B) `ipc`
- C) `net`
- D) `mnt`

<details><summary>Answer</summary>

**A.** UTS holds the node name.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A process exceeds `memory.max` and nothing can be reclaimed. What happens?

- A) The host reboots
- B) The OOM killer kills a process in the group
- C) It slows down
- D) It gets more memory

<details><summary>Answer</summary>

**B.** The soft limit is `memory.high`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A process exceeds its CPU quota. What happens?

- A) It gets SIGTERM
- B) The quota grows
- C) It waits for the next period
- D) It is killed

<details><summary>Answer</summary>

**C.** CPU is a compressible resource.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does writing a PID into `cgroup.procs` do?

- A) Kills it
- B) Sets a limit
- C) Creates a namespace
- D) Moves the process into the group

<details><summary>Answer</summary>

**D.** Children inherit the group.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which systemd setting maps to `memory.max`?

- A) `MemoryMax=`
- B) `LimitAS=`
- C) `Nice=`
- D) `TasksMax=`

<details><summary>Answer</summary>

**A.** `TasksMax` is `pids.max`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `unshare --pid bash` without `--fork` results in:

- A) A reboot
- B) Fork errors after the first child exits
- C) Full isolation
- D) bash itself getting PID 1

<details><summary>Answer</summary>

**B.** The first child becomes the namespace's init and exits.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Root inside a user namespace can:

- A) Read the host's `/etc/shadow`
- B) Load kernel modules
- C) Manage only resources of its own namespaces
- D) Do anything on the host

<details><summary>Answer</summary>

**C.** Outside it is an ordinary UID.
→ [Expert theory](expert.en.md)

</details>
