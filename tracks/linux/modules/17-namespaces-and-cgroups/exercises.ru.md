---
title: "Упражнения: Namespaces и cgroups"
lang: ru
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

# Упражнения: Namespaces и cgroups

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Свой hostname

**Задача:** запустите команду с именем хоста `sandbox`, не меняя внешнее.

**Ожидаемый результат:** две разные строки.

<details><summary>Подсказка</summary>

`unshare --uts`.

</details>

<details><summary>Решение</summary>

```console
$ unshare --uts bash -c 'hostname sandbox; hostname'; hostname
sandbox
outer
```

</details>

## 2. Лимит процессов

**Задача:** создайте группу с лимитом 20 задач и покажите значение.

**Ожидаемый результат:** число 20.

<details><summary>Подсказка</summary>

`pids.max`.

</details>

<details><summary>Решение</summary>

```console
$ mkdir /sys/fs/cgroup/ex2 && echo 20 > /sys/fs/cgroup/ex2/pids.max && cat /sys/fs/cgroup/ex2/pids.max
20
$ rmdir /sys/fs/cgroup/ex2
```

</details>

## 3. Сколько процессов видно

**Задача:** посчитайте процессы, видимые в новом PID namespace командой `ps`.

**Ожидаемый результат:** один процесс.

<details><summary>Подсказка</summary>

`--mount-proc`.

</details>

<details><summary>Решение</summary>

```console
$ unshare --pid --fork --mount-proc ps -e --no-headers | wc -l
1
```

</details>
