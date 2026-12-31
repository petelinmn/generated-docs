---
title: "Квиз: 11 · Надёжность"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Надёжность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что остановит долгий запрос на сервере?

- A) `tokio::time::timeout`
- B) `statement_timeout`
- C) `acquire_timeout`
- D) `drop(pool)`

<details>
<summary>Ответ</summary>


**B.** Остальное прекращает лишь ожидание в программе. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Кто и когда создаёт ключ идемпотентности?

<details>
<summary>Ответ</summary>


Отправитель, до первой попытки. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Повторять ли нарушение `UNIQUE`?

<details>
<summary>Ответ</summary>


Нет, результат не изменится. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Идемпотентен ли `stock = stock - 1`?

<details>
<summary>Ответ</summary>


Нет: каждый повтор уменьшит остаток. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что вернёт `INSERT … ON CONFLICT DO NOTHING RETURNING id` при повторе?

<details>
<summary>Ответ</summary>


Ноль строк. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что повторяют при `40001`?

<details>
<summary>Ответ</summary>


Всю транзакцию с чтения. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Обработчик упал посреди задачи в опыте с очередью. Что будет с задачей?

<details>
<summary>Ответ</summary>


Удаление откатится, и её возьмёт другой. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему письмо может уйти дважды?

<details>
<summary>Ответ</summary>


Процесс упал после отправки, но до фиксации. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Связь пропала на `COMMIT`. Заказ создан?

<details>
<summary>Ответ</summary>


Неизвестно: проверяют по ключу или `pg_xact_status`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем помогает `connect_lazy`?

<details>
<summary>Ответ</summary>


Сервис запускается без базы и сообщает о неготовности. → [Экспертная теория](expert.ru.md)


</details>
