---
title: "Квиз: Interactive Server"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: Interactive Server

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Пользователь открыл приложение в трёх вкладках. Сколько circuit-ов?

<details><summary>Ответ</summary>

Три. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что переживёт паузу: поле или свойство с `[PersistentState]`?

<details><summary>Ответ</summary>

Свойство с `[PersistentState]`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт после F5?

<details><summary>Ответ</summary>

Новый circuit, состояние в памяти прежнего потеряно. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где живут компоненты? A. В браузере B. На сервере C. В SignalR Service

<details><summary>Ответ</summary>

B; SignalR Service только передаёт сообщения. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Найдите ошибку: компонент подписывается на событие singleton и не отписывается.

<details><summary>Ответ</summary>

Утечка: singleton держит компонент; отпишитесь в `Dispose`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему обработчик события singleton вызывает `InvokeAsync`?

<details><summary>Ответ</summary>

Событие пришло не в контексте этого circuit-а. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно для нескольких серверов? (несколько) A. Нужны sticky sessions. B. Circuit переезжает сам. C. Azure SignalR Service необязателен.

<details><summary>Ответ</summary>

A и C. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Значение `DisconnectedCircuitRetentionPeriod` по умолчанию?

<details><summary>Ответ</summary>

3 минуты. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как передать из JavaScript 5 МБ?

<details><summary>Ответ</summary>

Потоком (`IJSStreamReference`), а не одним сообщением. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где измерить длительность обработки каждого входящего сообщения?

<details><summary>Ответ</summary>

`CircuitHandler.CreateInboundActivityHandler`. → [Экспертная теория](expert.ru.md)

</details>
