---
title: "Квиз: 11 · WebSocket и потоки"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · WebSocket и потоки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выбрать для показа статуса заказа?

- A) WebSocket
- B) SSE
- C) GraphQL
- D) загрузку файла

<details>
<summary>Ответ</summary>


**B.** Говорит только сервер, а переподключение встроено в браузер. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `yield` в обработчике SSE?

<details>
<summary>Ответ</summary>


Сразу отправляет событие клиенту. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как сервер узнаёт об уходе собеседника?

<details>
<summary>Ответ</summary>


`receive_*` бросает `WebSocketDisconnect`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем `finally` в чате?

<details>
<summary>Ответ</summary>


Убрать соединение из списка при любом завершении. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `accept()`?

<details>
<summary>Ответ</summary>


Завершает рукопожатие WebSocket. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что нужно для продолжения SSE?

<details>
<summary>Ответ</summary>


`id` у событий и хранимый журнал. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему `Origin` проверяют вручную?

<details>
<summary>Ответ</summary>


CORS на WebSocket не действует. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что будет с рассылкой, если один клиент не читает, а очередей нет?

<details>
<summary>Ответ</summary>


`await send` задержит всех остальных. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чат работал, а после `--workers 4` часть сообщений пропадает. Почему?

<details>
<summary>Ответ</summary>


У каждого процесса свой список соединений. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 На десятой тысяче строк выгрузки случилась ошибка. Какой статус у ответа?

<details>
<summary>Ответ</summary>


`200`: заголовки уже отправлены, тело оборвётся. → [Экспертная теория](expert.ru.md)


</details>
