---
title: "Другие индексные структуры: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Другие индексные структуры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [B-деревья](../02-btree/basics.ru.md) · **Время:** ~2 ч

B-дерево хорошо отвечает на «равно», «больше» и «между» по упорядоченному ключу. Но есть вопросы, на которые оно отвечает плохо: «содержит ли массив это значение?», «какие документы содержат слово?», «какие точки лежат в прямоугольнике?», «какие строки лежат рядом в файле?». Для них придуманы другие индексные структуры. В этом модуле — идея каждой из них, маленькая модель на Python 3.14 и проверка в PostgreSQL 17.5. Вывод скопирован из запусков.

## Хеш-индекс

Хеш-индекс применяет функцию к ключу и по результату сразу находит «корзину» (bucket). Это даёт поиск за почти постоянное время, но **только по равенству**: порядка у хешей нет, диапазоны недоступны.

```sql
CREATE TABLE kv (k text, v int);
INSERT INTO kv SELECT 'key-' || g, g FROM generate_series(1, 200000) g;
CREATE INDEX kv_btree ON kv USING btree (k);
CREATE INDEX kv_hash ON kv USING hash (k);
ANALYZE kv;
SELECT c.relname, am.amname, pg_size_pretty(pg_relation_size(c.oid)) AS size
FROM pg_class c JOIN pg_am am ON am.oid = c.relam
WHERE c.relnamespace = 'di14'::regnamespace AND c.relname IN ('kv_btree', 'kv_hash') ORDER BY c.relname;
```

```text
 relname  | amname |  size
----------+--------+---------
 kv_btree | btree  | 6168 kB
 kv_hash  | hash   | 6600 kB
(2 rows)
```

В PostgreSQL хеш-индекс по 200 000 текстовых ключей занял 6600 kB против 6168 kB у B-дерева: выигрыша по размеру на таких ключах нет. Планировщик использует хеш-индекс для равенства и не может использовать его для диапазона:

```sql
SET enable_indexscan = on;
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k = 'key-777';
DROP INDEX kv_btree;
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k = 'key-777';
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k > 'key-9999' ORDER BY k;
```

```text
             QUERY PLAN
-------------------------------------
 Index Scan using kv_hash on kv
   Index Cond: (k = 'key-777'::text)
(2 rows)

             QUERY PLAN
-------------------------------------
 Index Scan using kv_hash on kv
   Index Cond: (k = 'key-777'::text)
(2 rows)

                  QUERY PLAN
----------------------------------------------
 Gather Merge
   Workers Planned: 1
   ->  Sort
         Sort Key: k
         ->  Parallel Seq Scan on kv
               Filter: (k > 'key-9999'::text)
(6 rows)
```

Запрос `k = 'key-777'` решается `Index Scan using kv_hash`; запрос `k > …` возвращается к последовательному чтению (в этом запуске параллельному). Внутри индекса — метастраница с числом корзин и записей:

```sql
SELECT version, ntuples, ffactor, bsize, maxbucket FROM hash_metapage_info(get_raw_page('di14.kv_hash', 0));
```

```text
 version | ntuples | ffactor | bsize | maxbucket
---------+---------+---------+-------+-----------
       4 |  200000 |     307 |  8152 |       767
(1 row)
```

## Битовые карты (bitmap)

Для столбцов с **малым числом значений** (статус, регион) можно хранить для каждого значения битовую маску: бит `i` равен 1, если в строке `i` это значение. Условия `AND`/`OR` по нескольким столбцам превращаются в побитовые операции над масками:

```python
import random
random.seed(1)
N = 100_000
status = [random.choice(["new", "paid", "shipped", "returned"]) for _ in range(N)]
region = [random.choice(["eu", "us", "asia"]) for _ in range(N)]

def build_bitmaps(column):
    """One bitmap (a Python int used as a bit set) per distinct value: bit i is 1 if row i has the value."""
    bitmaps = {}
    for i, v in enumerate(column):
        bitmaps[v] = bitmaps.get(v, 0) | (1 << i)
    return bitmaps

b_status, b_region = build_bitmaps(status), build_bitmaps(region)
```

