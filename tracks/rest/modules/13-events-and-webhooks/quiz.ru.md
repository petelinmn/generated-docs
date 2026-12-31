---
title: "Квиз: 13 · События и вебхуки"
lang: ru
track: rest
kind: module
doc: quiz
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 13 · События и вебхуки

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто делает запрос при вебхуке?

- A) клиент к серверу по расписанию
- B) сервер на адрес клиента
- C) браузер
- D) прокси

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что напечатает send.py на второй строке?

<details><summary>Ответ</summary>

`repeat     (200, 'duplicate')` → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `Content-Type` потока SSE?

<details><summary>Ответ</summary>

`text/event-stream`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как сервер узнаёт, что досылать после обрыва?

<details><summary>Ответ</summary>

По `Last-Event-ID`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 События пришли не по порядку. Что поможет?

- [ ] A) версия объекта в событии
- [ ] B) запрос текущего состояния
- [ ] C) увеличить тайм-аут
- [ ] D) убрать подпись

<details><summary>Ответ</summary>

**A, B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что такое transactional outbox?

<details><summary>Ответ</summary>

Запись события в той же транзакции, что и изменение данных. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой риск несёт адрес вебхука от клиента?

<details><summary>Ответ</summary>

SSRF. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```python
if signature == expected:
    handle(json.loads(body))
    return 200
```

<details><summary>Ответ</summary>

Сравнение не постоянного времени, нет проверки времени и дедупликации, долгая работа до ответа. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Получатель записал `id` и упал до обработки. Что будет с повтором?

<details><summary>Ответ</summary>

Его примут за дубликат, событие потеряется. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `EventSource`, получив `204`?

- A) переподключается сразу
- B) прекращает переподключения
- C) ждёт `retry`
- D) вызывает `message`

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как не потерять события, если получатель был недоступен сутки?

<details><summary>Ключевые пункты ответа</summary>

- Долгие повторы и журнал доставок.
- Ручная переотправка.
- Адрес API со списком событий с курсором для сверки.

</details>
