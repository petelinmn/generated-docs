---
title: "MVCC: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Цена версий: мёртвые кортежи

Старые версии, которые никто больше не увидит, называются **мёртвыми** (dead tuples). Они занимают место, пока их не уберёт `VACUUM`. В модели:

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 0); db.commit(t0)
old = db.begin()                          # a long-running reader
for i in range(1, 6):
    t = db.begin(); db.write(t, "x", i); db.commit(t)
print("versions:", len(db.versions["x"]), " removed by vacuum with the old reader open:", db.vacuum())
print("old reader still reads:", db.read(old, "x"))
db.commit(old)
print("removed after the reader finished:", db.vacuum(), " versions left:", len(db.versions["x"]))
```

```text
versions: 6  removed by vacuum with the old reader open: 0
old reader still reads: 0
removed after the reader finished: 5  versions left: 1
```

Пока жив старый читатель, `vacuum` не удалил ни одной из шести версий: читатель ещё может их увидеть. Когда он завершился, остались пять лишних версий, и они удалены. В PostgreSQL то же самое с реальной таблицей в 20 000 строк (расширение `pgstattuple` считает мёртвые кортежи):

```sql
CREATE TABLE bl (id int PRIMARY KEY, pad text);
INSERT INTO bl SELECT g, repeat('x', 100) FROM generate_series(1, 20000) g;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
UPDATE bl SET pad = repeat('y', 100);
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
```

```text
  size   | dead
---------+------
 2760 kB |    0
(1 row)

  size   | dead
---------+-------
 5520 kB | 20000
(1 row)
```

Одно обновление всех строк удвоило размер таблицы (2760 → 5520 кБ): появились 20 000 мёртвых версий. Теперь `VACUUM`, повторное обновление и `VACUUM FULL`:

```sql
VACUUM bl;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
UPDATE bl SET pad = repeat('w', 100);
SELECT pg_size_pretty(pg_relation_size('bl')) AS size_after_reuse, (pgstattuple('bl')).dead_tuple_count AS dead;
VACUUM FULL bl;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size_after_full, (pgstattuple('bl')).dead_tuple_count AS dead;
```

```text
  size   | dead
---------+------
 5520 kB |    0
(1 row)

 size_after_reuse | dead
------------------+-------
 5520 kB          | 20000
(1 row)

 size_after_full | dead
-----------------+------
 2760 kB         |    0
(1 row)
```

- **`VACUUM`** убирает мёртвые версии (`dead` стало 0), но **не возвращает место ОС**: размер остался 5520 кБ. Освободившееся место переиспользуется.
- Повторное обновление поместилось в то же место: размер не вырос, снова 20 000 мёртвых версий.
- **`VACUUM FULL`** переписывает таблицу и возвращает место (2760 кБ), но берёт эксклюзивную блокировку на время работы.

Таблица без регулярной очистки разрастается: это называют **раздуванием** (bloat). Обычно очистку выполняет **autovacuum** — фоновый процесс, который запускается по числу изменённых строк.

## Долгая транзакция мешает очистке

Версию нельзя удалить, пока её может увидеть хотя бы один снимок. Открытая транзакция `REPEATABLE READ` держит «горизонт» очистки:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM bl;
 count
-------
 20000
(1 row)
S2> UPDATE bl SET pad = repeat('v', 100);
S2> VACUUM bl;
S2> SELECT (pgstattuple('bl')).dead_tuple_count AS dead;
 dead
-------
 20000
(1 row)
S1> COMMIT;
S2> VACUUM bl;
S2> SELECT (pgstattuple('bl')).dead_tuple_count AS dead;
 dead
------
    0
(1 row)
```

Пока S1 открыта, `VACUUM` в S2 не удалил ничего: все 20 000 мёртвых версий остались, потому что S1 ещё может их увидеть. После её `COMMIT` повторный `VACUUM` очистил всё. Вывод для практики: **долгие транзакции вредны** — даже простаивающая транзакция с открытым снимком (`idle in transaction`) раздувает таблицы.

## HOT-обновления

Обновление создаёт новую версию, а значит, и новые записи во **всех** индексах таблицы. Если же изменённый столбец не входит ни в один индекс, а на той же странице есть место, PostgreSQL использует **HOT** (heap-only tuple): новая версия лежит на той же странице и связана с предыдущей цепочкой, индексы не трогаются.

```sql
CREATE TABLE h1 (id int PRIMARY KEY, n int, pad text) WITH (fillfactor = 70);
CREATE TABLE h2 (id int PRIMARY KEY, n int, pad text) WITH (fillfactor = 70);
CREATE INDEX h2_n ON h2 (n);
INSERT INTO h1 SELECT g, 0, 'x' FROM generate_series(1, 1000) g;
INSERT INTO h2 SELECT g, 0, 'x' FROM generate_series(1, 1000) g;
UPDATE h1 SET pad = 'y' WHERE id <= 40;
UPDATE h2 SET n = n + 1 WHERE id <= 40;
SELECT pg_stat_force_next_flush();
SELECT relname, n_tup_upd, n_tup_hot_upd FROM pg_stat_user_tables WHERE schemaname = 'di07' AND relname IN ('h1', 'h2') ORDER BY relname;
```

