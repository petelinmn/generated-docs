---
title: "curl"
lang: ru
track: linux
kind: library
doc: overview
slug: curl
part: 1
levels: [1, 2, 3, 4]
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl

🌐 **Русский** · [English](overview.en.md)

> Инструмент: curl — HTTP-клиент командной строки для проверки API, скриптов и диагностики.

## Коротко

**curl** передаёт данные по URL: чаще всего по HTTP и HTTPS, но также FTP, SCP, SMTP и другим протоколам. Он есть почти в любой системе и контейнере, поэтому это первый инструмент, чтобы узнать, что на самом деле отвечает сервер. За ним стоит библиотека libcurl, которую используют многие языки и программы.

## Ключевые идеи

- Тело ответа идёт в stdout, служебные сообщения — в stderr.
- **Код возврата 0 не означает успешный HTTP:** для этого нужен `-f` или `--fail-with-body`.
- `-v` показывает, что отправлено и получено.
- `-d` и `--json` превращают запрос в POST.
- Перенаправления не выполняются без `-L`.
- В скриптах задавайте таймауты: по умолчанию curl может ждать очень долго.

## Минимальный пример

```console
$ curl -sS --fail-with-body $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
{"error":"not found"}
exit 22
```

`$B` — адрес учебного сервера.

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Проверить API, заголовки, TLS | curl |
| Скачать файл или зеркалировать сайт рекурсивно | wget |
| Разобрать JSON из ответа | curl и [jq](../jq/overview.ru.md) |
| Коллекции запросов с командой | Bruno, Postman |
| Нагрузочное тестирование | k6, wrk |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | GET и POST, заголовки, JSON, сохранение в файл, `-v` |
| [2. Продвинутая теория](advanced.ru.md) | коды ошибок, редиректы, cookie, повторы, таймауты, замеры |
| [3. Экспертная теория](expert.ru.md) | справочник, соединения и TLS, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn linux curl level 5` |
| 6. Тесты | пока не созданы — `/learn linux curl level 6` |

## Связанные материалы

- Протокол: [HTTP](../../../networks/modules/05-http/overview.ru.md), [TLS](../../../networks/modules/06-tls/overview.ru.md)
- Сеть в Linux: [10 · Сеть](../../modules/10-networking/overview.ru.md)
- Разбор ответа: [jq](../jq/overview.ru.md)
- Проверка веб-сервера: [nginx](../nginx/overview.ru.md)
