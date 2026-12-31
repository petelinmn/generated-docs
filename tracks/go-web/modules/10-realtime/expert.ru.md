---
title: "10 · WebSocket и потоковые ответы: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# 10 · WebSocket и потоковые ответы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Поля SSE

| Поле | Смысл |
|---|---|
| `data:` | текст; несколько строк — несколько `data:` |
| `event:` | имя события, по умолчанию `message` |
| `id:` | номер, вернётся в `Last-Event-ID` |
| `retry:` | пауза перед переподключением, мс |
| `:` | комментарий |

Перевод строки внутри данных ломает формат: отправляйте JSON. Код 204 говорит браузеру больше не подключаться.

## Устройство WebSocket

- Запрос `GET` с `Upgrade: websocket`, ответ 101, дальше соединение уходит из-под HTTP (`Hijack`).
- Сообщения состоят из кадров; кадры от браузера закрыты маской.
- Служебные кадры: `ping`, `pong`, `close` с кодом и причиной.
- `coder/websocket` отвечает на `ping`, только пока кто-то читает. Если читать нечего — `CloseRead`.
- Сжатие `permessage-deflate` экономит трафик и тратит память на каждое соединение.

| Код закрытия | Причина |
|---|---|
| 1000 | обычное завершение |
| 1001 | сервер уходит, страница закрыта |
| 1006 | обрыв без кадра `close` |
| 1008 | нарушены правила |
| 1009 | сообщение велико |
| 1011 | ошибка сервера |

## Аутентификация

Браузер не добавит `Authorization` ни к `EventSource`, ни к `WebSocket`. Варианты: cookie с проверкой `Origin`; одноразовый билет, полученный обычным запросом и переданный в адресе; первое сообщение с токеном. Постоянный токен в адресе попадёт в журналы. Права проверяют и во время соединения: срок сессии мог закончиться.

## Подвохи

- HTTP/1.1: браузер держит не больше шести соединений на адрес, и SSE в шести вкладках займёт все. HTTP/2 снимает предел.
- Прокси накапливает ответ: для nginx — `X-Accel-Buffering: no`.
- `Shutdown` не закрывает WebSocket: соединение уже не принадлежит серверу HTTP.
- `http.TimeoutHandler` потоки не поддерживает.
- Тысяча соединений — это память, дескрипторы и таймеры, а не процессор.
- Массовое переподключение после перезапуска: добавьте случайную паузу.

## Вопросы с собеседований

<details>
<summary>SSE или WebSocket?</summary>


SSE — если говорит сервер; WebSocket — если нужен частый поток в обе стороны.


</details>

<details>
<summary>Зачем `Flush`?</summary>


Отправить буфер, не дожидаясь конца ответа.


</details>

<details>
<summary>Как сервер узнаёт, что клиент ушёл?</summary>


По `r.Context()` или по ошибке записи; без трафика — по `ping`.


</details>

<details>
<summary>Что делать с медленным клиентом?</summary>


Ограниченная очередь: пропускать, объединять или отключать.


</details>

<details>
<summary>Действует ли CORS на WebSocket?</summary>


Нет; сервер сам проверяет `Origin`.


</details>

<details>
<summary>Как не терять события при обрыве?</summary>


Номера, журнал последних событий и `Last-Event-ID`.


</details>

<details>
<summary>Как масштабировать на несколько копий?</summary>


Общий канал публикации; привязка клиента к копии не нужна.


</details>

<details>
<summary>Почему одна горутина пишет?</summary>


Порядок сообщений и один владелец соединения.


</details>

<details>
<summary>Как ужиться с `WriteTimeout`?</summary>


Продлевать срок через `ResponseController`.


</details>

<details>
<summary>Как передать токен?</summary>


Cookie, одноразовый билет или первое сообщение.


</details>

## Чек-лист code review

- Подписка удаляется всегда.
- Очереди ограничены, поведение при переполнении выбрано.
- Есть срок записи и `ping`.
- `Origin` и права проверены.
- Размер входящих сообщений ограничен.
- Описано, что клиент делает после обрыва.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [WebSocket и потоки в FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.ru.md)
- [Реальное время и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)

## Источники

- [RFC 6455: WebSocket](https://www.rfc-editor.org/rfc/rfc6455)
- [EventSource: connection limit](https://developer.mozilla.org/en-US/docs/Web/API/EventSource)
