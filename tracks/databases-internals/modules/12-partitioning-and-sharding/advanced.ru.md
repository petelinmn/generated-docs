---
title: "Партиционирование и шардирование: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Партиционирование и шардирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Стратегии шардирования

Шард выбирается по **ключу шардирования** (shard key). Основные способы:

- **По диапазону**: шарду достаётся интервал значений. Диапазонные запросы быстры (читается один шард), но возможны **горячие точки**.
- **По хешу**: шард = `hash(ключ) mod N`. Нагрузка ровная, но порядок потерян.
- **Каталог** (directory): отдельная таблица «ключ → шард»; гибко, но каталог становится узким местом.

Сравним диапазонный и хеш-способы на 10 000 самых новых строк при монотонно растущих ключах и на диапазонном запросе:

```python
import hashlib, bisect

def h(key):
    """A stable 64-bit hash (Python's built-in hash() is randomized per process)."""
    return int.from_bytes(hashlib.sha256(str(key).encode()).digest()[:8], "big")

def mod_shard(key, n):
    return h(key) % n

class Ring:
    """Consistent hashing: nodes (with virtual nodes) are points on a ring; a key goes to the next point clockwise."""
    def __init__(self, nodes, vnodes=100):
        self.points = sorted((h(f"{node}#{v}"), node) for node in nodes for v in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def shard(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)
        return self.points[i][1]
```

```python
# (h, mod_shard from above)
from collections import Counter
N = 4
bounds = [25_000, 50_000, 75_000]                       # range sharding of ids 0..99_999 into 4 ranges
def range_shard(k): return bisect.bisect(bounds, k)
recent = range(90_000, 100_000)                         # the newest 10 000 rows: monotonically growing keys
print("range sharding, newest keys :", dict(sorted(Counter(range_shard(k) for k in recent).items())))
print("hash  sharding, newest keys :", dict(sorted(Counter(mod_shard(k, N) for k in recent).items())))
print("range scan of ids 40000..40099 touches shards:", sorted({range_shard(k) for k in range(40_000, 40_100)}))
print("hash  scan of ids 40000..40099 touches shards:", sorted({mod_shard(k, N) for k in range(40_000, 40_100)}))
```

```text
range sharding, newest keys : {3: 10000}
hash  sharding, newest keys : {0: 2440, 1: 2544, 2: 2549, 3: 2467}
range scan of ids 40000..40099 touches shards: [1]
hash  scan of ids 40000..40099 touches shards: [0, 1, 2, 3]
```

Диапазонное шардирование отправило все новые записи в **один** шард (шард 3 получил все 10 000): это горячая точка, остальные простаивают. Хеш разложил записи почти поровну. Зато диапазонный запрос `40000..40099` у диапазонного шардирования ушёл к одному шарду, а у хеш-шардирования — ко всем четырём. Выбор зависит от нагрузки: если много диапазонных запросов — диапазон (с мерами против горячих точек, например приставкой-«солью»), если точечных чтений и записей — хеш.

## Добавление узла: `mod N` против кольца

Схема `hash(key) mod N` ломается при изменении `N`: почти все ключи меняют шард.

```python
# (h, mod_shard, Ring from above)
keys = list(range(100_000))
before = {k: mod_shard(k, 4) for k in keys}
after = {k: mod_shard(k, 5) for k in keys}
print("mod N: keys that change shard when 4 -> 5 nodes:", sum(before[k] != after[k] for k in keys) / len(keys))
r4, r5 = Ring(["n0", "n1", "n2", "n3"]), Ring(["n0", "n1", "n2", "n3", "n4"])
moved = sum(r4.shard(k) != r5.shard(k) for k in keys) / len(keys)
print("ring  : keys that change shard when 4 -> 5 nodes:", round(moved, 3), "(ideal 1/5 = 0.2)")
only_new = all(r5.shard(k) == "n4" for k in keys if r4.shard(k) != r5.shard(k))
print("every moved key went to the new node:", only_new)
```

```text
mod N: keys that change shard when 4 -> 5 nodes: 0.7965
ring  : keys that change shard when 4 -> 5 nodes: 0.194 (ideal 1/5 = 0.2)
every moved key went to the new node: True
```

