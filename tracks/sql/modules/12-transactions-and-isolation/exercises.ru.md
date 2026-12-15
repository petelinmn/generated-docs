---
title: "Упражнения: транзакции и изоляция"
lang: ru
track: sql
kind: module
doc: exercises
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
status: draft
updated: 2026-12-15
---

# Упражнения: транзакции и изоляция

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Перевод денег

Напишите перевод 30 от Ann к Bob так, чтобы при нехватке средств не менялось ничего.

<details><summary>Подсказка</summary>

Транзакция + `CHECK`.

</details>

<details><summary>Решение</summary>

`BEGIN; UPDATE acc SET balance = balance - 30 WHERE id = 1; UPDATE acc SET balance = balance + 30 WHERE id = 2; COMMIT;` — `CHECK (balance >= 0)` отменит всю транзакцию при нехватке.

</details>

## 2. Счётчик без потерь

Два клиента одновременно увеличивают счётчик. Как избежать потерянного обновления?

<details><summary>Подсказка</summary>

Атомарное выражение.

</details>

<details><summary>Решение</summary>

`UPDATE counters SET n = n + 1 WHERE id = 1;` вместо чтения и записи из приложения.

</details>

## 3. Очередь заданий

Несколько воркеров берут по одному необработанному заданию без ожидания друг друга.

<details><summary>Подсказка</summary>

`FOR UPDATE SKIP LOCKED LIMIT 1`.

</details>

<details><summary>Решение</summary>

`WITH j AS (SELECT id FROM jobs WHERE status='new' ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED) UPDATE jobs SET status='run' FROM j WHERE jobs.id = j.id RETURNING jobs.*;`

</details>

## 4. Дежурные врачи

Как гарантировать, что хотя бы один врач остаётся на дежурстве при параллельных уходах?

<details><summary>Подсказка</summary>

`SERIALIZABLE` с повтором или блокировка общей строки.

</details>

<details><summary>Решение</summary>

`BEGIN ISOLATION LEVEL SERIALIZABLE; ...; COMMIT;` и повтор при SQLSTATE `40001`; либо `SELECT ... FOR UPDATE` по всем дежурным перед проверкой.

</details>
