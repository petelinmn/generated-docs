---
title: "Exercises: pagination"
lang: en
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

# Exercises: pagination

🌐 [Русский](exercises.ru.md) · **English**

> The `posts` table from the [minimal solution](basics.en.md).

## 1. 🟢 The second page of 10

<details><summary>Hint</summary>

`OFFSET 10`.

</details>

<details><summary>Solution</summary>


```sql
SELECT id FROM posts ORDER BY created DESC, id DESC OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;
```

</details>

## 2. 🟡 The same with keyset

<details><summary>Hint</summary>

Find the tenth row's key first.

</details>

<details><summary>Solution</summary>


```sql
DECLARE @c datetime2(3), @i int;
SELECT @c = created, @i = id FROM posts ORDER BY created DESC, id DESC OFFSET 9 ROWS FETCH NEXT 1 ROWS ONLY;
SELECT TOP (10) id FROM posts
WHERE created <= @c AND (created < @c OR id < @i)
ORDER BY created DESC, id DESC;
```

</details>

## 3. 🟡 Is there a next page

<details><summary>Hint</summary>

Ask for 11 rows.

</details>

<details><summary>Solution</summary>


```sql
SELECT CASE WHEN COUNT(*) > 10 THEN 1 ELSE 0 END AS has_next
FROM (SELECT TOP (11) id FROM posts ORDER BY created DESC, id DESC) AS page;
```

</details>
