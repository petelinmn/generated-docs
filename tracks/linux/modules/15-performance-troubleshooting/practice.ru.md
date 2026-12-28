---
title: "Практикум: производительность и диагностика"
lang: ru
track: linux
kind: module
doc: practice
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-28
---

# Практикум: производительность и диагностика

🌐 **Русский** · [English](practice.en.md)

Загрузка, процессы, память и диск, и три искусственные нагрузки, по которым видно, что именно занято. Нагрузки короткие, но заметные для компьютера. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq procps python3 > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Общая картина

```bash
nproc
awk '{print "load:", $1, $2, $3}' /proc/loadavg
free -h
grep -E '^(MemTotal|MemAvailable|Cached|SwapTotal):' /proc/meminfo
df -h / | awk '{print $2, $3, $4, $5, $6}'
df -i / | awk '{print $2, $3, $4, $5, $6}'          # inodes can run out too
```

```text
20
load: 2.64 2.05 2.03
               total        used        free      shared  buff/cache   available
Mem:            31Gi       2.4Gi        24Gi        18Mi       4.7Gi        28Gi
Swap:          8.0Gi          0B       8.0Gi
MemTotal:       32697516 kB
MemAvailable:   30155048 kB
Cached:          3960004 kB
SwapTotal:       8388608 kB
Size Used Avail Use% Mounted
1007G 67G 890G 7% /
Inodes IUsed IFree IUse% Mounted
67108864 790940 66317924 2% /
```

## Часть 2. Кто грузит процессор

```bash
yes > /dev/null & yes > /dev/null &
sleep 3
ps -eo pid,stat,%cpu,comm --sort=-%cpu | head -3
top -b -n 1 | sed -n '/PID USER/,+2p' | awk '{print $1, $8, $9, $12}'
vmstat 1 3
pkill yes; echo stopped
```

```text
    PID STAT %CPU COMMAND
   1752 R    99.6 yes
   1751 R    99.3 yes
PID S %CPU COMMAND
1752 R 100.0 yes
1751 R 90.0 yes
procs -----------memory---------- ---swap-- -----io---- -system-- -------cpu-------
 r  b   swpd   free   buff  cache   si   so    bi    bo   in   cs us sy id wa st gu
 3  0      0 25609868 448876 4475228    0    0  1485  1603 22999   19  7  5 87  0  0  0
 2  0      0 25616008 448876 4475252    0    0     0    84 28884 45766 14 15 71  0  0  0
 2  0      0 25618612 448892 4475236    0    0     0   212 11264 18863  2 11 87  0  0  0
stopped
```

## Часть 3. Кто занял диск

```bash
mkdir -p /lab/data && head -c 30M /dev/zero > /lab/data/big.bin
du -sh /lab/data
du -ah /lab | sort -rh | head -3
```

```text
31M	/lab/data
31M	/lab/data
31M	/lab
30M	/lab/data/big.bin
```

## Часть 4. Диск под нагрузкой

```bash
( while :; do dd if=/dev/zero of=/lab/io.bin bs=1M count=100 oflag=dsync status=none; done ) & io=$!
sleep 1; vmstat 1 3                                  # columns bo (blocks written) and wa (waiting for I/O)
kill $io; pkill dd; sleep 1; rm -f /lab/io.bin
```

```text
procs -----------memory---------- ---swap-- -----io---- -system-- -------cpu-------
 r  b   swpd   free   buff  cache   si   so    bi    bo   in   cs us sy id wa st gu
 2  1      0 25570564 449944 4531192    0    0  1483  1659 22992   19  7  5 87  0  0  0
 0  1      0 25549388 451224 4554752    0    0     0 128336 12390 21836  2  3 91  4  0  0
 4  1      0 25519264 452256 4585140    0    0     0 134804 16193 28234  3  4 89  4  0  0
```

## Часть 5. Кто занял память

```bash
python3 -c 'import time; a = bytearray(300*1024*1024); a[::4096] = b"x" * len(a[::4096]); time.sleep(6)' &
sleep 3
ps -eo pid,rss,comm --sort=-rss | head -3            # RSS in KiB
grep -E '^(VmRSS|VmSize)' /proc/$!/status
wait
```

```text
    PID   RSS COMMAND
   1808 316480 python3
   1811  4320 head
VmSize:	  323244 kB
VmRSS:	  316480 kB
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
