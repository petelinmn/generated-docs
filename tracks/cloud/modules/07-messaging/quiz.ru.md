---
title: "Квиз: 07 · Обмен сообщениями"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: 07 · Обмен сообщениями

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Платёжное поручение с гарантиями — это:

- A) CDN
- B) Service Bus
- C) Event Grid
- D) Event Hubs

<details><summary>Ответ</summary>

**B.** Нужны подтверждения и DLQ.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Миллионы показаний датчиков в секунду:

- A) Event Grid
- B) Table Storage
- C) Event Hubs
- D) Service Bus queue

<details><summary>Ответ</summary>

**C.** Это поток.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Прочитанное из Event Hubs событие:

- A) Удаляется
- B) Переходит в DLQ
- C) Копируется в Service Bus
- D) Остаётся до конца срока хранения

<details><summary>Ответ</summary>

**D.** Это журнал.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой уровень Service Bus не поддерживает сессии?

- A) Basic
- B) Standard
- C) Premium
- D) Все поддерживают

<details><summary>Ответ</summary>

**A.** Как и обнаружение дубликатов.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Максимальная длительность блокировки:

- A) Не ограничена
- B) 5 минут
- C) 1 минута
- D) 1 час

<details><summary>Ответ</summary>

**B.** Дальше только продление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Обработчик выполнил работу и упал до Complete:

- A) Сразу уйдёт в DLQ
- B) Считается выполненным
- C) Сообщение придёт снова
- D) Сообщение потеряно

<details><summary>Ответ</summary>

**C.** Нужна идемпотентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Окно обнаружения дубликатов по умолчанию:

- A) 20 секунд
- B) 7 дней
- C) Сутки
- D) 10 минут

<details><summary>Ответ</summary>

**D.** Настраивается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Webhook отвечает `400` на событие Event Grid:

- A) Повторов не будет
- B) Повторы 24 часа
- C) Событие вернётся отправителю
- D) Подписка удаляется

<details><summary>Ответ</summary>

**A.** Такие ошибки считаются неисправимыми.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 8 партиций и 12 экземпляров в одной consumer group:

- A) Ошибка запуска
- B) Четыре экземпляра простаивают
- C) Партиции разделятся
- D) Каждое событие читают все

<details><summary>Ответ</summary>

**B.** Один активный читатель на партицию.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Увеличить число партиций в Standard Event Hubs:

- A) Можно ночью
- B) Происходит само
- C) Нельзя
- D) Можно в любой момент

<details><summary>Ответ</summary>

**C.** Выбирайте заранее.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Outbox отправил сообщение дважды. Это:

- A) Ошибка паттерна
- B) Невозможно
- C) Повод отключить повторы
- D) Ожидаемо: получатель идемпотентен

<details><summary>Ответ</summary>

**D.** Гарантия — минимум один раз.
→ [Экспертная теория](expert.ru.md)

</details>
