---
title: "Закончилось место на диске: базовая теория"
lang: ru
track: linux
kind: recipe
doc: basics
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Закончилось место на диске: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

В экспериментах используется маленький tmpfs `/mnt/data` (50 МБ, 2000 inode) в привилегированном контейнере Ubuntu 26.04. Не повторяйте удаление на рабочей системе, не понимая, что происходит.

## Подтвердить проблему

```console
$ df -h /mnt/data | awk '{print $2, $3, $4, $5, $6}'
Size Used Avail Use% Mounted
50M 43M 7.0M 86% /mnt/data
$ head -c 20M /dev/zero > /mnt/data/new.bin; echo "exit=$?"
head: error writing 'standard output': No space left on device
exit=1
$ rm /mnt/data/new.bin
```

## Найти крупное

```console
$ du -xh --max-depth=1 /mnt/data | sort -rh
43M	/mnt/data
30M	/mnt/data/logs
12M	/mnt/data/cache
1.0M	/mnt/data/app
$ find /mnt/data -xdev -type f -size +5M -printf '%s %p\n' | sort -rn
31457280 /mnt/data/logs/app.log
12582912 /mnt/data/cache/blob.bin
```

`-x` не выходит за пределы файловой системы — это важно при поиске от `/`. Спускайтесь по каталогам, начиная с самого большого.

## Удалённый, но открытый файл

Удалили лог, а место не освободилось:

```console
$ tail -f /mnt/data/logs/app.log > /dev/null &
$ sleep 1
$ rm /mnt/data/logs/app.log
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
43M used
$ du -sh /mnt/data | awk '{print $1, "visible"}'
13M visible
$ lsof +L1 | awk 'NR==1 || /app.log/ {print $1, $4, $7, $10, $11}'
COMMAND FD SIZE/OFF NAME 
tail 6r 31457280 /mnt/data/logs/app.log (deleted)
$ pkill tail; sleep 1
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
13M used
```

`du` уже не видит файл, а `df` всё ещё считает его. Освобождает место перезапуск или закрытие дескриптора.

## Обнулить вместо удаления

```console
$ head -c 25M /dev/zero > /mnt/data/logs/app.log
$ sleep 100 >> /mnt/data/logs/app.log &
$ : > /mnt/data/logs/app.log
$ ls -l /mnt/data/logs/app.log | awk '{print $5}'
0
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
13M used
$ pkill sleep; echo stopped
stopped
```

`: > файл` или `truncate -s 0 файл` освобождают место сразу, даже когда программа держит файл открытым.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