При переходе с 4 узлов на 5 по `mod N` **79,7%** ключей переезжают — почти все данные пришлось бы перетасовать. **Согласованное хеширование** (consistent hashing) размещает узлы и ключи на кольце хеш-значений: ключ принадлежит следующему узлу по часовой стрелке. Добавленный узел забирает только соседние участки: переехало **19,4%** (идеал — 1/5 = 20%), причём все ключи ушли на новый узел. Остальные узлы данных друг другу не отдают.

Простое кольцо неравномерно: один узел может получить большую долю. Решение — **виртуальные узлы** (virtual nodes): каждый физический узел занимает на кольце много точек:

```python
# (h, Ring from above)
from collections import Counter
keys = range(100_000)
for vn in (1, 10, 100, 1000):
    ring = Ring([f"n{i}" for i in range(5)], vnodes=vn)
    load = Counter(ring.shard(k) for k in keys)
    print(f"virtual nodes per node: {vn:>4}   max/min load: {max(load.values()) / min(load.values()):.2f}")
```

```text
virtual nodes per node:    1   max/min load: 4.40
virtual nodes per node:   10   max/min load: 1.79
virtual nodes per node:  100   max/min load: 1.36
virtual nodes per node: 1000   max/min load: 1.05
```

Отношение самой и наименее загруженного узла падает с 4,40 при одной точке на узел до 1,05 при тысяче. Расплата — больше метаданных кольца. Подход использует Dynamo и основанные на нём системы.

## Шардирование через `postgres_fdw`

PostgreSQL умеет собрать партиционированную таблицу, **партиции которой лежат на других серверах** (внешние таблицы, `postgres_fdw`). Это простая модель шардирования: координатор знает схему, шарды хранят данные. Эксперимент: две базы `shard0` и `shard1` и координатор с хеш-партициями:

```sql
CREATE EXTENSION IF NOT EXISTS postgres_fdw SCHEMA public;
CREATE SERVER shard0 FOREIGN DATA WRAPPER postgres_fdw OPTIONS (host '127.0.0.1', port '55432', dbname 'shard0');
CREATE SERVER shard1 FOREIGN DATA WRAPPER postgres_fdw OPTIONS (host '127.0.0.1', port '55432', dbname 'shard1');
CREATE USER MAPPING FOR postgres SERVER shard0 OPTIONS (user 'postgres');
CREATE USER MAPPING FOR postgres SERVER shard1 OPTIONS (user 'postgres');
CREATE TABLE users (id int, name text) PARTITION BY HASH (id);
CREATE FOREIGN TABLE users_s0 PARTITION OF users FOR VALUES WITH (MODULUS 2, REMAINDER 0) SERVER shard0 OPTIONS (schema_name 'public', table_name 'users_local');
CREATE FOREIGN TABLE users_s1 PARTITION OF users FOR VALUES WITH (MODULUS 2, REMAINDER 1) SERVER shard1 OPTIONS (schema_name 'public', table_name 'users_local');
```

Вставим 1000 строк через координатор и посмотрим, как они разошлись:

```sql
SELECT tableoid::regclass AS shard_table, count(*) FROM users GROUP BY 1 ORDER BY 1;
```

```text
 shard_table | count
-------------+-------
 users_s0    |   535
 users_s1    |   465
(2 rows)
```

Каждая строка попала в «свою» партицию. Подтвердим физически, что данные лежат в разных базах:

```text
shard0> SELECT count(*) FROM users_local;
 count
-------
   535
(1 row)
shard1> SELECT count(*) FROM users_local;
 count
-------
   465
(1 row)
```

535 + 465 = 1000. Теперь планы запросов. Запрос по ключу шардирования:

```sql
EXPLAIN (COSTS OFF, VERBOSE) SELECT name FROM users WHERE id = 42;
```

```text
                             QUERY PLAN
---------------------------------------------------------------------
 Foreign Scan on di12.users_s0 users
   Output: users.name
   Remote SQL: SELECT name FROM public.users_local WHERE ((id = 42))
(3 rows)
```

