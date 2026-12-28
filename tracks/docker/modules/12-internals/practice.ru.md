---
title: "Практикум: как устроен контейнер"
lang: ru
track: docker
kind: module
doc: practice
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Практикум: как устроен контейнер

🌐 **Русский** · [English](practice.en.md)

Namespaces, cgroups, overlay-файловая система, общие пространства имён и жизненный цикл запуска. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
```

```text
docker.io/library/alpine:3.20
storage=overlayfs runtime=runc cgroup=2 os=linux
```

## Часть 1. Namespaces и cgroups изнутри

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 ls /proc/self/ns
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 cat /proc/self/cgroup
MSYS_NO_PATHCONV=1 docker run --rm --memory 64m alpine:3.20 cat /sys/fs/cgroup/memory.max
MSYS_NO_PATHCONV=1 docker run --rm --cpus 0.5 alpine:3.20 cat /sys/fs/cgroup/cpu.max        # quota and period, us
```

```text
cgroup
ipc
mnt
net
pid
pid_for_children
time
time_for_children
user
uts
0::/
67108864
50000 100000
```

**Проверка:** лимиты `docker run` — это значения файлов cgroup.

## Часть 2. Файловая система из слоёв

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 sh -c 'grep " / / " /proc/self/mountinfo | cut -d" " -f9'
docker run --name learn-fs alpine:3.20 sh -c 'echo x > new.txt; rm etc/motd'
docker diff learn-fs                                 # A added, C changed, D deleted: the writable layer
docker rm learn-fs
```

```text
overlay
C /etc
D /etc/motd
A /new.txt
learn-fs
```

## Часть 3. Общие пространства имён

```bash
docker run -d --name learn-main alpine:3.20 sleep 300
docker run --rm --pid container:learn-main --network container:learn-main alpine:3.20 ps    # sees the other container
```

```text
<id>
PID   USER     TIME  COMMAND
    1 root      0:00 sleep 300
    7 root      0:00 ps
```

## Часть 4. Namespace вручную

⚠️ Проверить: команда запускает привилегированный контейнер и здесь не выполнялась. Только для одноразового окружения.

```bash
docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps     # a new PID namespace: ps is PID 1
```

## Часть 5. Жизненный цикл запуска

```bash
docker create --name learn-life alpine:3.20 echo done
docker inspect -f '{{.State.Status}}' learn-life
docker start -a learn-life
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-life
docker events --since 1m --until 0s --filter container=learn-life --format '{{.Action}}'
```

```text
<id>
created
done
exited exit=0
create
attach
start
die
```

**Проверка:** события идут в порядке `create`, `attach`, `start`, `die`.

## Убрать за собой

```bash
docker rm -f learn-main learn-life
```

```text
learn-main
learn-life
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
