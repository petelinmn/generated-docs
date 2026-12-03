---
title: "Exercises: Users and groups"
lang: en
track: linux
kind: module
doc: exercises
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Exercises: Users and groups

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 A new user

**Task:** create user `ann` with a home directory and the bash shell and show its entry.

**Expected result:** `ann:x:1001:1001::/home/ann:/bin/bash`.

<details><summary>Hint</summary>

`useradd -m -s`, `getent passwd`.

</details>

<details><summary>Solution</summary>

```bash
useradd -m -s /bin/bash ann
getent passwd ann
```

</details>

## 2. 🟡 A project group

**Task:** create group `devs`, add `ann` and show the group's members.

**Expected result:** `devs:x:1002:ann`.

<details><summary>Hint</summary>

`groupadd`, `usermod -aG`, `getent group`.

</details>

<details><summary>Solution</summary>

```bash
groupadd devs
usermod -aG devs ann
getent group devs
```

</details>

## 3. 🟡 Losing a group

**Task:** reproduce losing the `sudo` group because of `usermod -G` without `-a`.

**Expected result:** after the second `id` there is no `sudo` group.

<details><summary>Hint</summary>

Add the user to `sudo` and `devs`, then run `usermod -G devs`.

</details>

<details><summary>Solution</summary>

```bash
usermod -aG sudo ann
usermod -aG devs ann
id ann
usermod -G devs ann
id ann
```

</details>

## 4. 🔴 A safe sudo rule

**Task:** create a rule allowing `ann` only `/usr/bin/id` without a password, check it and run it.

**Expected result:** `parsed OK` and `root`.

<details><summary>Hint</summary>

A file in `/etc/sudoers.d/` with mode 440, `visudo -c`, `su ann -c`.

</details>

<details><summary>Solution</summary>

```bash
apt-get install -y sudo
echo 'ann ALL=(root) NOPASSWD: /usr/bin/id -un' > /etc/sudoers.d/ann
chmod 440 /etc/sudoers.d/ann
visudo -c
su ann -c 'sudo -n /usr/bin/id -un'
```

</details>
