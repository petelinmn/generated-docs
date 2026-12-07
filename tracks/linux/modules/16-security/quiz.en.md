---
title: "Quiz: Security"
lang: en
track: linux
kind: module
doc: quiz
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Quiz: Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which user should a service use?

- A) One shared by all services
- B) A dedicated system user without a shell
- C) root
- D) The administrator

<details><summary>Answer</summary>

**B.** A breach of one service does not open the rest.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to check a sudoers file?

- A) `bash -n`
- B) `sshd -t`
- C) `visudo -cf`
- D) `sudo -k`

<details><summary>Answer</summary>

**C.** `-c` checks, `-f` names the file.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `PasswordAuthentication no` disable?

- A) All logins
- B) sudo
- C) Local login
- D) SSH password login

<details><summary>Answer</summary>

**D.** Keys remain.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which command shows listening ports?

- A) `ss -tulnp`
- B) `ps aux`
- C) `df -h`
- D) `visudo`

<details><summary>Answer</summary>

**A.** `ss` replaces netstat.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Mode bit `4000` on a file is:

- A) immutable
- B) SUID
- C) sticky
- D) SGID

<details><summary>Answer</summary>

**B.** SGID is 2000, sticky 1000.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to let a program use port 80 without SUID?

- A) `chown root`
- B) `umask 000`
- C) `setcap cap_net_bind_service=+ep`
- D) `chmod 777`

<details><summary>Answer</summary>

**C.** Just one capability.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 SELinux blocks a service. What to do?

- A) Disable SELinux
- B) Set 777
- C) Run as root
- D) Read the denial and fix the label or policy

<details><summary>Answer</summary>

**D.** File permissions are beside the point.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does fail2ban do?

- A) Blocks addresses after repeated failures in logs
- B) Encrypts the disk
- C) Updates packages
- D) Changes passwords

<details><summary>Answer</summary>

**A.** Rules live in jails.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The rule `deploy ALL=(root) NOPASSWD: /usr/bin/find` is dangerous because:

- A) A full path is needed
- B) `find -exec` runs any command as root
- C) `find` deletes sudoers on its own
- D) `NOPASSWD` is forbidden

<details><summary>Answer</summary>

**B.** This is full root.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 ufw denies a port, yet a container published with `-p` is reachable. Why?

- A) The port is encrypted
- B) DNS cache
- C) Docker adds its own rules bypassing ufw chains
- D) ufw is off

<details><summary>Answer</summary>

**C.** Publish on 127.0.0.1 or configure the DOCKER-USER chain.
→ [Expert theory](expert.en.md)

</details>
