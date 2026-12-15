---
title: "Quiz: container security"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
status: draft
updated: 2026-12-15
---

# Quiz: container security

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a container from Linux's point of view?

- A) a virtual machine
- B) a process isolated on a shared kernel
- C) a separate kernel
- D) a file

<details><summary>Answer</summary>

**B.** A shared kernel.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which mechanism limits PID and network visibility?

- A) cgroups
- B) seccomp
- C) capabilities
- D) namespaces

<details><summary>Answer</summary>

**D.** Verified with `unshare`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `--cap-drop=ALL` do?

- A) drops all capabilities
- B) deletes the image
- C) closes the network
- D) enables root

<details><summary>Answer</summary>

**A.** Then only the needed ones are added.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What must a Dockerfile have for a safe run?

- A) `USER root`
- B) `ADD` by URL
- C) a non-root `USER`
- D) `ENV` with a token

<details><summary>Answer</summary>

**C.** The linter catches `runs as root`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is bad about the `latest` tag?

- A) too new
- B) mutable, the build is not reproducible
- C) cannot be downloaded
- D) encrypted

<details><summary>Answer</summary>

**B.** Pin by digest.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why must the Docker socket not be mounted?

- A) it is big
- B) it is slow
- C) gives control of the daemon — root on the host
- D) it is encrypted

<details><summary>Answer</summary>

**C.** An escape in one line.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why a multi-stage build?

- A) tools do not reach the final image
- B) speeds up the network
- C) encrypts layers
- D) replaces the scanner

<details><summary>Answer</summary>

**A.** A smaller attack surface.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does rootless mode give?

- A) faster images
- B) encryption
- C) fewer ports
- D) an escape gives ordinary user rights

<details><summary>Answer</summary>

**D.** UID mapping.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What to do for untrusted code?

- A) an ordinary container
- B) a sandbox with a separate kernel
- C) run as root
- D) disable seccomp

<details><summary>Answer</summary>

**B.** gVisor, Kata.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 A secret was removed in a later image layer. Result?

- A) gone entirely
- B) remains in the image
- C) encrypted
- D) moved to ENV

<details><summary>Answer</summary>

**C.** Layers are immutable.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `CapEff: 000001ffffffffff` show in `unshare -U -r`?

- A) an ordinary user
- B) an empty set
- C) an error
- D) a full capability set in the user namespace

<details><summary>Answer</summary>

**D.** They act only over the namespace's resources.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does the `no_new_privs` flag do?

- A) forbids `execve` from raising rights via setuid
- B) disables the network
- C) hides processes
- D) limits memory

<details><summary>Answer</summary>

**A.** Inherited by descendants.
→ [Expert](expert.en.md)

</details>
