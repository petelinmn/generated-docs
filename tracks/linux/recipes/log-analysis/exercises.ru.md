---
title: "Упражнения: Анализ логов"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Упражнения: Анализ логов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Топ путей с 404

**Задача:** выведите пути с наибольшим числом ответов 404.

**Ожидаемый результат:** список с количеством.

<details><summary>Подсказка</summary>

отбор по `$9` и `sort`.

</details>

<details><summary>Решение</summary>

```console
$ awk '$9 == 404 {print $7}' access.log | sort | uniq -c | sort -rn | head -3
      7 /login
      7 /
      6 /static/app.js
```

</details>

## 2. Трафик по часам

**Задача:** посчитайте запросы за каждый час.

**Ожидаемый результат:** 400 и 200.

<details><summary>Подсказка</summary>

`substr($4, 14, 2)`.

</details>

<details><summary>Решение</summary>

```console
$ awk '{print substr($4, 14, 2)}' access.log | sort | uniq -c
    400 10
    200 11
```

</details>

## 3. Байты по адресам

**Задача:** найдите адрес, получивший больше всего байт (поле `$10`).

**Ожидаемый результат:** одна строка.

<details><summary>Подсказка</summary>

ассоциативный массив `awk`.

</details>

<details><summary>Решение</summary>

```console
$ awk '{b[$1] += $10} END {for (ip in b) print b[ip], ip}' access.log | sort -rn | head -1
509467 203.0.113.9
```

</details>
