---
title: "Exercises: Namespaces and cgroups"
lang: en
track: linux
kind: module
doc: exercises
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Exercises: Namespaces and cgroups

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Your own host name

**Task:** run a command with host name `sandbox` without changing the outer one.

**Expected result:** two different lines.

<details><summary>Hint</summary>

`unshare --uts`.

</details>

<details><summary>Solution</summary>

```console
$ unshare --uts bash -c 'hostname sandbox; hostname'; hostname
sandbox
outer
```

</details>

## 2. A process limit

**Task:** create a group limited to 20 tasks and show the value.

**Expected result:** the number 20.

<details><summary>Hint</summary>

`pids.max`.

</details>

<details><summary>Solution</summary>

```console
$ mkdir /sys/fs/cgroup/ex2 && echo 20 > /sys/fs/cgroup/ex2/pids.max && cat /sys/fs/cgroup/ex2/pids.max
20
$ rmdir /sys/fs/cgroup/ex2
```

</details>

## 3. How many processes are visible

**Task:** count the processes `ps` sees in a new PID namespace.

**Expected result:** one process.

<details><summary>Hint</summary>

`--mount-proc`.

</details>

<details><summary>Solution</summary>

```console
$ unshare --pid --fork --mount-proc ps -e --no-headers | wc -l
1
```

</details>
