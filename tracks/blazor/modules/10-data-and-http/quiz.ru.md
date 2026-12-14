---
title: "Квиз: данные и HTTP"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: данные и HTTP

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Как отличить «грузится» от «пусто»?

<details><summary>Ответ</summary>

`null` и пустая коллекция. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где отменять запрос при уходе со страницы?

<details><summary>Ответ</summary>

В `Dispose`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делать с ответом 404 для записи?

<details><summary>Ответ</summary>

Обработать как «не найдено», а не как сбой. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Чем `[StreamRendering]` полезен?

<details><summary>Ответ</summary>

Страница появляется сразу, данные подставляются позже. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Нужна ли для него интерактивность?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Поиск показывает результат предыдущего запроса. Почему?

<details><summary>Ответ</summary>

Старый запрос не отменяется. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 «A second operation was started on this context». Причина?

<details><summary>Ответ</summary>

Один `DbContext` на circuit. → [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Можно ли настроить клиентский сертификат в обработчике `HttpClient` в WebAssembly?

<details><summary>Ответ</summary>

Нет: запросы выполняет браузер. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Нужно ли серверному компоненту вызывать свой API по HTTP?

<details><summary>Ответ</summary>

Нет, вызывать сервис. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: спроектируйте доступ к данным для компонента в режиме Auto.

<details><summary>Ключевые пункты ответа</summary>

- Интерфейс в общем проекте.
- Серверная реализация читает БД, клиентская вызывает API.
- Обе зарегистрированы, ответы сохраняются при пререндеринге.

</details>
