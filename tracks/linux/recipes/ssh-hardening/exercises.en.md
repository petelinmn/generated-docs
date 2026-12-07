---
title: "Exercises: SSH hardening"
lang: en
track: linux
kind: recipe
doc: exercises
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Exercises: SSH hardening

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Check a value

**Task:** print the effective `LoginGraceTime`.

**Expected result:** `logingracetime 30`.

<details><summary>Hint</summary>

`sshd -T`.

</details>

<details><summary>Solution</summary>

```console
$ sshd -T | grep '^logingracetime'
logingracetime 30
```

</details>

## 2. Admit a user

**Task:** allow `deploy` to log in through the group.

**Expected result:** `deploy` is in `ssh-users`.

<details><summary>Hint</summary>

`usermod -aG`.

</details>

<details><summary>Solution</summary>

```console
$ usermod -aG ssh-users deploy
$ id -nG deploy
deploy ssh-users
```

</details>

## 3. A key fingerprint

**Task:** print the type and comment of your public key.

**Expected result:** `admin@laptop (ED25519)`.

<details><summary>Hint</summary>

`ssh-keygen -lf`.

</details>

<details><summary>Solution</summary>

```console
$ ssh-keygen -lf ~/.ssh/id_ed25519.pub | awk '{print $3, $4}'
admin@laptop (ED25519)
```

</details>
