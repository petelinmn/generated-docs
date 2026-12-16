---
title: "Квиз: распределённая трассировка"
lang: ru
track: observability
kind: module
doc: quiz
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
status: draft
updated: 2026-12-16
---

# Квиз: распределённая трассировка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что общего у всех span трассы?

- A) Имя
- B) Длительность
- C) `trace_id`
- D) `span_id`

<details><summary>Ответ</summary>

**C.** Связывает их.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как контекст перешёл во «второй сервис»?

- A) Через глобальную переменную
- B) Через базу
- C) Никак
- D) Через заголовок `traceparent`

<details><summary>Ответ</summary>

**D.** `inject` и `extract`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой статус у неудачного платежа?

- A) `ERROR`
- B) `UNSET`
- C) `OK`
- D) `FAILED`

<details><summary>Ответ</summary>

**A.** Задан явно.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько трасс сохранилось из 10000 при 10%?

- A) Ни одной
- B) Около 1000
- C) Ровно 100
- D) Все

<details><summary>Ответ</summary>

**B.** Вероятностный отбор по идентификатору.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему одна и та же трасса получает одно решение?

- A) Всегда `DROP`
- B) По времени
- C) Оно зависит от `trace_id`
- D) Решение кэшируется на сервере

<details><summary>Ответ</summary>

**C.** Детерминированный отбор.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что теряет head sampling?

- A) Метрики
- B) Логи
- C) Заголовки
- D) Часть интересных трасс с ошибками

<details><summary>Ответ</summary>

**D.** Решают заранее.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какое имя span лучше?

- A) `GET /orders/{id}`
- B) `GET /orders/873`
- C) `request 2026-12-16`
- D) `ann@example.com`

<details><summary>Ответ</summary>

**A.** Низкая кардинальность.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какой kind у вызова другого сервиса?

- A) `CONSUMER`
- B) `CLIENT`
- C) `SERVER`
- D) `INTERNAL`

<details><summary>Ответ</summary>

**B.** Исходящий запрос.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что нужно tail sampling?

- A) Отключить контекст
- B) HTTP/1.1
- C) Все span трассы в одном месте
- D) Только корневой span

<details><summary>Ответ</summary>

**C.** Решение по целой трассе.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Для пакета из сообщений разных трасс берут…

- A) Один случайный родитель
- B) Новый `traceparent` без связей
- C) Baggage
- D) Links

<details><summary>Ответ</summary>

**D.** Несколько связей.
→ [Экспертная](expert.ru.md)

</details>
