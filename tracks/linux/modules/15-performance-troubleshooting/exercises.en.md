---
title: "Exercises: Performance and troubleshooting"
lang: en
track: linux
kind: module
doc: exercises
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Exercises: Performance and troubleshooting

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Find the big file

**Task:** find the three largest items in `/usr/share`.

**Expected result:** three lines with sizes.

<details><summary>Hint</summary>

`du` and `sort -h`.

</details>

<details><summary>Solution</summary>

```console
$ du -ah /usr/share | sort -rh | head -3
17M	/usr/share
7.2M	/usr/share/coreutils/locales
7.2M	/usr/share/coreutils
```

</details>

## 2. Who holds the file

**Task:** run `tail -f` on a file and find its PID with `lsof`.

**Expected result:** the command name `tail`.

<details><summary>Hint</summary>

the `-t` option prints PIDs only.

</details>

<details><summary>Solution</summary>

```console
$ touch /lab/app.log; tail -f /lab/app.log > /dev/null &
$ sleep 1
$ ps -o comm= -p $(lsof -t /lab/app.log)
tail
$ pkill tail; echo stopped
stopped
```

</details>

## 3. What a command reads

**Task:** show whether `id` opens `/etc/passwd`.

**Expected result:** an `openat` line with that path.

<details><summary>Hint</summary>

`strace -e trace=openat`.

</details>

<details><summary>Solution</summary>

```console
$ strace -e trace=openat id 2>&1 | grep '"/etc/passwd"' | head -1
openat(AT_FDCWD, "/etc/passwd", O_RDONLY|O_CLOEXEC) = 3
```

</details>
