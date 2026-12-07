---
title: "Закончилось место на диске: продвинутая теория"
lang: ru
track: linux
kind: recipe
doc: advanced
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Закончилось место на диске: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Закончились inode

Много мелких файлов исчерпывают inode:

```console
$ mkdir -p /mnt/data/sessions
$ for i in $(seq 1 2100); do : > /mnt/data/sessions/s$i || break; done 2>&1 | tail -1 | sed 's/^.*: //'
No space left on device
$ df -h /mnt/data | awk '{print $2, $3, $4, $5}'
Size Used Avail Use%
50M 13M 37M 26%
$ df -i /mnt/data | awk '{print $2, $3, $4, $5}'
Inodes IUsed IFree IUse%
2000 2000 0 100%
```

Место есть, а новые файлы не создаются. Найдите каталог с наибольшим числом файлов:

```console
$ for d in /mnt/data/*/; do echo "$(find "$d" -xdev | wc -l) $d"; done | sort -rn | head -3
1993 /mnt/data/sessions/
2 /mnt/data/logs/
2 /mnt/data/cache/
$ find /mnt/data/sessions -type f -delete
$ df -i /mnt/data | awk 'NR==2 {print $5, "inodes used"}'
1% inodes used
```

## logrotate

`/etc/logrotate.d/app`:

```text
/mnt/data/logs/*.log {
    su root root
    size 1M
    rotate 3
    compress
    missingok
    notifempty
    copytruncate
}
```

```console
$ chmod 755 /mnt/data/logs
$ for i in 1 2 3 4 5; do head -c 2M /dev/zero > /mnt/data/logs/app.log; logrotate -s /tmp/state /etc/logrotate.d/app; done
$ ls /mnt/data/logs
app.log
app.log.1.gz
app.log.2.gz
app.log.3.gz
$ du -sh /mnt/data/logs
12K	/mnt/data/logs
```

Пять прогонов, а копий не больше трёх: старые удаляются. `copytruncate` подходит программам, не умеющим переоткрывать лог, но теряет строки, записанные между копированием и обнулением; лучше `create` с `postrotate`-сигналом. Проверка без изменений:

```console
$ logrotate -d -s /tmp/state /etc/logrotate.d/app 2>&1 | grep -E 'rotating pattern|does not need|needs rotating' | head -3
rotating pattern: /mnt/data/logs/*.log 1048576 bytes empty log files are not rotated, (3 rotations), old logs are removed
  log does not need rotating (log size is below the 'size' threshold)
```

## Где ещё искать

| Место | Проверка и очистка |
|---|---|
| Журнал systemd | `journalctl --disk-usage`, `--vacuum-size=`, `SystemMaxUse=` |
| Кеш пакетов | `du -sh /var/cache/apt`, `apt-get clean` |
| Старые ядра в `/boot` | `apt-get autoremove --purge` |
| Docker | `docker system df`, `docker system prune` |
| Core dumps | `coredumpctl`, `/var/lib/systemd/coredump` |
| Временные файлы | `/tmp`, `/var/tmp`, `systemd-tmpfiles` |

> ⚠️ Проверить: команды из таблицы здесь не выполнялись. `docker system prune` удаляет данные: прочитайте, что именно, до подтверждения.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [15 · Производительность и диагностика](../../modules/15-performance-troubleshooting/overview.ru.md)
- [Анализ логов](../../recipes/log-analysis/overview.ru.md)

## Источники

- [df invocation](https://www.gnu.org/software/coreutils/manual/html_node/df-invocation.html)
- [du invocation](https://www.gnu.org/software/coreutils/manual/html_node/du-invocation.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [logrotate(8)](https://man7.org/linux/man-pages/man8/logrotate.8.html)
- [journald.conf(5)](https://www.freedesktop.org/software/systemd/man/latest/journald.conf.html)
- [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
