---
title: "Exercises: The disk is full"
lang: en
track: linux
kind: recipe
doc: exercises
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Exercises: The disk is full

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. The three largest files

**Task:** print the largest files in `/mnt/data`.

**Expected result:** lines with sizes.

<details><summary>Hint</summary>

`find -printf '%s %p'`.

</details>

<details><summary>Solution</summary>

```console
$ find /mnt/data -xdev -type f -printf '%s %p\n' | sort -rn | head -3
12582912 /mnt/data/cache/blob.bin
8388608 /mnt/data/under/old.bin
1048576 /mnt/data/app/db
```

</details>

## 2. A fill threshold

**Task:** write a check printing `ALERT` when `/mnt/data` is over 1% full.

**Expected result:** `ALERT` with the percentage.

<details><summary>Hint</summary>

`df --output=pcent`.

</details>

<details><summary>Solution</summary>

```console
$ p=$(df --output=pcent /mnt/data | tail -1 | tr -dc '0-9'); [ "$p" -gt 1 ] && echo "ALERT ${p}%" || echo ok
ALERT 43%
```

</details>

## 3. Old copies

**Task:** list (without deleting) the compressed logs in `/mnt/data/logs`.

**Expected result:** the `*.gz` names.

<details><summary>Hint</summary>

`-print` instead of `-delete`.

</details>

<details><summary>Solution</summary>

```console
$ find /mnt/data/logs -name '*.gz' -print | sort
/mnt/data/logs/app.log.1.gz
/mnt/data/logs/app.log.2.gz
/mnt/data/logs/app.log.3.gz
```

</details>
