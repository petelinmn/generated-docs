---
title: "Анализ логов: базовая теория"
lang: ru
track: linux
kind: recipe
doc: basics
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Анализ логов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Данные — сгенерированный access-лог из 600 запросов за два часа: поля `$1` адрес, `$4` время, `$7` путь, `$9` статус, последнее `$11` — длительность в миллисекундах.

## Осмотр

```console
$ wc -l access.log
600 access.log
$ head -3 access.log
198.51.100.2 - - [07/Dec/2026:10:00:00 +0000] "GET /api/users HTTP/1.1" 200 4489 6
198.51.100.1 - - [07/Dec/2026:10:00:01 +0000] "GET /static/app.js HTTP/1.1" 200 407 33
198.51.100.1 - - [07/Dec/2026:10:00:02 +0000] "GET /login HTTP/1.1" 200 3577 8
```

## Кто чаще всего

```console
$ awk '{print $1}' access.log | sort | uniq -c | sort -rn | head -3
    211 203.0.113.9
    128 198.51.100.1
     74 198.51.100.2
```

Шаблон: извлечь поле, отсортировать, посчитать повторы, отсортировать по убыванию.

## Коды ответов

```console
$ awk '{print $9}' access.log | sort | uniq -c
    308 200
     28 304
    211 401
     28 404
     25 500
$ awk '$9 >= 500' access.log | wc -l
25
$ awk '$9 ~ /^5/ {print $7}' access.log | sort | uniq -c | sort -rn
     16 /api/orders
      4 /
      2 /static/app.js
      2 /login
      1 /api/users
```

## Когда началось

Группировка по десятиминуткам показывает момент начала сбоя:

```console
$ grep -c 'Dec/2026:11:' access.log
200
$ awk '$4 >= "[07/Dec/2026:11:30" && $9 == 500' access.log | wc -l
16
$ awk '$9 == 500 {print substr($4, 14, 4) "0"}' access.log | sort | uniq -c
      2 10:00
      3 10:10
      1 10:20
      1 10:30
      1 10:40
      1 11:10
      7 11:30
      3 11:40
      6 11:50
```

Сравнение строк работает для времени внутри одних суток; названия месяцев строками не сортируются.

## Подозрительный клиент

```console
$ grep '^203.0.113.9 ' access.log | awk '{print $7, $9}' | sort | uniq -c
    211 /login 401
$ awk '$9 == 401 {n[$1]++} END {for (ip in n) if (n[ip] > 20) print ip, n[ip]}' access.log
203.0.113.9 211
```

Сотни ответов 401 на `/login` с одного адреса — подбор пароля.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [jq](../../tools/jq/overview.ru.md)
- [ripgrep](../../tools/ripgrep/overview.ru.md)
- [15 · Производительность и диагностика](../../modules/15-performance-troubleshooting/overview.ru.md)

## Источники

- [GNU awk manual](https://www.gnu.org/software/gawk/manual/gawk.html)
- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [sort invocation](https://www.gnu.org/software/coreutils/manual/html_node/sort-invocation.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
- [jq manual](https://jqlang.org/manual/)
