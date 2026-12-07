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
updated: 2026-12-07
---

# Квиз: 07 · Обмен сообщениями

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Миллионы показаний датчиков в секунду:

- A) Table Storage
- B) Event Hubs
- C) Service Bus queue
- D) Event Grid

<details><summary>Ответ</summary>

**B.** Это поток.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Прочитанное из Event Hubs событие:

- A) Переходит в DLQ
- B) Копируется в Service Bus
- C) Остаётся до конца срока хранения
- D) Удаляется

<details><summary>Ответ</summary>

**C.** Это журнал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой уровень Service Bus не поддерживает сессии?

- A) Standard
- B) Premium
- C) Все поддерживают
- D) Basic

<details><summary>Ответ</summary>

**D.** Как и обнаружение дубликатов.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Максимальная длительность блокировки:

- A) 5 минут
- B) 1 минута
- C) 1 час
- D) Не ограничена

<details><summary>Ответ</summary>

**A.** Дальше только продление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Обработчик выполнил работу и упал до Complete:

- A) Считается выполненным
- B) Сообщение придёт снова
- C) Сообщение потеряно
- D) Сразу уйдёт в DLQ

<details><summary>Ответ</summary>

**B.** Нужна идемпотентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Окно обнаружения дубликатов по умолчанию:

- A) 7 дней
- B) Сутки
- C) 10 минут
- D) 20 секунд

<details><summary>Ответ</summary>

**C.** Настраивается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Webhook отвечает `400` на событие Event Grid:

- A) Повторы 24 часа
- B) Событие вернётся отправителю
- C) Подписка удаляется
- D) Повторов не будет

<details><summary>Ответ</summary>

**D.** Такие ошибки считаются неисправимыми.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 8 партиций и 12 экземпляров в одной consumer group:

- A) Четыре экземпляра простаивают
- B) Партиции разделятся
- C) Каждое событие читают все
- D) Ошибка запуска

<details><summary>Ответ</summary>

**A.** Один активный читатель на партицию.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Увеличить число партиций в Standard Event Hubs:

- A) Происходит само
- B) Нельзя
- C) Можно в любой момент
- D) Можно ночью

<details><summary>Ответ</summary>

**B.** Выбирайте заранее.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Outbox отправил сообщение дважды. Это:

- A) Невозможно
- B) Повод отключить повторы
- C) Ожидаемо: получатель идемпотентен
- D) Ошибка паттерна

<details><summary>Ответ</summary>

**C.** Гарантия — минимум один раз.
→ [Экспертная теория](expert.ru.md)

</details>
