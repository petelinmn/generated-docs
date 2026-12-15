---
title: "B-деревья: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# B-деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хранение и страницы](../01-storage-and-pages/basics.ru.md), [SQL: индексы](../../../sql/modules/10-indexes/basics.ru.md) · **Время:** ~2 ч

B-дерево — структура данных, на которой построены почти все индексы реляционных баз. Модуль объясняет, почему дерево широкое и невысокое, как работают поиск, обход диапазона и вставка с разделением страниц. Структура реализована на Python 3.14, а реальные страницы индекса показаны на PostgreSQL 17.5 (`pageinspect`, `pgstattuple`, `amcheck`). Вывод скопирован из запуска.

## Зачем нужно дерево

Отсортированный массив ищет за O(log n), но вставка в середину сдвигает все данные. Бинарное дерево вставляет быстро, но для миллиона ключей оно имеет около 20 уровней, а каждый уровень — отдельное чтение с диска. Диск читает страницами ([модуль 01](../01-storage-and-pages/basics.ru.md)), поэтому в одну страницу нужно уложить как можно больше ключей.

**B-дерево** делает узел равным странице: в нём сотни ключей и сотни ссылок на дочерние узлы. Дерево получается широким и низким: миллиард ключей лежит в 4–5 уровнях.

```python
import math
# height of a B-tree with a given fan-out: levels = ceil(log_fanout(rows))
for rows in (1_000, 1_000_000, 1_000_000_000):
    for fan in (100, 400):
        print(f"rows={rows:>13,}  fan-out={fan:>3}  levels={math.ceil(math.log(rows, fan))}")
```

```text
rows=        1,000  fan-out=100  levels=2
rows=        1,000  fan-out=400  levels=2
rows=    1,000,000  fan-out=100  levels=3
rows=    1,000,000  fan-out=400  levels=3
rows=1,000,000,000  fan-out=100  levels=5
rows=1,000,000,000  fan-out=400  levels=4
```

Высота — это `ceil(log_fanout(rows))`, где fan-out — число детей узла. Рост данных в 1000 раз добавляет один-два уровня.

## B+-дерево

В базах данных используется вариант — **B+-дерево**:

- **внутренние узлы** хранят только ключи-разделители и ссылки на детей: по ним выбирается направление поиска;
- **листья** хранят ключи и значения (в индексе — адреса строк таблицы);
- листья **связаны в список** (`next`): диапазон читается движением вдоль листьев, без подъёма к корню.

Реализация на Python (порядок `order` — максимальное число ключей в узле):

```python
class Node:
    def __init__(self, leaf):
        self.leaf = leaf
        self.keys = []          # separator keys (inner) or real keys (leaf)
        self.kids = []          # children (inner) or values (leaf)
        self.next = None        # right sibling of a leaf: range scans follow it

class BPlusTree:
    def __init__(self, order=4):
        self.order = order      # max keys per node
        self.root = Node(leaf=True)
        self.splits = 0

    def _find_leaf(self, key):
        node, path = self.root, []
        while not node.leaf:
            i = sum(1 for k in node.keys if key >= k)   # child to descend into
            path.append((node, i))
            node = node.kids[i]
        return node, path

    def search(self, key):
        leaf, _ = self._find_leaf(key)
        return leaf.kids[leaf.keys.index(key)] if key in leaf.keys else None

    def range(self, lo, hi):
        leaf, _ = self._find_leaf(lo)
        while leaf:
            for k, v in zip(leaf.keys, leaf.kids):
                if k > hi:
                    return
                if k >= lo:
                    yield k, v
            leaf = leaf.next                            # walk along the leaf level

    def insert(self, key, value):
        leaf, path = self._find_leaf(key)
        i = sum(1 for k in leaf.keys if k < key)
        leaf.keys.insert(i, key)
        leaf.kids.insert(i, value)
        node = leaf
        while len(node.keys) > self.order:              # overflow: split in half
            self.splits += 1
            mid = len(node.keys) // 2
            right = Node(node.leaf)
            if node.leaf:
                right.keys, right.kids = node.keys[mid:], node.kids[mid:]
                node.keys, node.kids = node.keys[:mid], node.kids[:mid]
                right.next, node.next = node.next, right
                sep = right.keys[0]                     # copied up: the key stays in the leaf
            else:
                sep = node.keys[mid]                    # moved up
                right.keys, right.kids = node.keys[mid + 1:], node.kids[mid + 1:]
                node.keys, node.kids = node.keys[:mid], node.kids[:mid + 1]
            if not path:                                # the root split: the tree grows by one level
                root = Node(leaf=False)
                root.keys, root.kids = [sep], [node, right]
                self.root = root
                return
            parent, pos = path.pop()
            parent.keys.insert(pos, sep)
            parent.kids.insert(pos + 1, right)
            node = parent

    def height(self):
        h, node = 1, self.root
        while not node.leaf:
            node, h = node.kids[0], h + 1
        return h

    def leaves(self):
        node = self.root
        while not node.leaf:
            node = node.kids[0]
        while node:
            yield node
            node = node.next

    def dump(self):
        level = [self.root]
        while level:
            print("  ".join("[" + " ".join(map(str, n.keys)) + "]" for n in level))
            level = [c for n in level if not n.leaf for c in n.kids]
```

