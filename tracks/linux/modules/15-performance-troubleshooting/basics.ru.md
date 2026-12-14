---
title: "Производительность и диагностика: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Производительность и диагностика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Вывод получен в контейнере Ubuntu 26.04. Внутри контейнера `nproc`, `free` и load average показывают значения хоста (или его виртуальной машины), а не лимиты контейнера.

## Нагрузка и CPU

```console
$ nproc
12
$ cat /proc/loadavg | awk '{print "load:", $1, $2, $3}'
load: 1.69 1.10 0.92
$ uptime | sed 's/.*load average/load average/'
load average: 1.69, 1.10, 0.92
```

Сравнивайте load average с числом ядер: значение выше числа ядер значит очередь. На Linux в него входят и задачи в непрерываемом ожидании (обычно диск), поэтому высокая нагрузка при простаивающем CPU — повод смотреть ввод-вывод. Кто ест CPU:

```console
$ yes > /dev/null & yes > /dev/null &
$ sleep 3
$ ps -eo pid,stat,%cpu,comm --sort=-%cpu | head -3
    PID STAT %CPU COMMAND
    650 R    99.3 yes
    651 R    99.0 yes
$ top -b -n 1 | sed -n '/PID USER/,+2p' | awk '{print $1, $8, $9, $12}'
PID S %CPU COMMAND
650 R 100.0 yes
651 R 100.0 yes
$ pkill yes; echo stopped
stopped
```

## Память

```console
$ free -h
               total        used        free      shared  buff/cache   available
Mem:            31Gi       3.7Gi        21Gi        85Mi       6.2Gi        27Gi
Swap:          8.0Gi       268Ki       8.0Gi
$ grep -E '^(MemTotal|MemAvailable|Cached|SwapTotal):' /proc/meminfo
MemTotal:       32736452 kB
MemAvailable:   28835988 kB
Cached:          5455832 kB
SwapTotal:       8388608 kB
```

`buff/cache` — это кеш файлов; ядро отдаст его при нехватке памяти. Смотрите на `available`.

## Диск

```console
$ df -h / | awk '{print $2, $3, $4, $5, $6}'
Size Used Avail Use% Mounted
1007G 48G 909G 5% /
$ df -i / | awk '{print $2, $3, $4, $5, $6}'
Inodes IUsed IFree IUse% Mounted
67108864 582446 66526418 1% /
$ mkdir -p /lab/data && head -c 30M /dev/zero > /lab/data/big.bin
$ du -sh /lab/data
31M	/lab/data
$ du -ah /lab | sort -rh | head -3
31M	/lab/data
31M	/lab
30M	/lab/data/big.bin
```

`df` показывает заполнение файловой системы, `du` — размер каталогов. `df -i` проверяет inode: тысячи мелких файлов могут исчерпать их при свободных гигабайтах.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Процессы](../../modules/06-processes/overview.ru.md)
- модуль 17 дорожной карты (Namespaces и cgroups)
- [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.ru.md)

## Источники

- [proc_loadavg(5)](https://man7.org/linux/man-pages/man5/proc_loadavg.5.html)
- [free(1)](https://man7.org/linux/man-pages/man1/free.1.html)
- [vmstat(8)](https://man7.org/linux/man-pages/man8/vmstat.8.html)
- [iostat(1)](https://man7.org/linux/man-pages/man1/iostat.1.html)
- [strace(1)](https://man7.org/linux/man-pages/man1/strace.1.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [The USE method](https://www.brendangregg.com/usemethod.html)
