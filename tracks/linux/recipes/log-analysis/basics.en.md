---
title: "Log analysis: basics"
lang: en
track: linux
kind: recipe
doc: basics
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Log analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The data is a generated access log of 600 requests over two hours: fields `$1` address, `$4` time, `$7` path, `$9` status, the last `$11` is the duration in milliseconds.

## A first look

```console
$ wc -l access.log
600 access.log
$ head -3 access.log
198.51.100.2 - - [07/Dec/2026:10:00:00 +0000] "GET /api/users HTTP/1.1" 200 4489 6
198.51.100.1 - - [07/Dec/2026:10:00:01 +0000] "GET /static/app.js HTTP/1.1" 200 407 33
198.51.100.1 - - [07/Dec/2026:10:00:02 +0000] "GET /login HTTP/1.1" 200 3577 8
```

## Who the most

```console
$ awk '{print $1}' access.log | sort | uniq -c | sort -rn | head -3
    211 203.0.113.9
    128 198.51.100.1
     74 198.51.100.2
```

The pattern: extract the field, sort, count repeats, sort descending.

## Status codes

```console
$ awk '{print $9}' access.log | sort | uniq -c
    308 200
     28 304
    211 401
     28 404
     25 500
$ awk '$9 >= 500' access.log | wc -l
25
$ awk '$9 ~ /^5/ {print $7}' access.log | sort | uniq -c | sort -rn
     16 /api/orders
      4 /
      2 /static/app.js
      2 /login
      1 /api/users
```

## When it started

Grouping by ten-minute buckets shows when the failure began:

```console
$ grep -c 'Dec/2026:11:' access.log
200
$ awk '$4 >= "[07/Dec/2026:11:30" && $9 == 500' access.log | wc -l
16
$ awk '$9 == 500 {print substr($4, 14, 4) "0"}' access.log | sort | uniq -c
      2 10:00
      3 10:10
      1 10:20
      1 10:30
      1 10:40
      1 11:10
      7 11:30
      3 11:40
      6 11:50
```

String comparison works for times within one day; month names do not sort as strings.

## A suspicious client

```console
$ grep '^203.0.113.9 ' access.log | awk '{print $7, $9}' | sort | uniq -c
    211 /login 401
$ awk '$9 == 401 {n[$1]++} END {for (ip in n) if (n[ip] > 20) print ip, n[ip]}' access.log
203.0.113.9 211
```

Hundreds of 401 responses on `/login` from one address mean password guessing.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [jq](../../tools/jq/overview.en.md)
- [ripgrep](../../tools/ripgrep/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)

## Sources

- [GNU awk manual](https://www.gnu.org/software/gawk/manual/gawk.html)
- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [sort invocation](https://www.gnu.org/software/coreutils/manual/html_node/sort-invocation.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
- [jq manual](https://jqlang.org/manual/)
