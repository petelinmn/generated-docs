---
title: "Обмен в реальном времени и RPC"
lang: ru
track: networks
kind: module
doc: overview
slug: 09-realtime-and-rpc
part: 2
levels: [1, 2, 3, 4]
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Обмен в реальном времени и RPC

🌐 **Русский** · [English](overview.en.md)

## Коротко

Обычный [HTTP](../05-http/overview.ru.md) устроен как «запрос — ответ»: сервер сам ничего не присылает. Для чатов, котировок и уведомлений нужны способы, когда сервер отправляет данные первым. Их три: **длинный опрос** (long polling), **Server-Sent Events** (SSE, поток событий от сервера к клиенту поверх HTTP) и **WebSocket** (двунаправленный канал после «апгрейда» HTTP-соединения). Отдельная задача — вызывать функции на другой машине как локальные: это **RPC** (remote procedure call), самый известный вариант — gRPC поверх [HTTP/2](../07-http2-http3/overview.ru.md) и Protocol Buffers.

## Ключевые идеи

- Опрос и длинный опрос обходятся без новых протоколов, но тратят соединения и добавляют задержку.
- SSE — односторонний текстовый поток `text/event-stream`: просто, с автоматическим переподключением и `Last-Event-ID`.
- WebSocket начинается с HTTP-запроса `Upgrade`, затем соединение переходит на свои **кадры** (frames); клиентские кадры маскируются.
- Все три способа работают поверх [TCP](../03-tcp-and-udp/overview.ru.md), а значит, снова нужны [кадрирование](../08-sockets/advanced.ru.md) и таймауты.
- RPC скрывает сеть за вызовом функции, но ошибки, таймауты и повторы никуда не деваются.
- gRPC: сообщения Protocol Buffers с префиксом длины, потоки поверх HTTP/2, дедлайны и коды статусов.
- Для запросов с ответами по `id` одно соединение может нести много вызовов одновременно (мультиплексирование).

## Минимальный пример

Ответ сервера на запрос апгрейда до WebSocket вычисляется из ключа клиента:

```python
import base64
import hashlib

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


# the example key from RFC 6455, section 1.3
key = "dGhlIHNhbXBsZSBub25jZQ=="
print(accept_key(key))
print(accept_key(key) == "s3pPLMBiTxaQ9kYGzzhZRbK+xOo=")
```

```text
s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
True
```

## Когда использовать и когда нет

- ✅ SSE: ленты, прогресс задач, уведомления, когда клиент только слушает.
- ✅ WebSocket: чаты, игры, совместное редактирование — нужен обмен в обе стороны с малой задержкой.
- ✅ gRPC: связь между внутренними сервисами с чётким контрактом.
- ❌ Если данные меняются раз в минуту, хватит обычного опроса.
- ❌ gRPC из браузера напрямую не работает без прокси (gRPC-Web).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | способы «сервер пишет первым», WebSocket: рукопожатие и кадры, SSE |
| [2. Продвинутая теория](advanced.ru.md) | управляющие кадры и фрагментация, переподключение, RPC: кадры, Protocol Buffers, мультиплексирование |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи (маска, UTF-8, отрицательные числа в varint), вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn networks 09-realtime-and-rpc level 5` |
| 6. Тесты | пока не сгенерированы — `/learn networks 09-realtime-and-rpc level 6` |

## Связанные материалы

- Пререквизиты: [HTTP](../05-http/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md)
- Дальше: [управление перегрузкой](../10-congestion-control/overview.ru.md) и остальные модули [дорожной карты](../../overview.ru.md)
- В других треках: [Python](../../../python/overview.ru.md) (`asyncio`), [Linux](../../../linux/overview.ru.md)
- [11 · WebSocket и потоки (FastAPI)](../../../fastapi/modules/11-websockets-and-streaming/overview.ru.md)
- [10 · WebSocket и потоковые ответы (Go web)](../../../go-web/modules/10-realtime/overview.ru.md)
- В дизайне API: [REST API · События и вебхуки](../../../rest/modules/13-events-and-webhooks/overview.ru.md)
