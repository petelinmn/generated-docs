---
title: "Exercises: A backup script"
lang: en
track: linux
kind: recipe
doc: exercises
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# Exercises: A backup script

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Keep two copies

**Task:** run the script so that two archives remain.

**Expected result:** the number 2.

<details><summary>Hint</summary>

the third argument.

</details>

<details><summary>Solution</summary>

```console
$ backup.sh /srv/data /var/backups/app 2 > /dev/null
$ ls /var/backups/app/*.tar.gz | wc -l
2
```

</details>

## 2. Restore a single file

**Task:** print only `data/sub/b.txt` from the latest archive.

**Expected result:** the line `two`.

<details><summary>Hint</summary>

`tar -xzOf`.

</details>

<details><summary>Solution</summary>

```console
$ tar -xzOf "$(ls /var/backups/app/data-*.tar.gz | tail -1)" data/sub/b.txt
two
```

</details>

## 3. Backup age

**Task:** write a check for an archive younger than 25 hours.

**Expected result:** `fresh`.

<details><summary>Hint</summary>

`find -mmin`.

</details>

<details><summary>Solution</summary>

```console
$ [ -n "$(find /var/backups/app -name '*.tar.gz' -mmin -1500 -print -quit)" ] && echo fresh || echo stale
fresh
```

</details>
