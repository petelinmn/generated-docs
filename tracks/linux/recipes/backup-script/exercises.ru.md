---
title: "Упражнения: Скрипт бэкапа"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# Упражнения: Скрипт бэкапа

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Хранить две копии

**Задача:** запустите скрипт так, чтобы осталось два архива.

**Ожидаемый результат:** число 2.

<details><summary>Подсказка</summary>

третий аргумент.

</details>

<details><summary>Решение</summary>

```console
$ backup.sh /srv/data /var/backups/app 2 > /dev/null
$ ls /var/backups/app/*.tar.gz | wc -l
2
```

</details>

## 2. Восстановить один файл

**Задача:** извлеките из последнего архива только `data/sub/b.txt` на экран.

**Ожидаемый результат:** строка `two`.

<details><summary>Подсказка</summary>

`tar -xzOf`.

</details>

<details><summary>Решение</summary>

```console
$ tar -xzOf "$(ls /var/backups/app/data-*.tar.gz | tail -1)" data/sub/b.txt
two
```

</details>

## 3. Возраст бэкапа

**Задача:** напишите проверку: есть ли архив младше 25 часов.

**Ожидаемый результат:** `fresh`.

<details><summary>Подсказка</summary>

`find -mmin`.

</details>

<details><summary>Решение</summary>

```console
$ [ -n "$(find /var/backups/app -name '*.tar.gz' -mmin -1500 -print -quit)" ] && echo fresh || echo stale
fresh
```

</details>
