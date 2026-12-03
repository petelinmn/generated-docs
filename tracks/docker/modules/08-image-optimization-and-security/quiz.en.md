---
title: "Quiz: Image optimization and security"
lang: en
track: docker
kind: module
doc: quiz
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Quiz: Image optimization and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which user does a container process run as by default?

- A) The host user
- B) root
- C) nobody
- D) guest

<details><summary>Answer</summary>

**B.** We saw `uid=0(root)`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to change the user in an image?

- A) With the `-p` flag
- B) Impossible
- C) With the `USER` instruction
- D) With `LOGIN`

<details><summary>Answer</summary>

**C.** A numeric UID is better.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens when writing to `/f` with `--read-only`?

- A) The file is created
- B) The container crashes silently
- C) The file goes to the host
- D) `Read-only file system`

<details><summary>Answer</summary>

**D.** Temporary files need `--tmpfs`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which image is the smallest?

- A) `alpine:3.20` (4 MB)
- B) `python:3.12-slim` (43 MB)
- C) `python:3.12-alpine` (18 MB)
- D) All the same

<details><summary>Answer</summary>

**A.** Sizes are from `docker image inspect`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why a numeric UID in `USER`?

- A) It hides the process
- B) It does not depend on the name existing in `/etc/passwd`
- C) It is faster
- D) It is mandatory

<details><summary>Answer</summary>

**B.** A name cannot be resolved everywhere.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `--cap-drop ALL` do?

- A) Disables the network
- B) Enables `--privileged`
- C) Removes all kernel capabilities
- D) Deletes all files

<details><summary>Answer</summary>

**C.** `CapEff` became zero.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is dangerous about mounting `docker.sock` into a container?

- A) Slows Docker
- B) Nothing
- C) Blocks the network
- D) Equivalent to root on the host

<details><summary>Answer</summary>

**D.** Through the API a privileged container can be started.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `no-new-privileges` do?

- A) Forbids gaining new rights, e.g. through setuid
- B) Forbids networking
- C) Forbids writing
- D) Removes root

<details><summary>Answer</summary>

**A.** It is a `--security-opt` option.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is best as the starting point for rights?

- A) Disable seccomp
- B) Not root + `--cap-drop ALL` + `--read-only`, add what is needed
- C) `--privileged`
- D) Unrestricted root

<details><summary>Answer</summary>

**B.** The principle of least privilege.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why scan images?

- A) Compress layers
- B) Check a port size
- C) To find known vulnerabilities in packages
- D) Speed up start

<details><summary>Answer</summary>

**C.** And rebuild the image in time.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does `CapEff` in `/proc/self/status` show?

- A) The cache size
- B) The number of processes
- C) The memory limit
- D) The process's effective capabilities

<details><summary>Answer</summary>

**D.** With `--cap-drop ALL` the value is zero.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does user namespace remap do?

- A) Maps container root to an ordinary host user
- B) Changes the host name
- C) Encrypts volumes
- D) Removes UID 0

<details><summary>Answer</summary>

**A.** Off by default.
→ [Expert theory](expert.en.md)

</details>