```text
 pg_stat_force_next_flush
--------------------------

(1 row)

 relname | n_tup_upd | n_tup_hot_upd
---------+-----------+---------------
 h1      |        40 |            40
 h2      |        40 |             0
(2 rows)
```

В таблице `h1` обновлялся столбец без индекса: все 40 обновлений были HOT. В `h2` обновлялся индексированный столбец `n`: ни одного HOT-обновления, каждая новая версия получила записи в индексах. Пустое место на странице обеспечивает `fillfactor` ([модуль 01](../01-storage-and-pages/advanced.ru.md)): в примере он равен 70.

## Возраст транзакций и заморозка

Идентификаторы транзакций в PostgreSQL — 32-битные числа, и сравниваются они по кругу: «прошлое» — половина круга позади, «будущее» — половина впереди. Если очень старая версия не обновляется, со временем её `xmin` оказался бы «в будущем» и строка исчезла бы. Чтобы этого не случилось, `VACUUM` **замораживает** (freeze) старые версии: помечает их видимыми для всех. Возраст можно посмотреть:

```sql
SELECT datname, age(datfrozenxid) AS db_age FROM pg_database WHERE datname = 'learn';
SELECT relname, age(relfrozenxid) AS table_age FROM pg_class WHERE oid = 'acc'::regclass;
SHOW autovacuum_freeze_max_age;
SHOW vacuum_freeze_min_age;
SHOW vacuum_freeze_table_age;
```

```text
 datname | db_age
---------+--------
 learn   |   1741
(1 row)

 relname | table_age
---------+-----------
 acc     |        26
(1 row)

 autovacuum_freeze_max_age
---------------------------
 200000000
(1 row)

 vacuum_freeze_min_age
-----------------------
 50000000
(1 row)

 vacuum_freeze_table_age
-------------------------
 150000000
(1 row)
```

`age(datfrozenxid)` — число транзакций, прошедших с момента, до которого всё заморожено. Автоочистка принудительно запускается, когда возраст превышает `autovacuum_freeze_max_age` (по умолчанию 200 000 000, проверено). Предел безопасности — порядка двух миллиардов; если возраст приближается к нему, PostgreSQL отказывается принимать новые транзакции.

> ⚠️ Проверить: поведение при приближении к пределу (остановка приёма транзакций) описано по документации PostgreSQL («Routine Vacuuming»); в среде не воспроизводилось.

## MVCC в SQLite: режим WAL

По умолчанию SQLite использует откатный журнал и блокирует читателей на время записи. В режиме **WAL** писатель дописывает изменения в журнал, а читатели читают базу на момент своего начала:

```python
import sqlite3, os, tempfile
p = os.path.join(tempfile.mkdtemp(), "w.db")
w = sqlite3.connect(p, isolation_level=None)
print("journal_mode:", w.execute("PRAGMA journal_mode=WAL").fetchone()[0])
w.execute("CREATE TABLE t (id INTEGER PRIMARY KEY, v INT)")
w.execute("INSERT INTO t VALUES (1, 0)")
r = sqlite3.connect(p, isolation_level=None)
r.execute("BEGIN")
print("reader first read:", r.execute("SELECT v FROM t").fetchone()[0])
w.execute("UPDATE t SET v = 1")                  # the writer is not blocked by the open reader
print("reader second read:", r.execute("SELECT v FROM t").fetchone()[0], "(still its snapshot)")
r.execute("COMMIT")
print("reader after commit:", r.execute("SELECT v FROM t").fetchone()[0])
```

```text
journal_mode: wal
reader first read: 0
reader second read: 0 (still its snapshot)
reader after commit: 1
```

Открытый читатель увидел `0` и после записи другого соединения: он работает со своим снимком; новое значение `1` он увидел только в новой транзакции. Писатель не был заблокирован читателем. Это тоже многоверсионность, но другой реализации: версии хранятся в журнале, а не в таблице.

## Чек-лист эксплуатации

- Следите за долгими и «зависшими» транзакциями (`idle in transaction`): они держат горизонт очистки.
- Не отключайте autovacuum; для горячих таблиц настраивайте пороги.
- Для таблиц с частыми обновлениями оставляйте `fillfactor` ниже 100 и не индексируйте часто меняющиеся столбцы без нужды: это даёт HOT.
- Мониторьте возраст `age(datfrozenxid)`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Concurrency Control — Introduction (MVCC)](https://www.postgresql.org/docs/17/mvcc-intro.html)
- [PostgreSQL 17: Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [PostgreSQL 17: Heap-Only Tuples (HOT)](https://www.postgresql.org/docs/17/storage-hot.html)
- [PostgreSQL 17: Database Page Layout (tuple header)](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pgstattuple](https://www.postgresql.org/docs/17/pgstattuple.html)
- [SQLite: Write-Ahead Logging](https://www.sqlite.org/wal.html)
- Wu et al. An Empirical Evaluation of In-Memory Multi-Version Concurrency Control, VLDB 2017
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
