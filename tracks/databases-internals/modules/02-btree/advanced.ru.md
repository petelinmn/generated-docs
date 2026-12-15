---
title: "B-деревья: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# B-деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок вставки определяет заполнение

Деление пополам даёт разное заполнение листьев в зависимости от порядка ключей. Сравним на модели: 50 000 ключей с `order = 100`, сначала по возрастанию, потом в случайном порядке:

```python
# (class BPlusTree from above)
import random
def fill(keys, order=100):
    t = BPlusTree(order)
    for k in keys:
        t.insert(k, None)
    leaves = list(t.leaves())
    used = sum(len(n.keys) for n in leaves) / (len(leaves) * order)
    return t, len(leaves), used

n = 50_000
t1, l1, u1 = fill(range(n))
keys = list(range(n)); random.seed(7); random.shuffle(keys)
t2, l2, u2 = fill(keys)
print(f"sequential inserts: {l1} leaves, {u1:.0%} full, height {t1.height()}")
print(f"random inserts:     {l2} leaves, {u2:.0%} full, height {t2.height()}")
```

```text
sequential inserts: 999 leaves, 50% full, height 3
random inserts:     704 leaves, 71% full, height 3
```

При возрастающих ключах каждый новый ключ попадает в самый правый лист, и после деления левая половина остаётся полупустой навсегда: заполнение 50%. При случайных ключах листья заполняются неравномерно, в среднем около 71% (теория даёт ln 2 ≈ 69%). Возрастающий ключ получается вдвое «дороже» по размеру, если делить строго пополам.

PostgreSQL знает об этом: при вставке в **самый правый лист** он делит неравномерно и оставляет левую страницу заполненной по `fillfactor` (для индексов по умолчанию 90). Индексы с последовательным ключом и со случайным ключом, созданные **до** вставки данных:

```sql
CREATE TABLE ins_seq (id int PRIMARY KEY);
INSERT INTO ins_seq SELECT g FROM generate_series(1, 1000000) g;
CREATE TABLE ins_rnd (id int PRIMARY KEY);
INSERT INTO ins_rnd SELECT g FROM generate_series(1, 1000000) g ORDER BY random();
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size, pg_relation_size(oid) / 8192 AS pages FROM pg_class WHERE relname IN ('ins_seq_pkey', 'ins_rnd_pkey') ORDER BY relname;
```

```text
   relname    | size  | pages
--------------+-------+-------
 ins_rnd_pkey | 29 MB |  3714
 ins_seq_pkey | 21 MB |  2745
(2 rows)
```

Теперь заполнение листьев:

```sql
SELECT 'ins_seq_pkey' AS idx, round(avg_leaf_density::numeric, 1) AS leaf_density, leaf_fragmentation FROM pgstatindex('ins_seq_pkey')
UNION ALL SELECT 'ins_rnd_pkey', round(avg_leaf_density::numeric, 1), leaf_fragmentation FROM pgstatindex('ins_rnd_pkey');
```

```text
     idx      | leaf_density | leaf_fragmentation
--------------+--------------+--------------------
 ins_seq_pkey |         90.1 |                  0
 ins_rnd_pkey |         66.6 |              49.77
(2 rows)
```

Последовательный ключ — 90% заполнения и нулевая фрагментация, случайный — 66,6% и фрагментация около 50%: страницы идут не по порядку в файле, поэтому диапазонное чтение превращается в случайное. Индекс по случайным ключам получился на 40% больше (29 МБ против 21 МБ).

> Индекс, построенный командой `CREATE INDEX` по готовой таблице, строится сортировкой и заполнен на 90% независимо от порядка ключей. Разница появляется, когда индекс растёт вставками.

## UUID против последовательного ключа

Случайный UUID v4 — самый частый источник «случайной» вставки в B-дерево. 300 000 строк с `uuid` и с `bigint IDENTITY`:

```sql
CREATE TABLE uu (id uuid DEFAULT gen_random_uuid(), n int);
INSERT INTO uu (n) SELECT g FROM generate_series(1, 300000) g;
CREATE INDEX uu_idx ON uu (id);
CREATE TABLE bb (id bigint GENERATED ALWAYS AS IDENTITY, n int);
INSERT INTO bb (n) SELECT g FROM generate_series(1, 300000) g;
CREATE INDEX bb_idx ON bb (id);
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('uu_idx', 'bb_idx') ORDER BY relname;
```

```text
 relname |  size
---------+---------
 bb_idx  | 6600 kB
 uu_idx  | 9264 kB
(2 rows)
```

Индекс по `uuid` на 40% больше (16 байт против 8 на ключ, а листья заполнены хуже из-за случайных вставок), а вставки в него попадают в произвольные страницы, поэтому нужно держать в памяти всё дерево, а не только правый край. Для первичного ключа часто выбирают монотонные идентификаторы (bigint, UUID v7).

## Дубликаты: дедупликация

