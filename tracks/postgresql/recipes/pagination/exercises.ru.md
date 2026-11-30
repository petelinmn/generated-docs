---
title: "Упражнения: пагинация"
lang: ru
track: postgresql
kind: recipe
doc: exercises
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: пагинация

🌐 **Русский** · [English](exercises.en.md)

> Таблица `posts` — из [минимального решения](basics.ru.md).

## 1. 🟢 Вторая страница по 5

**Задача:** получите первую страницу из 5 и по её последней строке — вторую.

<details><summary>Подсказка</summary>

`(created_at, id) < (...)`.

</details>

<details><summary>Решение</summary>

```sql
WITH first AS (
    SELECT created_at, id FROM posts ORDER BY created_at DESC, id DESC LIMIT 5
), last AS (
    SELECT created_at, id FROM first ORDER BY created_at, id LIMIT 1
)
SELECT p.id FROM posts p, last
WHERE (p.created_at, p.id) < (last.created_at, last.id)
ORDER BY p.created_at DESC, p.id DESC LIMIT 5;
```

В приложении курсор приходит параметрами, а не подзапросом.

</details>

## 2. 🟡 Страница назад

**Задача:** получите 3 строки перед курсором `('2026-01-24 03:31+00', 99995)` в обычном порядке вывода.

<details><summary>Подсказка</summary>

`>` с сортировкой по возрастанию, затем пересортировать.

</details>

<details><summary>Решение</summary>

```sql
SELECT * FROM (
    SELECT id, created_at FROM posts
    WHERE (created_at, id) > ('2026-01-24 03:31+00', 99995)
    ORDER BY created_at, id LIMIT 3
) page
ORDER BY created_at DESC, id DESC;
```

Внутренний запрос берёт ближайшие к курсору строки, внешний возвращает привычный порядок.

</details>

## 3. 🔴 Пагинация с фильтром

**Задача:** листайте только записи с заголовком на `7` в конце, читая по индексу не всю таблицу.

<details><summary>Подсказка</summary>

Частичный индекс с тем же предикатом.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX posts_sevens ON posts (created_at DESC, id DESC) WHERE title LIKE '%7';
SELECT id, title FROM posts WHERE title LIKE '%7' ORDER BY created_at DESC, id DESC LIMIT 3;
```

Предикат запроса должен совпадать с предикатом индекса.

</details>
