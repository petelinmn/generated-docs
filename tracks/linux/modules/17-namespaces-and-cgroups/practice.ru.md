---
title: "Практикум: пространства имён и cgroups"
lang: ru
track: linux
kind: module
doc: practice
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Практикум: пространства имён и cgroups

🌐 **Русский** · [English](practice.en.md)

Что видно о пространствах имён и cgroups из обычного контейнера, ограничения памяти, процессов и CPU через Docker и ручная сборка изоляции в привилегированном контейнере. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker version --format '{{.Server.Version}}'
docker pull -q ubuntu:26.04
```

```text
29.1.2
docker.io/library/ubuntu:26.04
```

## Часть 1. Пространства имён процесса

```bash
docker run --rm ubuntu:26.04 bash -c 'ls -l /proc/self/ns | awk "NR>1 {print \$9, \$11}"'
docker run --rm ubuntu:26.04 bash -c 'readlink /proc/self/ns/pid; hostname; ps -eo pid,comm 2>/dev/null || ls /proc | grep -E "^[0-9]+$"'
docker run --rm ubuntu:26.04 bash -c 'readlink /proc/self/ns/pid'          # another container, another namespace
```

```text
cgroup cgroup:[4026533675]
ipc ipc:[4026533673]
mnt mnt:[4026533671]
net net:[4026533676]
pid pid:[4026533674]
pid_for_children pid:[4026533674]
time time:[4026531834]
time_for_children time:[4026531834]
user user:[4026531837]
uts uts:[4026533672]
...
      1 bash
      9 ps
pid:[4026533674]
```

## Часть 2. Ограничение памяти

```bash
docker run --rm --memory=20m --memory-swap=20m ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/memory.max; head -c 100M /dev/zero | tail > /dev/null; echo "exit=$?"; grep oom_kill /sys/fs/cgroup/memory.events'
```

```text
20971520
exit=137
bash: line 1:     8 Broken pipe                head -c 100M /dev/zero
         9 Killed                     | tail > /dev/null
oom_kill 1
```

**Проверка:** код 137 — процесс убит по `SIGKILL` из-за нехватки памяти в группе.

## Часть 3. Ограничение числа процессов

```bash
docker run --rm --pids-limit=5 ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/pids.max; for i in 1 2 3 4 5 6; do sleep 2 & done; sleep 1; grep max /sys/fs/cgroup/pids.events' 2>&1 | sort -u
```

```text
5
bash: fork: retry: Resource temporarily unavailable
max 3
```

## Часть 4. Ограничение CPU

```bash
docker run --rm --cpus=0.2 ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/cpu.max; timeout 5 sh -c "while :; do :; done"; grep -E "usage_usec|nr_throttled" /sys/fs/cgroup/cpu.stat'
```

```text
20000 100000
usage_usec 1059856
nr_throttled 52
```

**Проверка:** за 5 секунд процесс получил около секунды CPU.

## Часть 5. То же руками (привилегированный контейнер)

⚠️ Проверить: `unshare` и запись в `/sys/fs/cgroup` требуют `--privileged`, при составлении практикума этот шаг не перезапускался; вывод взят из прогона примеров [базовой части](basics.ru.md). Запускайте такой контейнер только на учебной машине.

```bash
docker run --rm -it --privileged ubuntu:26.04 bash      # typed on your machine
hostname outer
unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
echo "outside: $(hostname)"
unshare --pid --fork --mount-proc ps -o pid,comm
```

```text
inside: inner
outside: outer
    PID COMMAND
      1 ps
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
