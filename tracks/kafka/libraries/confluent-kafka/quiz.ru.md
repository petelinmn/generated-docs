---
title: "Квиз: confluent-kafka"
lang: ru
track: kafka
kind: library
doc: quiz
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-07
---

# Квиз: confluent-kafka

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что случится со скриптом без `flush` в конце?

- A) Брокер дочитает очередь
- B) Сообщения из очереди могут пропасть
- C) Всё отправится гарантированно
- D) Будет исключение

<details><summary>Ответ</summary>

**B.** Очередь живёт в процессе.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой ключ обязателен для потребителя с `subscribe`?

- A) `transactional.id`
- B) `linger.ms`
- C) `group.id`
- D) `client.id`

<details><summary>Ответ</summary>

**C.** Подписка работает через группу.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Включена ли идемпотентность по умолчанию в librdkafka?

- A) Да
- B) Только с `acks=0`
- C) Только для транзакций через `subscribe`
- D) Нет

<details><summary>Ответ</summary>

**D.** Включите `enable.idempotence`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что делать при `BufferError`?

- A) Вызвать `poll` и повторить
- B) Пересоздать продюсера
- C) Игнорировать
- D) Увеличить число партиций

<details><summary>Ответ</summary>

**A.** Место освобождается при обслуживании callbacks.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 После `commit(message=msg)` с `msg.offset()==9` в группе:

- A) 0
- B) 10
- C) 9
- D) 8

<details><summary>Ответ</summary>

**B.** Хранится следующее смещение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где фиксировать обработанное при ребалансировке?

- A) После `close`
- B) Это невозможно
- C) В `on_revoke`
- D) В `on_assign`

<details><summary>Ответ</summary>

**C.** Партиция ещё ваша.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем плох авто-коммит для «не менее раза»?

- A) Всегда дублирует
- B) Отключает группу
- C) Замедляет `poll` вдвое
- D) Может зафиксировать необработанное

<details><summary>Ответ</summary>

**D.** Позиция сохраняется при выдаче сообщения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Java и Python пишут по ключу в одну тему. Что настроить?

- A) `partitioner=murmur2_random`
- B) `acks=1`
- C) `linger.ms=0`
- D) `group.id`

<details><summary>Ответ</summary>

**A.** Иначе ключи расходятся по партициям.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что увидит `read_committed` после abort?

- A) Ошибку
- B) Отменённых записей не увидит
- C) Все записи
- D) Пустую тему навсегда

<details><summary>Ответ</summary>

**B.** Отменённое фильтруется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Обработка сообщения занимает 10 минут. Риск?

- A) Потеря смещений брокером
- B) Нет риска
- C) Исключение из группы по `max.poll.interval.ms`
- D) Удаление темы

<details><summary>Ответ</summary>

**C.** Увеличьте интервал или выносите обработку.
→ [Экспертная теория](expert.ru.md)

</details>
