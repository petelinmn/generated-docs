---
title: "Упражнения: пагинация"
lang: ru
track: mssql
kind: recipe
doc: exercises
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: пагинация

🌐 **Русский** · [English](exercises.en.md)

> Таблица `posts` из [минимального решения](basics.ru.md).

## 1. 🟢 Вторая страница по 10

<details><summary>Подсказка</summary>

`OFFSET 10`.

</details>

<details><summary>Решение</summary>


```sql
SELECT id FROM posts ORDER BY created DESC, id DESC OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;
```

</details>

## 2. 🟡 То же через keyset

<details><summary>Подсказка</summary>

Сначала найдите ключ десятой строки.

</details>

<details><summary>Решение</summary>


```sql
DECLARE @c datetime2(3), @i int;
SELECT @c = created, @i = id FROM posts ORDER BY created DESC, id DESC OFFSET 9 ROWS FETCH NEXT 1 ROWS ONLY;
SELECT TOP (10) id FROM posts
WHERE created <= @c AND (created < @c OR id < @i)
ORDER BY created DESC, id DESC;
```

</details>

## 3. 🟡 Есть ли следующая страница

<details><summary>Подсказка</summary>

Запросите 11 строк.

</details>

<details><summary>Решение</summary>


```sql
SELECT CASE WHEN COUNT(*) > 10 THEN 1 ELSE 0 END AS has_next
FROM (SELECT TOP (11) id FROM posts ORDER BY created DESC, id DESC) AS page;
```

</details>