Планировщик отсёк лишний шард: остался один `Foreign Scan`, на шард уходит запрос `... WHERE id = 42`. Запрос не по ключу:

```sql
EXPLAIN (COSTS OFF) SELECT name FROM users WHERE name = 'user42';
```

```text
               QUERY PLAN
----------------------------------------
 Append
   ->  Foreign Scan on users_s0 users_1
   ->  Foreign Scan on users_s1 users_2
(3 rows)
```

`Append` по обоим шардам: запрос ушёл ко всем. Результат одинаков (строка `user42` найдена), но стоимость разная: первый запрос обращается к одному серверу, второй — ко всем.

## Разослать и собрать

Запрос без ключа шардирования выполняется по схеме **«разослать–собрать»** (scatter–gather): координатор отправляет его на все шарды и объединяет ответы. Для `ORDER BY ... LIMIT n` каждый шард возвращает только свои `n` лучших строк, а координатор выбирает из них итоговые `n`:

```python
import heapq, random
random.seed(3)
N_SHARDS = 4
shards = [[] for _ in range(N_SHARDS)]
for uid in range(10_000):
    shards[h(uid) % N_SHARDS].append({"id": uid, "score": random.randint(0, 1_000_000)})

def get_by_id(uid):
    """The shard key is known: one shard is asked."""
    s = h(uid) % N_SHARDS
    return next(r for r in shards[s] if r["id"] == uid), 1

def top_n(n):
    """ORDER BY score DESC LIMIT n has no shard key: scatter to every shard, gather and merge."""
    partial = [heapq.nlargest(n, rows, key=lambda r: r["score"]) for rows in shards]      # each shard returns only n rows
    return heapq.nlargest(n, [r for part in partial for r in part], key=lambda r: r["score"]), N_SHARDS, sum(len(p) for p in partial)
```

```python
# (h, shards, get_by_id, top_n from above)
row, touched = get_by_id(4242)
print("lookup by id: shards asked =", touched)
best, touched, rows_moved = top_n(5)
print("top 5 by score: shards asked =", touched, " rows sent to the coordinator =", rows_moved, "of", sum(len(s) for s in shards))
everything = sorted((r for s in shards for r in s), key=lambda r: -r["score"])[:5]
print("matches the answer of a single database:", best == everything)
```

```text
lookup by id: shards asked = 1
top 5 by score: shards asked = 4  rows sent to the coordinator = 20 of 10000
matches the answer of a single database: True
```

Поиск по `id` обратился к одному шарду. Топ‑5 обратился ко всем четырём, но координатору пришло только 20 строк из 10 000, а результат совпал с ответом единой базы. Чем меньше данных шарды возвращают, тем дешевле сбор: поэтому агрегаты и `LIMIT` стараются выполнять на шардах.

## Что сложнее на нескольких серверах

- **Соединения** между таблицами с разными ключами требуют пересылки данных между шардами; удачный выбор ключа держит связанные строки вместе (например, заказы клиента на том же шарде, что и клиент).
- **Транзакции** между шардами требуют согласования ([модуль 13](../13-distributed-transactions/basics.ru.md)).
- **Вторичные индексы**: локальные (на каждом шарде, поиск по ним — по всем шардам) или глобальные (разделённые по значению индекса; обновляются дороже).
- **Перебалансировка** (resharding): перенос данных при добавлении шардов — кольцо с виртуальными узлами переносит минимум.

## Чек-лист эксплуатации

- Ключ шардирования выбран по самым частым запросам и равномерному распределению; монотонные ключи (время, автоинкремент) не используются как единственный ключ диапазона.
- Связанные таблицы шардируются по одному ключу.
- Запросы без ключа шардирования известны, их число и стоимость оценены.
- Перебалансировка продумана до того, как данных стало много.
- Для партиционирования внутри одной базы заранее заведён процесс создания и удаления партиций.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [PostgreSQL 17: postgres_fdw](https://www.postgresql.org/docs/17/postgres-fdw.html)
- [PostgreSQL 17: CREATE TABLE (PARTITION BY, PARTITION OF)](https://www.postgresql.org/docs/17/sql-createtable.html)
- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 6 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
