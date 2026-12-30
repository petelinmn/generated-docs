---
title: "Упражнения: Полнотекстовый поиск и расширения"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Упражнения: Полнотекстовый поиск и расширения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Поиск по названию

**Задача:** найти товары по слову `ceramic` с сортировкой по рангу.

**Ожидаемый результат:** товары 1 и 4.

<details><summary>Подсказка</summary>

Столбец `search`.

</details>

<details><summary>Решение</summary>

```sql
SELECT id, name, ts_rank(search, q) AS rank
FROM products, websearch_to_tsquery('english','ceramic') q
WHERE search @@ q
ORDER BY rank DESC, id;
```

</details>

## 2. 🟡 Запасной путь

**Задача:** если полнотекстовый поиск пуст, показать похожие названия.

**Ожидаемый результат:** `Red teapot` для `teapto` при пороге 0.5.

<details><summary>Подсказка</summary>

Два CTE и `NOT EXISTS`.

</details>

<details><summary>Решение</summary>

```sql
SET pg_trgm.word_similarity_threshold = 0.5;
WITH exact AS (
  SELECT id, name FROM products WHERE search @@ websearch_to_tsquery('english','teapto')
)
SELECT id, name FROM exact
UNION ALL
SELECT id, name FROM products
WHERE NOT EXISTS (SELECT 1 FROM exact) AND 'teapto' <% name;
```

</details>

## 3. 🔴 Бронь без пересечений

**Задача:** разрешить стык броней (конец одной равен началу другой).

**Ожидаемый результат:** бронь с 11:00 до 12:00 после брони 10:00–11:00 вставляется.

<details><summary>Подсказка</summary>

Полуоткрытый интервал `[)`.

</details>

<details><summary>Решение</summary>

```sql
INSERT INTO booking VALUES (1,'[2026-12-01 11:00, 2026-12-01 12:00)');
```

Правая граница не входит в интервал, поэтому `&&` для соседних броней ложно.

</details>
