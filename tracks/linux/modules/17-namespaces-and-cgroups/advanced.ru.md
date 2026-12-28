---
title: "Namespaces и cgroups: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces и cgroups: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Монтирование и вход в namespace

Монтирование внутри mount namespace снаружи не видно:

```console
$ mkdir -p /lab/m
$ unshare --mount bash -c 'mount -t tmpfs none /lab/m && touch /lab/m/secret && ls /lab/m'
secret
$ ls /lab/m | wc -l
0
```

`nsenter` выполняет команду в namespaces другого процесса — так отлаживают контейнеры:

```console
$ unshare --uts bash -c 'hostname boxed; exec sleep 60' &
$ sleep 1
$ P=$(pgrep -n sleep)
$ readlink /proc/$P/ns/uts /proc/self/ns/uts | uniq | wc -l
2
$ nsenter -t $P --uts hostname
boxed
$ kill $P; echo stopped
stopped
```

## User namespaces

Обычный пользователь может стать «root» внутри своего user namespace; снаружи это тот же непривилегированный UID. На этом построены rootless-контейнеры.

```console
$ useradd -m u1 2>/dev/null; su u1 -c 'unshare --user --map-root-user bash -c "id -u; cat /proc/self/uid_map"'
0
         0       1001          1
```

Строка `uid_map`: UID внутри, UID снаружи, длина диапазона.

> ⚠️ Проверить: доступность непривилегированных user namespaces зависит от настроек ядра и AppArmor (в Ubuntu есть ограничения); результат получен в привилегированном контейнере.

## Лимиты процессов и CPU

`pids.max` защищает от fork-бомбы:

```console
$ mkdir /sys/fs/cgroup/few
$ echo 5 > /sys/fs/cgroup/few/pids.max
$ bash -c 'echo $$ > /sys/fs/cgroup/few/cgroup.procs && for i in 1 2 3 4 5 6 7 8; do sleep 2 & done; wait' 2>&1 | grep -c 'fork'
3
$ cat /sys/fs/cgroup/few/pids.events | head -1
max 3
```

`cpu.max` — квота и период в микросекундах: `20000 100000` это 20% одного ядра. Процесс не убивается, а ждёт:

```console
$ mkdir /sys/fs/cgroup/slow
$ echo '20000 100000' > /sys/fs/cgroup/slow/cpu.max
$ bash -c 'echo $$ > /sys/fs/cgroup/slow/cgroup.procs && exec timeout 3 sh -c "while :; do :; done"'
$ grep -E '^(usage_usec|nr_throttled)' /sys/fs/cgroup/slow/cpu.stat
usage_usec 624515
nr_throttled 31
```

За 3 секунды потрачено примерно 0,6 секунды CPU, а `nr_throttled` показывает число притормаживаний.

## Через systemd и Docker

Вручную писать в cgroup обычно не нужно:

| Где | Настройка | Файл cgroup |
|---|---|---|
| systemd | `MemoryMax=512M` | `memory.max` |
| systemd | `CPUQuota=50%` | `cpu.max` |
| systemd | `TasksMax=100` | `pids.max` |
| Docker | `--memory 512m --cpus 0.5 --pids-limit 100` | те же |
| Kubernetes | `resources.limits.memory`, `.cpu` | те же |

Разовый запуск с лимитом: `systemd-run --scope -p MemoryMax=200M <команда>`. Дерево групп показывают `systemd-cgls` и `systemd-cgtop`.

> ⚠️ Проверить: команды systemd и параметры Docker из таблицы здесь не запускались.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
