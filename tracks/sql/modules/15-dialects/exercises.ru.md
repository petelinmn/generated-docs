---
title: "Упражнения: диалекты SQL"
lang: ru
track: sql
kind: module
doc: exercises
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
status: draft
updated: 2026-12-15
---

# Упражнения: диалекты SQL

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Перенос запроса

Перепишите `SELECT ... ORDER BY id LIMIT 10 OFFSET 20` для SQL Server.

<details><summary>Подсказка</summary>

`OFFSET … FETCH`.

</details>

<details><summary>Решение</summary>

`SELECT ... ORDER BY id OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY;`

</details>

## 2. NULL в сортировке

Сделайте порядок `NULL` одинаковым в PostgreSQL и SQL Server.

<details><summary>Подсказка</summary>

`CASE WHEN col IS NULL THEN 1 ELSE 0 END` первым ключом.

</details>

<details><summary>Решение</summary>

`ORDER BY CASE WHEN v IS NULL THEN 1 ELSE 0 END, v` — `NULL` везде последним.

</details>

## 3. Безопасная конкатенация

Склейте имя и фамилию, где фамилия может быть `NULL`, переносимо.

<details><summary>Подсказка</summary>

`COALESCE`.

</details>

<details><summary>Решение</summary>

`first || ' ' || COALESCE(last, '')` (PostgreSQL/SQLite) или `CONCAT(first, ' ', last)` (PostgreSQL/SQL Server).

</details>

## 4. Тест на SQLite

Почему тесты на SQLite не доказывают корректность запросов для PostgreSQL?

<details><summary>Подсказка</summary>

Типизация, `NULL`, деление на ноль.

</details>

<details><summary>Решение</summary>

SQLite динамически типизирован, `1/0` даёт `NULL`, нет многих типов и функций; ошибки, которые поймал бы PostgreSQL, проходят молча.

</details>