```python
# (build_bitmaps, b_status, b_region, status, region, N from above)
hits = b_status["paid"] & b_region["eu"]               # WHERE status = 'paid' AND region = 'eu': one AND of two bitmaps
print("rows matched via bitmap AND:", hits.bit_count())
print("rows matched via full scan :", sum(1 for s, r in zip(status, region) if s == "paid" and r == "eu"))
either = b_status["new"] | b_status["returned"]        # OR is a bitwise OR
print("status IN (new, returned)  :", either.bit_count())
print("bitmap size of one value   :", b_status["paid"].bit_length() // 8, "bytes  (N/8 =", N // 8, ")")
```

```text
rows matched via bitmap AND: 8467
rows matched via full scan : 8467
status IN (new, returned)  : 50222
bitmap size of one value   : 12499 bytes  (N/8 = 12500 )
```

`status = 'paid' AND region = 'eu'` решается одним побитовым `AND` двух масок и даёт тот же результат (8467 строк), что и полный перебор. Маска значения занимает около N/8 байт. Такие **bitmap-индексы** используются в аналитических СУБД (Oracle, а также как сжатые bitmap в колоночных системах, см. [модуль 10](../10-columnar-storage/basics.ru.md)). PostgreSQL не хранит bitmap-индексов, но строит битовые карты **во время выполнения** (`Bitmap Index Scan` → `Bitmap Heap Scan`), чтобы объединять несколько индексов и читать страницы таблицы по порядку.

## Инвертированный индекс и GIN

Для полнотекстового поиска и массивов нужен **инвертированный индекс** (inverted index): для каждого **термина** хранится отсортированный список документов (posting list).

```python
import re
docs = {
    1: "the quick brown fox jumps over the lazy dog",
    2: "a quick brown dog outpaces a quick fox",
    3: "the lazy cat sleeps all day",
    4: "foxes are quick and dogs are lazy",
}
def tokens(text):
    return re.findall(r"[a-z]+", text.lower())

index = {}                                              # term -> sorted list of document ids (a posting list)
for doc_id, text in docs.items():
    for term in set(tokens(text)):
        index.setdefault(term, []).append(doc_id)

def search_all(*terms):
    """AND query: intersect the posting lists, starting from the shortest one."""
    lists = sorted((index.get(t, []) for t in terms), key=len)
    result = set(lists[0])
    for lst in lists[1:]:
        result &= set(lst)
    return sorted(result)
```

```python
# (docs, index, search_all from above)
print("posting list of 'quick':", index["quick"])
print("posting list of 'lazy' :", index["lazy"])
print("quick AND lazy         :", search_all("quick", "lazy"))
print("quick AND fox          :", search_all("quick", "fox"))
print("number of distinct terms:", len(index))
```

```text
posting list of 'quick': [1, 2, 4]
posting list of 'lazy' : [1, 3, 4]
quick AND lazy         : [1, 4]
quick AND fox          : [1, 2]
number of distinct terms: 18
```

Запрос «`quick` и `lazy`» — пересечение двух коротких списков: документы 1 и 4. Перебирать все документы не нужно. В PostgreSQL эту идею реализует **GIN** (Generalized Inverted Index): индекс по составным значениям — массивам, `jsonb`, `tsvector` — где «термин» — элемент значения.

```sql
CREATE TABLE posts (id serial PRIMARY KEY, tags text[], body text);
INSERT INTO posts (tags, body)
SELECT ARRAY[(ARRAY['db','sql','rust','go','cloud','ml'])[1 + g % 6], (ARRAY['intro','deep','tips'])[1 + g % 3]],
       'post number ' || g || ' about ' || (ARRAY['indexes','storage','locks','replication'])[1 + g % 4]
FROM generate_series(1, 100000) g;
ANALYZE posts;
EXPLAIN (COSTS OFF) SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Seq Scan on posts
         Filter: (tags @> '{rust,tips}'::text[])
(3 rows)
```

Без индекса поиск `tags @> ARRAY['rust','tips']` читает всю таблицу (`Seq Scan`). С GIN:

