---
title: "Exercises: linux host hardening"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
status: draft
updated: 2026-12-15
---

# Exercises: linux host hardening

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Permissions

Create a file with `600` and a directory with `700` and check with `stat -c '%a %n'`.

<details><summary>Hint</summary>

`umask 077` or `chmod`.

</details>

<details><summary>Solution</summary>

`umask 077; touch f; mkdir d; stat -c '%a %n' f d` → `600 f`, `700 d`.

</details>

## 2. Auditing sshd

Run the audit on a configuration with `PermitRootLogin yes` and `MaxAuthTries 6`. What does it return?

<details><summary>Hint</summary>

Two findings.

</details>

<details><summary>Solution</summary>

`permitrootlogin: yes (want no)` and `maxauthtries: 6 > 3` (plus "not set" for options that are absent).

</details>

## 3. Kernel parameters

Read `kernel.dmesg_restrict` and decide whether to change it and how to persist it.

<details><summary>Hint</summary>

`sysctl`, `/etc/sysctl.d`.

</details>

<details><summary>Solution</summary>

If `0`, set `1`: `sysctl -w kernel.dmesg_restrict=1` and a line in the file `/etc/sysctl.d/90-hardening.conf` so that it survives a reboot.

</details>

## 4. Setuid

How to find setuid programs and what to do with them?

<details><summary>Hint</summary>

`find -perm -4000`.

</details>

<details><summary>Solution</summary>

`find / -xdev -perm -4000 -type f`; compare with a reference list, remove extras (`chmod u-s`) or remove the package.

</details>
