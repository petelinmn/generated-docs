---
title: "Namespaces и cgroups: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Namespaces и cgroups: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры выполнялись в привилегированном одноразовом контейнере Ubuntu 26.04: `unshare` и запись в cgroups требуют root. Не повторяйте эксперименты с cgroups на рабочей машине.

## Виды namespaces

| Namespace | Изолирует |
|---|---|
| `mnt` | точки монтирования |
| `pid` | номера процессов |
| `net` | интерфейсы, порты, маршруты |
| `uts` | имя хоста |
| `ipc` | очереди и разделяемую память |
| `user` | пользователей и их права |
| `cgroup` | вид дерева cgroup |
| `time` | монотонные часы |

Каждый процесс принадлежит по одному namespace каждого вида:

```console
$ ls -l /proc/self/ns | awk 'NR>1 {print $9, $11}'
cgroup cgroup:[4026535780]
ipc ipc:[4026535651]
mnt mnt:[4026535649]
net net:[4026535781]
pid pid:[4026535779]
pid_for_children pid:[4026535779]
time time:[4026535851]
time_for_children time:[4026535851]
user user:[4026531837]
uts uts:[4026535650]
```

## unshare

Имя хоста внутри нового UTS namespace не влияет на внешнее:

```console
$ hostname outer
$ unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
inside: inner
$ echo "outside: $(hostname)"
outside: outer
```

В новом PID namespace команда видит только себя и получает PID 1:

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

Новый сетевой namespace содержит только выключенный loopback:

```console
$ unshare --net ip -br link
lo               DOWN           00:00:00:00:00:00 <LOOPBACK> 
```

## Cgroups

Группа — это каталог; контроллеры и членство читаются из файлов:

```console
$ cat /sys/fs/cgroup/cgroup.controllers
cpuset cpu io memory hugetlb pids rdma
$ cat /proc/self/cgroup
0::/init
```

Лимит памяти: процесс, превысивший его, убивается (код 137 = 128 + SIGKILL).

```console
$ mkdir /sys/fs/cgroup/demo
$ echo 20M > /sys/fs/cgroup/demo/memory.max
$ echo 0 > /sys/fs/cgroup/demo/memory.swap.max
$ cat /sys/fs/cgroup/demo/memory.max
20971520
$ bash -c 'echo $$ > /sys/fs/cgroup/demo/cgroup.procs && head -c 100M /dev/zero | tail > /dev/null'; echo "exit=$?"
bash: line 1:   521 Broken pipe                head -c 100M /dev/zero
       522 Killed                     | tail > /dev/null
exit=137
$ grep oom_kill /sys/fs/cgroup/demo/memory.events
oom_kill 1
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [Kubernetes: ресурсы и QoS](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Docker: основы контейнеров](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7)](https://man7.org/linux/man-pages/man7/cgroups.7.html)
- [unshare(1)](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [nsenter(1)](https://man7.org/linux/man-pages/man1/nsenter.1.html)
- [Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [user_namespaces(7)](https://man7.org/linux/man-pages/man7/user_namespaces.7.html)
