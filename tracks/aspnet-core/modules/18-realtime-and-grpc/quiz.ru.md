---
title: "Квиз: SignalR и gRPC"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 18-realtime-and-grpc
part: 3
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: SignalR и gRPC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выбрать для ленты уведомлений только от сервера?

<details><summary>Ответ</summary>

SSE. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой транспорт SignalR пробует первым?

<details><summary>Ответ</summary>

WebSocket. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```csharp
class Counter : Hub { private int count; public int Increment() => ++count; }
```

<details><summary>Ответ</summary>

Хаб создаётся на каждый вызов, результат всегда 1. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Кто получит сообщение в `Clients.Group("a")`?

<details><summary>Ответ</summary>

Соединения из группы `a`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как gRPC сообщает о неверном аргументе?

- A) `400`
- B) статус `InvalidArgument`
- C) исключение сериализации

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Можно ли переиспользовать номер удалённого поля?

<details><summary>Ответ</summary>

Нет: старые клиенты прочтут его как прежнее. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что в `.proto` задаёт серверный поток?

<details><summary>Ответ</summary>

`returns (stream T)`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно двум копиям приложения с SignalR?

<details><summary>Ответ</summary>

Backplane. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Где gRPC передаёт статус вызова?

<details><summary>Ответ</summary>

В трейлерах HTTP/2. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что увидит клиент при `InvalidOperationException` в хабе?

<details><summary>Ответ</summary>

Общее сообщение без подробностей. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Вызывается ли gRPC из браузера напрямую?

<details><summary>Ответ</summary>

Нет, нужен gRPC-Web. → [Экспертная теория](expert.ru.md)

</details>
