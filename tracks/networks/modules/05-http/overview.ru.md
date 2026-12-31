---
title: "HTTP"
lang: ru
track: networks
kind: module
doc: overview
slug: 05-http
part: 1
levels: [1, 2, 3, 4]
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP

🌐 **Русский** · [English](overview.en.md)

## Коротко

**HTTP** (HyperText Transfer Protocol) — прикладной протокол «запрос — ответ» поверх TCP (в HTTP/3 — поверх QUIC): клиент отправляет запрос с методом, адресом и заголовками, сервер возвращает код статуса, заголовки и тело. Сам протокол **не хранит состояние** между запросами: всё, что нужно серверу, приходит в самом запросе (в том числе cookie).

## Ключевые идеи

- Запрос состоит из строки запроса (`GET /path HTTP/1.1`), заголовков и необязательного тела; ответ — из строки статуса (`HTTP/1.1 200 OK`), заголовков и тела.
- Метод описывает намерение: `GET` читает, `POST` создаёт или запускает действие, `PUT` заменяет, `DELETE` удаляет. Часть методов **идемпотентна**: повтор даёт тот же результат.
- Код статуса говорит о результате по первой цифре: 2xx — успех, 3xx — перенаправление, 4xx — ошибка клиента, 5xx — ошибка сервера.
- Заголовки несут метаданные: тип и длину тела, кеширование, аутентификацию, cookie.
- Соединение можно **переиспользовать** (keep-alive): в HTTP/1.1 это поведение по умолчанию.
- Кеширование (`Cache-Control`, `ETag`) снимает основную нагрузку: условный запрос возвращает `304` без тела.
- Браузер ограничивает чужие источники политикой одного источника; её смягчает **CORS**.

## Минимальный пример

```text
GET /hello HTTP/1.1
Host: localhost
Connection: close

HTTP/1.1 200 OK
Content-Type: text/plain
Content-Length: 5

hello
```

Запрос и ответ здесь показаны без служебных заголовков `Date` и `Server`. Рабочий пример с реальным сервером — в [базовой теории](basics.ru.md).

## Когда использовать и когда нет

- ✅ API и сайты, запрос-ответ, кеширование через прокси и CDN, простота отладки (текстовый формат HTTP/1.1).
- ❌ Двусторонний поток событий в реальном времени и очень низкая задержка — смотри WebSocket и RPC-протоколы в следующих модулях трека.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | формат сообщений, методы, статусы, заголовки, URL, cookie |
| [2. Продвинутая](advanced.ru.md) | keep-alive, chunked, условные запросы и кеш, диапазоны, редиректы, CORS |
| [3. Экспертная](expert.ru.md) | справочник методов и заголовков, версии протокола, подвохи, собеседование |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | не сгенерированы — `/learn networks 05-http level 5` |
| 6. Тесты | не сгенерированы — `/learn networks 05-http level 6` |

## Связанные материалы

- Пререквизиты: [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)
- Дальше: [TLS и HTTPS](../06-tls/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md); [WebSocket, SSE и RPC](../09-realtime-and-rpc/overview.ru.md) (в дорожной карте [трека](../../overview.ru.md)); [балансировка, прокси и CDN](../11-load-balancing-and-cdn/overview.ru.md)
- В других треках: [Python](../../../python/overview.ru.md), [system design](../../../system-design/overview.ru.md), [криптография](../../../cryptography/overview.ru.md)
- Архитектурный стиль поверх HTTP: [REST](../../../software-design/modules/15-rest-architecture/overview.ru.md)
- Безопасность приложений: [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- Инструмент: [curl](../../../linux/tools/curl/overview.ru.md)
- Практика для API: [REST API · HTTP для API](../../../rest/modules/01-http-basics/overview.ru.md)
