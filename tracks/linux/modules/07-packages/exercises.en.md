---
title: "Exercises: Packages"
lang: en
track: linux
kind: module
doc: exercises
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Exercises: Packages

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Owner of a file

**Task:** install `tree` and find which package owns `/usr/bin/tree`.

**Expected result:** `tree: /usr/bin/tree`.

<details><summary>Hint</summary>

`apt-get update`, `apt-get install`, `dpkg -S`.

</details>

<details><summary>Solution</summary>

```bash
apt-get update -qq
apt-get install -y tree
dpkg -S /usr/bin/tree
```

</details>

## 2. 🟡 remove and purge

**Task:** install `nano`, remove it with `remove`, show the state and configuration, then run `purge`.

**Expected result:** after `remove` — `rc` and `/etc/nanorc`; after `purge` — no file.

<details><summary>Hint</summary>

`dpkg -l nano`, `ls /etc/nanorc`.

</details>

<details><summary>Solution</summary>

```bash
apt-get update -qq
apt-get install -y nano
apt-get remove -y nano
dpkg -l nano | tail -1 | cut -c1-30
ls /etc/nanorc
apt-get purge -y nano
dpkg -l nano
ls /etc/nanorc
```

</details>

## 3. 🟡 What will be installed

**Task:** simulate installing `jq` and print which packages would be added.

**Expected result:** `Inst` lines for `libonig5`, `libjq1`, `jq`.

<details><summary>Hint</summary>

`apt-get -s install`.

</details>

<details><summary>Solution</summary>

```bash
apt-get update -qq
apt-get -s install jq | grep '^Inst' | cut -d' ' -f1,2
```

</details>

## 4. 🔴 A package by file

**Task:** on Fedora install `tree`, find the package by the path `/usr/bin/tree`, then remove it.

**Expected result:** `tree-2.3.1-2.fc45.x86_64` (the version may differ), then `package tree is not installed`.

<details><summary>Hint</summary>

A `fedora:latest` container; `dnf install`, `rpm -qf`, `dnf remove`.

</details>

<details><summary>Solution</summary>

```bash
# inside: docker run --rm -it fedora:latest bash
dnf -q install -y tree
rpm -qf /usr/bin/tree
dnf -q remove -y tree
rpm -q tree
```

</details>
