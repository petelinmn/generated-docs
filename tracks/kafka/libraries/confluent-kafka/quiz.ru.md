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
updated: 2026-12-08
---

# Квиз: confluent-kafka

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда выполняются callbacks доставки?

- A) При сборке мусора
- B) При вызове `poll` или `flush`
- C) В отдельном потоке сами
- D) Сразу в `produce`

<details><summary>Ответ</summary>

**B.** Клиент не вызывает Python-код сам.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что случится со скриптом без `flush` в конце?

- A) Будет исключение
- B) Брокер дочитает очередь
- C) Сообщения из очереди могут пропасть
- D) Всё отправится гарантированно

<details><summary>Ответ</summary>

**C.** Очередь живёт в процессе.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой ключ обязателен для потребителя с `subscribe`?

- A) `client.id`
- B) `transactional.id`
- C) `linger.ms`
- D) `group.id`

<details><summary>Ответ</summary>

**D.** Подписка работает через группу.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Включена ли идемпотентность по умолчанию в librdkafka?

- A) Нет
- B) Да
- C) Только с `acks=0`
- D) Только для транзакций через `subscribe`

<details><summary>Ответ</summary>

**A.** Включите `enable.idempotence`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делать при `BufferError`?

- A) Увеличить число партиций
- B) Вызвать `poll` и повторить
- C) Пересоздать продюсера
- D) Игнорировать

<details><summary>Ответ</summary>

**B.** Место освобождается при обслуживании callbacks.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `commit(message=msg)` с `msg.offset()==9` в группе:

- A) 8
- B) 0
- C) 10
- D) 9

<details><summary>Ответ</summary>

**C.** Хранится следующее смещение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где фиксировать обработанное при ребалансировке?

- A) В `on_assign`
- B) После `close`
- C) Это невозможно
- D) В `on_revoke`

<details><summary>Ответ</summary>

**D.** Партиция ещё ваша.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем плох авто-коммит для «не менее раза»?

- A) Может зафиксировать необработанное
- B) Всегда дублирует
- C) Отключает группу
- D) Замедляет `poll` вдвое

<details><summary>Ответ</summary>

**A.** Позиция сохраняется при выдаче сообщения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Java и Python пишут по ключу в одну тему. Что настроить?

- A) `group.id`
- B) `partitioner=murmur2_random`
- C) `acks=1`
- D) `linger.ms=0`

<details><summary>Ответ</summary>

**B.** Иначе ключи расходятся по партициям.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что увидит `read_committed` после abort?

- A) Пустую тему навсегда
- B) Ошибку
- C) Отменённых записей не увидит
- D) Все записи

<details><summary>Ответ</summary>

**C.** Отменённое фильтруется.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Обработка сообщения занимает 10 минут. Риск?

- A) Удаление темы
- B) Потеря смещений брокером
- C) Нет риска
- D) Исключение из группы по `max.poll.interval.ms`

<details><summary>Ответ</summary>

**D.** Увеличьте интервал или выносите обработку.
→ [Экспертная теория](expert.ru.md)

</details>
