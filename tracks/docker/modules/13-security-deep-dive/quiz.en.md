---
title: "Quiz: Docker security: deep dive"
lang: en
track: docker
kind: module
doc: quiz
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Quiz: Docker security: deep dive

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `NoNewPrivs` with `--security-opt no-new-privileges`?

- A) Undefined
- B) 1
- C) 0
- D) 2

<details><summary>Answer</summary>

**B.** Without the flag it was `0`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `Seccomp: 2` mean?

- A) Two profiles
- B) An error
- C) A seccomp filter is applied
- D) Seccomp is off

<details><summary>Answer</summary>

**C.** 0 is off, 1 is strict, 2 is filter.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `--pids-limit` protect against?

- A) Secret leaks
- B) DNS spoofing
- C) Big images
- D) A "fork bomb"

<details><summary>Answer</summary>

**D.** Spawning processes hits the limit.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is a container a VM-grade security boundary?

- A) No: the kernel is shared
- B) Yes
- C) Only with `--rm`
- D) Only on Linux

<details><summary>Answer</summary>

**A.** For untrusted code — a sandbox or a VM.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is defense in depth?

- A) Only limits
- B) Several independent barriers
- C) One strong flag
- D) Only scanning

<details><summary>Answer</summary>

**B.** Bypassing one does not open everything.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why could a non-root process listen on port 80?

- A) Seccomp allowed it
- B) Port 80 is unprotected
- C) `ip_unprivileged_port_start=0` in the container
- D) It became root

<details><summary>Answer</summary>

**C.** We read the value `0`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is dangerous about mounting `docker.sock`?

- A) Slows Docker
- B) Nothing
- C) Blocks the network
- D) Equivalent to root on the host

<details><summary>Answer</summary>

**D.** A privileged container can be started.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is needed for `unshare` besides seccomp permission?

- A) `CAP_SYS_ADMIN`
- B) `--rm`
- C) More memory
- D) `-p`

<details><summary>Answer</summary>

**A.** Without it the call is rejected.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to run CI builds more safely?

- A) Disable limits
- B) An isolated daemon instead of the host `docker.sock`
- C) Forward `docker.sock`
- D) `--privileged` everywhere

<details><summary>Answer</summary>

**B.** DinD, rootless or a remote builder.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to avoid leaving a secret in an image?

- A) `ENV`
- B) `COPY`
- C) Build secrets `--mount=type=secret`
- D) `ARG`

<details><summary>Answer</summary>

**C.** The rest stays in metadata or layers.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Can `NoNewPrivs` be reset?

- A) Yes, with `unset`
- B) Yes, by restarting the daemon
- C) Yes, `--cap-add`
- D) No: it is inherited and irreversible

<details><summary>Answer</summary>

**D.** It is a process state bit.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why may seccomp results differ on Docker Desktop?

- A) Containers run in a Linux VM with its own configuration
- B) Seccomp does not exist on Windows
- C) It is a bug
- D) There are no differences

<details><summary>Answer</summary>

**A.** Check on the target platform.
→ [Expert theory](expert.en.md)

</details>
