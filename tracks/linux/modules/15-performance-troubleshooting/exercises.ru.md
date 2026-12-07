---
title: "Упражнения: Производительность и диагностика"
lang: ru
track: linux
kind: module
doc: exercises
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Упражнения: Производительность и диагностика

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Найти большой файл

**Задача:** найдите три крупнейших объекта в `/usr/share`.

**Ожидаемый результат:** три строки с размерами.

<details><summary>Подсказка</summary>

`du` и `sort -h`.

</details>

<details><summary>Решение</summary>

```console
$ du -ah /usr/share | sort -rh | head -3
17M	/usr/share
7.2M	/usr/share/coreutils/locales
7.2M	/usr/share/coreutils
```

</details>

## 2. Кто держит файл

**Задача:** запустите `tail -f` на файле и найдите его PID через `lsof`.

**Ожидаемый результат:** имя команды `tail`.

<details><summary>Подсказка</summary>

ключ `-t` выводит только PID.

</details>

<details><summary>Решение</summary>

```console
$ touch /lab/app.log; tail -f /lab/app.log > /dev/null &
$ sleep 1
$ ps -o comm= -p $(lsof -t /lab/app.log)
tail
$ pkill tail; echo stopped
stopped
```

</details>

## 3. Что читает команда

**Задача:** покажите, открывает ли `id` файл `/etc/passwd`.

**Ожидаемый результат:** строка `openat` с этим путём.

<details><summary>Подсказка</summary>

`strace -e trace=openat`.

</details>

<details><summary>Решение</summary>

```console
$ strace -e trace=openat id 2>&1 | grep '"/etc/passwd"' | head -1
openat(AT_FDCWD, "/etc/passwd", O_RDONLY|O_CLOEXEC) = 3
```

</details>
