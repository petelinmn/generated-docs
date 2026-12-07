---
title: "Exercises: Log analysis"
lang: en
track: linux
kind: recipe
doc: exercises
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Exercises: Log analysis

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Top 404 paths

**Task:** print the paths with the most 404 responses.

**Expected result:** a list with counts.

<details><summary>Hint</summary>

select by `$9` and `sort`.

</details>

<details><summary>Solution</summary>

```console
$ awk '$9 == 404 {print $7}' access.log | sort | uniq -c | sort -rn | head -3
      7 /login
      7 /
      6 /static/app.js
```

</details>

## 2. Traffic per hour

**Task:** count requests per hour.

**Expected result:** 400 and 200.

<details><summary>Hint</summary>

`substr($4, 14, 2)`.

</details>

<details><summary>Solution</summary>

```console
$ awk '{print substr($4, 14, 2)}' access.log | sort | uniq -c
    400 10
    200 11
```

</details>

## 3. Bytes per address

**Task:** find the address that received the most bytes (field `$10`).

**Expected result:** one line.

<details><summary>Hint</summary>

an `awk` associative array.

</details>

<details><summary>Solution</summary>

```console
$ awk '{b[$1] += $10} END {for (ip in b) print b[ip], ip}' access.log | sort -rn | head -1
509467 203.0.113.9
```

</details>