```sql
CREATE INDEX posts_tags_gin ON posts USING gin (tags);
ANALYZE posts;
EXPLAIN (COSTS OFF) SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
                        QUERY PLAN
-----------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on posts
         Recheck Cond: (tags @> '{rust,tips}'::text[])
         ->  Bitmap Index Scan on posts_tags_gin
               Index Cond: (tags @> '{rust,tips}'::text[])
(5 rows)

 count
-------
 16667
(1 row)
```

План использует `Bitmap Index Scan on posts_tags_gin`, ответ — 16667 строк.

## Полнотекстовый поиск

Текст превращается в `tsvector`: нормализованные термины (**лексемы**, lexeme) с позициями; стоп-слова (the, are) выброшены, слова приведены к основе (`queries` → `queri`, `running` → `run`).

```sql
CREATE TABLE articles (id serial PRIMARY KEY, title text, body text);
INSERT INTO articles (title, body) VALUES
 ('B-trees', 'A B-tree keeps keys sorted and supports range scans'),
 ('Hash indexes', 'A hash index supports only equality lookups'),
 ('Full-text search', 'Full-text search uses inverted indexes and lexemes'),
 ('Running queries', 'The planner runs queries and indexes are running faster');
SELECT to_tsvector('english', 'The planner runs queries and indexes are running faster') AS tsv;
SELECT to_tsquery('english', 'running & index') AS q;
SELECT id, title FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index & run');
```

```text
                         tsv
------------------------------------------------------
 'faster':9 'index':6 'planner':2 'queri':4 'run':3,8
(1 row)

        q
-----------------
 'run' & 'index'
(1 row)

 id |      title
----+-----------------
  4 | Running queries
(1 row)
```

Запрос `index & run` нашёл «Running queries»: слова `indexes` и `running` приведены к основам `index` и `run`. Индекс GIN по выражению `to_tsvector(...)` ускоряет такой поиск:

```sql
CREATE INDEX articles_fts ON articles USING gin (to_tsvector('english', body));
SET enable_seqscan = off;
EXPLAIN (COSTS OFF) SELECT id FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index & run');
RESET enable_seqscan;
```

```text
                                           QUERY PLAN
-------------------------------------------------------------------------------------------------
 Bitmap Heap Scan on articles
   Recheck Cond: (to_tsvector('english'::regconfig, body) @@ '''index'' & ''run'''::tsquery)
   ->  Bitmap Index Scan on articles_fts
         Index Cond: (to_tsvector('english'::regconfig, body) @@ '''index'' & ''run'''::tsquery)
(4 rows)
```

Результаты можно ранжировать:

```sql
SELECT id, title, ts_rank(to_tsvector('english', body), to_tsquery('english', 'index | search')) AS rank
FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index | search') ORDER BY rank DESC, id;
```

```text
 id |      title       |    rank
----+------------------+-------------
  3 | Full-text search |  0.06079271
  2 | Hash indexes     | 0.030396355
  4 | Running queries  | 0.030396355
(3 rows)
```

## Что запомнить

- Хеш-индекс — только равенство; B-дерево — равенство и диапазоны.
- Bitmap: маска на значение, условия — побитовые операции; хорошо при малом числе значений.
- GIN — инвертированный индекс: массивы, `jsonb`, полнотекстовый поиск.
- `tsvector` хранит лексемы, а не слова; запрос и документ нормализуются одинаково.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL 17: GIN Indexes](https://www.postgresql.org/docs/17/gin.html)
- [PostgreSQL 17: GiST Indexes](https://www.postgresql.org/docs/17/gist.html)
- [PostgreSQL 17: BRIN Indexes](https://www.postgresql.org/docs/17/brin.html)
- [PostgreSQL 17: Hash Indexes](https://www.postgresql.org/docs/17/hash-index.html)
- [PostgreSQL 17: Full Text Search](https://www.postgresql.org/docs/17/textsearch.html)
- [PostgreSQL 17: pg_trgm](https://www.postgresql.org/docs/17/pgtrgm.html)
- [PostgreSQL 17: bloom](https://www.postgresql.org/docs/17/bloom.html)
- Guttman. R-Trees: A Dynamic Index Structure for Spatial Searching, SIGMOD 1984
- Petrov. Database Internals, part I
