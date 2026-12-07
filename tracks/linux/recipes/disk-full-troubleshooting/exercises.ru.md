---
title: "Упражнения: Закончилось место на диске"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Упражнения: Закончилось место на диске

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Три самых больших файла

**Задача:** выведите крупнейшие файлы в `/mnt/data`.

**Ожидаемый результат:** строки с размерами.

<details><summary>Подсказка</summary>

`find -printf '%s %p'`.

</details>

<details><summary>Решение</summary>

```console
$ find /mnt/data -xdev -type f -printf '%s %p\n' | sort -rn | head -3
12582912 /mnt/data/cache/blob.bin
8388608 /mnt/data/under/old.bin
1048576 /mnt/data/app/db
```

</details>

## 2. Порог заполнения

**Задача:** напишите проверку, печатающую `ALERT`, если `/mnt/data` занят больше чем на 1%.

**Ожидаемый результат:** `ALERT` с процентом.

<details><summary>Подсказка</summary>

`df --output=pcent`.

</details>

<details><summary>Решение</summary>

```console
$ p=$(df --output=pcent /mnt/data | tail -1 | tr -dc '0-9'); [ "$p" -gt 1 ] && echo "ALERT ${p}%" || echo ok
ALERT 43%
```

</details>

## 3. Старые копии

**Задача:** покажите (не удаляя) сжатые логи в `/mnt/data/logs`.

**Ожидаемый результат:** имена `*.gz`.

<details><summary>Подсказка</summary>

`-print` вместо `-delete`.

</details>

<details><summary>Решение</summary>

```console
$ find /mnt/data/logs -name '*.gz' -print | sort
/mnt/data/logs/app.log.1.gz
/mnt/data/logs/app.log.2.gz
/mnt/data/logs/app.log.3.gz
```

</details>
