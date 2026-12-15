---
title: "Упражнения: sQL в приложениях"
lang: ru
track: sql
kind: module
doc: exercises
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
status: draft
updated: 2026-12-15
---

# Упражнения: sQL в приложениях

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Починить инъекцию

Перепишите `conn.execute(f"DELETE FROM users WHERE name = '{name}'")` безопасно.

<details><summary>Подсказка</summary>

Плейсхолдер и кортеж значений.

</details>

<details><summary>Решение</summary>

`conn.execute("DELETE FROM users WHERE name = ?", (name,))`

</details>

## 2. Динамическая сортировка

Пользователь выбирает поле сортировки из формы. Как безопасно построить `ORDER BY`?

<details><summary>Подсказка</summary>

Словарь допустимых значений.

</details>

<details><summary>Решение</summary>

Сопоставить ввод с белым списком (`ALLOWED[order_by]`), отклонить остальное и только затем подставить имя столбца в текст запроса.

</details>

## 3. Убрать N+1

Цикл по заказам выполняет по запросу за позициями. Как сократить число запросов?

<details><summary>Подсказка</summary>

JOIN или `IN`.

</details>

<details><summary>Решение</summary>

Один JOIN `orders` с `order_items` либо два запроса: список заказов и `WHERE order_id IN (...)` для всех позиций, затем группировка в коде.

</details>

## 4. Безопасная миграция

Нужно добавить `NOT NULL` столбец `status` в большую таблицу без простоя. Опишите шаги.

<details><summary>Подсказка</summary>

expand → backfill → contract.

</details>

<details><summary>Решение</summary>

1) `ADD COLUMN status text` (nullable); 2) приложение пишет `status`; 3) заполнить старые строки пачками; 4) `SET NOT NULL` (или `CHECK … NOT VALID` и `VALIDATE`, чтобы сократить блокировку).

</details>
