---
title: "Квиз: 10 · WebSocket и потоковые ответы"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · WebSocket и потоковые ответы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно показывать ход обработки заказа. Что проще всего подойдёт?

- A) WebSocket
- B) SSE
- C) gRPC
- D) обновление страницы

<details>
<summary>Ответ</summary>


**B.** Говорит только сервер, а браузер переподключится сам. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 События приходят клиенту пачкой с задержкой. Что забыто?

<details>
<summary>Ответ</summary>


`Flush`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем строка `: ping`?

<details>
<summary>Ответ</summary>


Чтобы посредники не закрыли молчащее соединение. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает `default` в `Publish`?

<details>
<summary>Ответ</summary>


Не ждёт медленного слушателя. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему сервер ответил 403 странице чужого сайта?

<details>
<summary>Ответ</summary>


`Accept` проверил `Origin`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 После добавления журнала потоки сломались. Почему?

<details>
<summary>Ответ</summary>


Обёртка скрыла `Flush`; нужен `Unwrap`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Поток обрывается ровно через 15 секунд. Причина?

<details>
<summary>Ответ</summary>


`WriteTimeout`; продлевайте срок `SetWriteDeadline`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что отправить клиенту, который отстал дальше хранимого журнала?

<details>
<summary>Ответ</summary>


Просьбу загрузить состояние заново. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Закроет ли `Shutdown` открытые WebSocket?

<details>
<summary>Ответ</summary>


Нет: закрывать их нужно самим. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему токен в адресе WebSocket — плохая идея?

<details>
<summary>Ответ</summary>


Адрес попадает в журналы; лучше одноразовый билет. → [Экспертная теория](expert.ru.md)


</details>