Если ключ повторяется много раз, хранить каждую копию расточительно. С PostgreSQL 13 листья индекса **дедуплицируют** одинаковые ключи: один ключ и список адресов строк (posting list). 200 000 строк с 100 различными значениями:

```sql
CREATE TABLE dup_t (k int);
INSERT INTO dup_t SELECT g % 100 FROM generate_series(1, 200000) g;
CREATE INDEX dup_idx ON dup_t (k);
CREATE INDEX dup_nodedup ON dup_t (k) WITH (deduplicate_items = off);
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('dup_idx', 'dup_nodedup') ORDER BY relname;
```

```text
   relname   |  size
-------------+---------
 dup_idx     | 1440 kB
 dup_nodedup | 4416 kB
(2 rows)
```

Дедуплицированный индекс втрое меньше. Внутри листа видно, как выглядит такой элемент:

```sql
SELECT itemoffset, ctid, itemlen, nulls, vars, left(data, 11) AS data, htid, left(tids::text, 40) AS tids FROM bt_page_items('dup_idx', 1) LIMIT 3;
```

```text
 itemoffset |   ctid    | itemlen | nulls | vars |    data     |   htid    |                   tids
------------+-----------+---------+-------+------+-------------+-----------+------------------------------------------
          1 | (16,4097) |      24 | f     | f    | 00 00 00 00 | (525,150) |
          2 | (16,8324) |     808 | f     | f    | 00 00 00 00 | (0,100)   | {"(0,100)","(0,200)","(1,74)","(1,174)",
          3 | (16,8324) |     808 | f     | f    | 00 00 00 00 | (58,192)  | {"(58,192)","(59,66)","(59,166)","(60,40
(3 rows)
```

Второй элемент — один ключ `0` и список `tids` из многих адресов: `itemlen = 808` байт вместо сотен отдельных элементов. Для уникальных ключей дедупликация ничего не даёт: проверяется на лету, и работа не тратится впустую.

## Только индекс: Index Only Scan

Если все нужные столбцы лежат в листе индекса, строку в таблице читать не надо. Но PostgreSQL должен проверить видимость строки, поэтому для этого нужна **карта видимости** (visibility map), которую заполняет `VACUUM`. В примере выше `Heap Fetches: 0` как раз показывает это. Подробно — в модуле про [MVCC](../07-mvcc/advanced.ru.md).

## Проверка целостности: amcheck

Расширение `amcheck` проверяет инварианты дерева: порядок ключей на странице и между страницами, связи между уровнями.

```sql
SELECT bt_index_check('seq_idx');
SELECT bt_index_parent_check('seq_idx', true);
```

```text
 bt_index_check
----------------

(1 row)

 bt_index_parent_check
-----------------------

(1 row)
```

Функция возвращает пустое значение, если проблем нет; при повреждении выдаётся ошибка. `bt_index_check` берёт мягкую блокировку и не мешает работе, `bt_index_parent_check` проверяет глубже и блокирует запись.

## Ограничение на размер ключа

Ключ B-дерева должен быть небольшим, чтобы в странице помещалось несколько элементов. В PostgreSQL максимум — около трети страницы:

```sql
CREATE TABLE big_key (s text);
CREATE INDEX big_key_idx ON big_key (s);
INSERT INTO big_key SELECT string_agg(md5(random()::text || n), '') FROM generate_series(1, 150) n;
```

```text
ERROR:  index row size 4816 exceeds btree version 4 maximum 2704 for index "big_key_idx"
DETAIL:  Index row references tuple (0,1) in relation "big_key".
HINT:  Values larger than 1/3 of a buffer page cannot be indexed.
Consider a function index of an MD5 hash of the value, or use full text indexing.
```

Случайная строка в 4816 байт не вошла в индекс (максимум 2704 байта). Но ключ, который хорошо сжимается, проходит, потому что индексируется сжатое значение:

```sql
INSERT INTO big_key SELECT repeat('a', 100000);
SELECT length(s) FROM big_key;
```

```text
 length
--------
 100000
(1 row)
```

Для длинных значений используют хеш (`md5(...)`), префикс или полнотекстовый поиск.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: B-Tree Indexes](https://www.postgresql.org/docs/17/btree.html)
- [PostgreSQL 17: B-Tree Implementation](https://www.postgresql.org/docs/17/btree-implementation.html)
- [PostgreSQL 17: pageinspect (B-tree functions)](https://www.postgresql.org/docs/17/pageinspect.html#PAGEINSPECT-B-TREE-FUNCS)
- [PostgreSQL 17: amcheck](https://www.postgresql.org/docs/17/amcheck.html)
- [PostgreSQL 17: pgstattuple (pgstatindex)](https://www.postgresql.org/docs/17/pgstattuple.html)
- Lehman, Yao. Efficient Locking for Concurrent Operations on B-Trees (1981)
- Alex Petrov. Database Internals, chapters 2–4 (O'Reilly)
