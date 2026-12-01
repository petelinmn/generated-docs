---
title: "Очередь заданий: масштаб и альтернативы"
lang: ru
track: mssql
kind: recipe
doc: expert
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Очередь заданий: масштаб и альтернативы

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подвохи

- `READPAST` пропускает заблокированные строки: порядок обработки не строго FIFO.
- Без индекса по готовым заданиям захват читает и блокирует лишнее.
- `READPAST` имеет ограничения по уровням изоляции: при RCSI может потребоваться подсказка `READCOMMITTEDLOCK` — проверяйте на своей базе.
- Таблица с постоянными вставками и удалениями требует наблюдения за фрагментацией и ростом.

## Когда брать брокер

| Признак | Решение |
|---|---|
| задания рождаются в той же транзакции, что и данные | таблица (transactional outbox) |
| много потребителей разных типов, большой поток | [Kafka](../../../kafka/overview.ru.md) или [RabbitMQ](../../../rabbitmq/overview.ru.md) |
| встроенная очередь базы | Service Broker |

Преимущество таблицы: задание и бизнес-изменение фиксируются атомарно.

## Вопросы с собеседований

**1. Как не отдать задание двоим?**

<details><summary>Ответ</summary>

Захват одной инструкцией с `UPDLOCK`.

</details>

**2. Зачем `READPAST`?**

<details><summary>Ответ</summary>

Не ждать чужие строки.

</details>

**3. Почему не держать транзакцию всю обработку?**

<details><summary>Ответ</summary>

Блокировки, рост журнала, потеря соединения.

</details>

**4. Что такое аренда?**

<details><summary>Ответ</summary>

Временное владение со сроком.

</details>

**5. Гарантия exactly-once?**

<details><summary>Ответ</summary>

Нет, как минимум один раз; нужна идемпотентность.

</details>

**6. Что с ядовитым заданием?**

<details><summary>Ответ</summary>

Ограничить попытки и пометить `failed`.

</details>

**7. Подвох: гарантирован ли порядок?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что такое outbox?**

<details><summary>Ответ</summary>

Запись сообщения в той же транзакции для последующей отправки.

</details>

**9. Что мониторить?**

<details><summary>Ответ</summary>

Возраст очереди и ошибки.

</details>

**10. Какой индекс нужен?**

<details><summary>Ответ</summary>

Фильтрованный по готовым заданиям.

</details>

## Шпаргалка

- Захват: `UPDLOCK, READPAST, ROWLOCK` + `OUTPUT`.
- Аренда и возврат.
- Идемпотентный обработчик.

## Источники

- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)
- [Service Broker](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-service-broker?view=sql-server-ver16)

## Связанные материалы

- [Идемпотентность в проектировании](../../../system-design/overview.ru.md)