## Поиск и диапазон

Поиск спускается от корня к листу, выбирая ребёнка по разделителям: в каждом узле нужно сравнить ключ с одним узлом, а не со всем набором данных. Диапазон находит первый лист и идёт по цепочке `next`:

```python
# (class BPlusTree from above)
t = BPlusTree(order=4)
for k in range(1, 41):
    t.insert(k, k * 10)
print("search 17:", t.search(17), " search 99:", t.search(99))
print("range 14..22:", [k for k, _ in t.range(14, 22)])
```

```text
search 17: 170  search 99: None
range 14..22: [14, 15, 16, 17, 18, 19, 20, 21, 22]
```

## Вставка и разделение

Новый ключ вставляется в нужный лист. Если лист переполнился, он **делится пополам**, а средний ключ поднимается в родителя. Если переполнился и родитель, деление идёт вверх; когда делится корень, дерево **вырастает на один уровень**. Дерево всегда растёт от корня, поэтому все листья остаются на одной глубине.

Вставим двенадцать ключей в дерево с `order = 4`:

```python
# (class BPlusTree from above)
t = BPlusTree(order=4)
for k in [10, 20, 5, 6, 12, 30, 7, 17, 3, 25, 40, 1]:
    t.insert(k, f"row{k}")
t.dump()
print("height:", t.height(), "splits:", t.splits)
```

```text
[5 10 17 25]
[1 3]  [5 6 7]  [10 12]  [17 20]  [25 30 40]
height: 2 splits: 4
```

Первая строка — корень с разделителями `5 10 17 25`, вторая — листья. Четыре деления превратили один лист в пять листьев, а корень стал внутренним узлом. Слева направо ключи по-прежнему отсортированы, поэтому обход листьев даёт отсортированный результат.

## Индекс в PostgreSQL

