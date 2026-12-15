---
title: "Упражнения: блокировки и изоляция"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
status: draft
updated: 2026-12-15
---

# Упражнения: блокировки и изоляция

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Порядок блокировок

Напишите функцию перевода между двумя счетами так, чтобы взаимная блокировка была невозможна при переводах в обе стороны.

<details><summary>Подсказка</summary>

Блокируйте строки в порядке возрастания `id`.

</details>

<details><summary>Решение</summary>

`SELECT … WHERE id IN (a, b) ORDER BY id FOR UPDATE`, затем два `UPDATE`: обе транзакции берут строки в одном порядке, цикл невозможен.

</details>

## 2. Своя очередь задач

Реализуйте таблицу `jobs` и запрос «взять следующую задачу и пометить обработанной» для нескольких параллельных обработчиков.

<details><summary>Подсказка</summary>

`UPDATE … WHERE id = (SELECT … FOR UPDATE SKIP LOCKED LIMIT 1) RETURNING id`.

</details>

<details><summary>Решение</summary>

`UPDATE jobs SET done = true WHERE id = (SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED) RETURNING id;` — каждый обработчик получает свою задачу без ожидания.

</details>

## 3. Оптимистичная блокировка

Добавьте столбец `version` и напишите обновление, которое теряет изменения только в явном виде: 0 затронутых строк означает конфликт.

<details><summary>Подсказка</summary>

Условие `WHERE id = ? AND version = ?` и `SET version = version + 1`.

</details>

<details><summary>Решение</summary>

`UPDATE t SET v = ?, version = version + 1 WHERE id = ? AND version = ?`; если `rowcount = 0`, прочитать заново и повторить.

</details>

## 4. Модель: апгрейд блокировки

В модели `LockManager` две транзакции сначала берут S на `x`, затем обе просят X. Что произойдёт и как это называется?

<details><summary>Подсказка</summary>

Каждая ждёт, пока другая отпустит S.

</details>

<details><summary>Решение</summary>

Каждая ждёт другую: `find_deadlock` вернёт цикл. Это взаимная блокировка из-за повышения блокировки (lock upgrade deadlock); избежать можно, сразу беря X (`FOR UPDATE`).

</details>
