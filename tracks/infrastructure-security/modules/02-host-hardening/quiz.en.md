---
title: "Quiz: linux host hardening"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
status: draft
updated: 2026-12-15
---

# Quiz: linux host hardening

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What permissions must an SSH private key have?

- A) `600`
- B) `644`
- C) `777`
- D) `666`

<details><summary>Answer</summary>

**A.** Verified: `600 .ssh/id_ed25519`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What permissions does a new file get with `umask 077`?

- A) `644`
- B) `755`
- C) `600`
- D) `777`

<details><summary>Answer</summary>

**C.** Verified: `600 private`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is recommended for SSH?

- A) root sign-in by password
- B) keys, no root or passwords
- C) empty passwords
- D) all users

<details><summary>Answer</summary>

**B.** Plus limiting users and attempts.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `kernel.randomize_va_space = 2` mean?

- A) ASLR disabled
- B) firewall disabled
- C) audit off
- D) full ASLR

<details><summary>Answer</summary>

**D.** Verified by reading `sysctl`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does `auditd` do?

- A) encrypts the disk
- B) records selected kernel events
- C) installs updates
- D) blocks ports

<details><summary>Answer</summary>

**B.** The rules `-w` and `-a`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Which `PermitRootLogin` value applies in the example with `yes` above `no`?

- A) `no`
- B) both
- C) `yes`
- D) an error

<details><summary>Answer</summary>

**C.** The first value wins.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to check sshd's effective configuration?

- A) `sshd -T`
- B) `ls -l`
- C) `ping`
- D) `umask`

<details><summary>Answer</summary>

**A.** Accounts for `Include` and order.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the risk of disabling SSH passwords without testing?

- A) nothing
- B) speeds up sign-in
- C) disables the log
- D) you can lose access

<details><summary>Answer</summary>

**D.** Test keys in a separate session.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is better than "treating" servers by hand?

- A) more administrators
- B) an image and configuration as code, replacing servers
- C) disabling checks
- D) a shared password

<details><summary>Answer</summary>

**B.** Repeatability and drift checks.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does the sticky bit give on a shared directory?

- A) encryption
- B) a ban on reading
- C) only the file's owner may delete it
- D) run as root

<details><summary>Answer</summary>

**C.** `/tmp` has `1777`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `CapEff: 0000000000000000` show?

- A) the process has full root
- B) no network
- C) the process is stopped
- D) the process has no special kernel capabilities

<details><summary>Answer</summary>

**D.** Verified in `/proc/self/status`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why must a value set with `sysctl -w` be duplicated in `/etc/sysctl.d/`?

- A) otherwise it disappears after reboot
- B) otherwise it will not apply
- C) otherwise there will be an error
- D) it is not needed

<details><summary>Answer</summary>

**A.** The persistence of configuration.
→ [Expert](expert.en.md)

</details>
