---
title: "Полнотекстовый поиск и расширения: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Полнотекстовый поиск и расширения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Расширения

Расширение — набор объектов (функции, типы, операторы, классы индексов), который ставится одной командой.

```sql
SELECT name, default_version FROM pg_available_extensions ORDER BY name;
CREATE EXTENSION pg_trgm;
CREATE EXTENSION unaccent;
CREATE EXTENSION citext;
CREATE EXTENSION btree_gist;
```

| Расширение | Зачем |
|---|---|
| `pg_trgm` | похожесть строк, индекс для `ILIKE '%x%'` |
| `unaccent` | убирает диакритику |
| `citext` | регистронезависимый текст |
| `pgcrypto` | хеши паролей, шифрование |
| `btree_gist`, `btree_gin` | обычные типы в GiST/GIN-индексах |
| `pg_stat_statements` | статистика запросов, см. [эксплуатацию](../14-operations/advanced.ru.md) |
| `postgres_fdw` | таблицы на другом сервере |
| `ltree`, `hstore` | иерархии, пары ключ–значение |

`CREATE EXTENSION` действует в одной базе. Часть расширений (доверенные, trusted) может поставить владелец базы, остальные — суперпользователь; в облачных сервисах список ограничен провайдером.

## Триграммы

```sql
SELECT show_trgm('tea');
SELECT name, round(similarity(name,'teapto')::numeric,3) AS s,
             round(word_similarity('teapto',name)::numeric,3) AS ws
FROM products ORDER BY ws DESC, id;
```

```text
 {"  t"," te","ea ",tea}
      name      |   s   |  ws
----------------+-------+-------
 Red teapot     | 0.286 | 0.571
 Tea towel      | 0.231 | 0.429
 Glass mug      | 0.000 | 0.000
 Coffee grinder | 0.000 | 0.000
```

`similarity` сравнивает строки целиком, `word_similarity` — запрос с лучшим фрагментом. Операторы `%` и `<%` отсекают по порогам: 0.3 и 0.6 по умолчанию. Здесь оба отбора с опечаткой пусты (0.286 < 0.3 и 0.571 < 0.6), поэтому порог подбирают на своих данных:

```sql
SET pg_trgm.word_similarity_threshold = 0.5;
SELECT name FROM products WHERE 'teapto' <% name;   -- Red teapot
SELECT name FROM products ORDER BY 'teapto' <<-> name LIMIT 2;  -- Red teapot, Tea towel
```

Индекс ускоряет и поиск подстроки:

```sql
CREATE INDEX products_name_trgm ON products USING gin (name gin_trgm_ops);
SET enable_seqscan = off;  -- the table is tiny
EXPLAIN (COSTS OFF) SELECT id FROM products WHERE name ILIKE '%eapo%';
```

```text
 Bitmap Heap Scan on products
   Recheck Cond: (name ~~* '%eapo%'::text)
   ->  Bitmap Index Scan on products_name_trgm
         Index Cond: (name ~~* '%eapo%'::text)
```

Если из шаблона не извлекается ни одной триграммы (например `%ea%`), индекс читается целиком.

## unaccent и citext

```sql
SELECT unaccent('Crème brûlée café');              -- Creme brulee cafe
CREATE TEXT SEARCH CONFIGURATION en_unaccent (COPY = english);
ALTER TEXT SEARCH CONFIGURATION en_unaccent
  ALTER MAPPING FOR hword, hword_part, word WITH unaccent, english_stem;
SELECT to_tsvector('english','Crèmes'), to_tsvector('en_unaccent','Crèmes');  -- 'crèmes':1 | 'creme':1

CREATE TABLE users (email citext PRIMARY KEY);
INSERT INTO users VALUES ('Ann@Example.com');
SELECT * FROM users WHERE email = 'ann@example.com';  -- Ann@Example.com
INSERT INTO users VALUES ('ANN@example.com');          -- ERROR: duplicate key value
```

## Ограничение-исключение

`btree_gist` позволяет запретить пересекающиеся брони:

```sql
CREATE TABLE booking (room int, during tsrange,
  EXCLUDE USING gist (room WITH =, during WITH &&));
INSERT INTO booking VALUES (1,'[2026-12-01 10:00, 2026-12-01 11:00)');
INSERT INTO booking VALUES (1,'[2026-12-01 10:30, 2026-12-01 12:00)');
```

```text
ERROR:  conflicting key value violates exclusion constraint "booking_room_during_excl"
```

## Лучшие практики

- Расширения ставить миграциями.
- Конфигурацию поиска указывать явно.
- Совмещать: сначала полнотекстовый поиск, при пустой выдаче — триграммы.
- Перед обновлением сервера проверить, что расширения есть на новой версии.

## Частые ошибки

- ❌ GIN на часто обновляемой таблице без учёта стоимости записи.
- ❌ Ждать, что `ts_headline` вернёт безопасный HTML.
- ❌ Ранжировать миллионы совпадений: `ts_rank` читает каждое.

## Сравнение с другими треками

[OpenSearch](../../../opensearch/modules/06-relevance-tuning/overview.ru.md) учитывает редкость слова во всём корпусе (BM25); `ts_rank` смотрит только на сам документ.

## Связанные материалы

- [Функции](../07-views-functions/overview.ru.md)

## Источники

- [pg_trgm](https://www.postgresql.org/docs/17/pgtrgm.html)
- [unaccent](https://www.postgresql.org/docs/17/unaccent.html)
- [citext](https://www.postgresql.org/docs/17/citext.html)
- [btree_gist](https://www.postgresql.org/docs/17/btree-gist.html)
