---
title: "Exercises: Security"
lang: en
track: linux
kind: module
doc: exercises
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Exercises: Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Targeted sudo

**Task:** allow user `ops` only `systemctl status ssh` and check the rule syntax.

**Expected result:** `parsed OK`.

<details><summary>Hint</summary>

the full path to `systemctl`.

</details>

<details><summary>Solution</summary>

```console
$ echo 'ops ALL=(root) NOPASSWD: /usr/bin/systemctl status ssh' > /lab/ops && visudo -cf /lab/ops
/lab/ops: parsed OK
```

</details>

## 2. Find risky permissions

**Task:** find world-writable files in `/lab`.

**Expected result:** a list of paths.

<details><summary>Hint</summary>

`find -perm -0002`.

</details>

<details><summary>Solution</summary>

```console
$ touch /lab/open.cfg && chmod 666 /lab/open.cfg
$ find /lab -type f -perm -0002
/lab/open.cfg
```

</details>

## 3. A private file

**Task:** create a file readable only by its owner without calling `chmod`.

**Expected result:** mode 600.

<details><summary>Hint</summary>

`umask`.

</details>

<details><summary>Solution</summary>

```console
$ (umask 077; echo secret > /lab/token); stat -c '%a' /lab/token
600
```

</details>