PostgreSQL использует вариант B+-дерева ([Lehman–Yao](https://www.postgresql.org/docs/17/btree-implementation.html)). Создадим индекс на миллионе целых и посмотрим метаданные:

```sql
CREATE TABLE seq_t (id int, v text);
INSERT INTO seq_t SELECT g, 'x' FROM generate_series(1, 1000000) g;
CREATE INDEX seq_idx ON seq_t (id);
ANALYZE seq_t;
SELECT level, root, fastroot FROM bt_metap('seq_idx');
SELECT pg_size_pretty(pg_relation_size('seq_idx')) AS index_size, pg_relation_size('seq_idx') / 8192 AS pages;
```

```text
 level | root | fastroot
-------+------+----------
     2 |  290 |      290
(1 row)

 index_size | pages
------------+-------
 21 MB      |  2745
(1 row)
```

`level = 2` — корень на втором уровне: три уровня, корневая страница 290. Индекс занимает 2745 страниц, около 21 МБ при 1 000 000 ключей. Корень:

```sql
SELECT blkno, type, live_items, dead_items, avg_item_size, free_size FROM bt_page_stats('seq_idx', (SELECT root FROM bt_metap('seq_idx')));
SELECT itemoffset, ctid, itemlen, data FROM bt_page_items('seq_idx', (SELECT root FROM bt_metap('seq_idx'))) LIMIT 5;
```

```text
 blkno | type | live_items | dead_items | avg_item_size | free_size
-------+------+------------+------------+---------------+-----------
   290 | r    |         10 |          0 |            15 |      7956
(1 row)

 itemoffset |   ctid   | itemlen |          data
------------+----------+---------+-------------------------
          1 | (3,0)    |       8 |
          2 | (289,1)  |      16 | 09 96 01 00 00 00 00 00
          3 | (575,1)  |      16 | 11 2c 03 00 00 00 00 00
          4 | (860,1)  |      16 | 19 c2 04 00 00 00 00 00
          5 | (1145,1) |      16 | 21 58 06 00 00 00 00 00
(5 rows)
```

В корне десять элементов. Для внутренних элементов в `ctid` записан номер дочерней страницы (первая часть), а в `data` — минимальный ключ этого поддерева (`09 96 01 00` — 0x00019609 = 103 945 в little-endian). Первый элемент не хранит ключ: он означает «всё меньше второго».

Сколько страниц каждого типа и насколько они заполнены:

```sql
SELECT type, count(*) AS pages, round(avg(live_items)) AS avg_items, round(avg(100.0 * (8192 - free_size) / 8192)) AS avg_full_pct
FROM generate_series(1, (pg_relation_size('seq_idx') / 8192 - 1)::int) AS blk, LATERAL bt_page_stats('seq_idx', blk) GROUP BY type ORDER BY type;
```

```text
 type | pages | avg_items | avg_full_pct
------+-------+-----------+--------------
 i    |    10 |       274 |           67
 l    |  2733 |       367 |           90
 r    |     1 |        10 |            3
(3 rows)
```

Страницы бывают `r` (корень), `i` (внутренняя) и `l` (лист). Листья заполнены на 90%: по 367 элементов на странице, 2733 листа из 2745 страниц. Внутренних страниц всего десять, а листьев 2733: fan-out получается около 270–370 (в среднем 274 элемента на внутренней странице и 367 в листе).

Поиск одного значения читает по одной странице на уровень плюс страницу таблицы:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS)
SELECT * FROM seq_t WHERE id = 424242;
```

```text
                        QUERY PLAN
-----------------------------------------------------------
 Index Scan using seq_idx on seq_t (actual rows=1 loops=1)
   Index Cond: (id = 424242)
   Buffers: shared read=4
 Planning:
   Buffers: shared hit=65 read=3 dirtied=1
(5 rows)
```

Индекс прочитал три страницы (корень, внутренняя, лист), а кучу — одну: всего четыре, и это не зависит от того, нужен ключ 424 242 или 1. Для диапазона достаточно найти первый лист и идти вправо:

```sql
VACUUM seq_t;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS)
SELECT id FROM seq_t WHERE id BETWEEN 1000 AND 1999;
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Only Scan using seq_idx on seq_t (actual rows=1000 loops=1)
   Index Cond: ((id >= 1000) AND (id <= 1999))
   Heap Fetches: 0
   Buffers: shared hit=3 read=4
 Planning:
   Buffers: shared hit=49 read=2
(6 rows)
```

Тысяча ключей прочитана по листьям, а в таблицу идти не пришлось (`Heap Fetches: 0`, потому что `VACUUM` отметил страницы как «все строки видимы»).

## Что запомнить

- Узел B-дерева равен странице: сотни ключей, высота 3–4 даже для миллиардов строк.
- Поиск стоит по одной странице на уровень, диапазон — это обход связанных листьев.
- Вставка делит переполненный лист пополам и при необходимости растёт вверх: дерево сбалансировано всегда.
- В B+-дереве внутренние узлы направляют поиск, значения лежат только в листьях.
- Размер индекса — это в основном листья: 90% заполнения у последовательных ключей.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: B-Tree Indexes](https://www.postgresql.org/docs/17/btree.html)
- [PostgreSQL 17: B-Tree Implementation](https://www.postgresql.org/docs/17/btree-implementation.html)
- [PostgreSQL 17: pageinspect (B-tree functions)](https://www.postgresql.org/docs/17/pageinspect.html#PAGEINSPECT-B-TREE-FUNCS)
- [PostgreSQL 17: amcheck](https://www.postgresql.org/docs/17/amcheck.html)
- [PostgreSQL 17: pgstattuple (pgstatindex)](https://www.postgresql.org/docs/17/pgstattuple.html)
- Lehman, Yao. Efficient Locking for Concurrent Operations on B-Trees (1981)
- Alex Petrov. Database Internals, chapters 2–4 (O'Reilly)
