---
title: "MVCC: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и ACID](../06-transactions-and-acid/basics.ru.md), [Хранение и страницы](../01-storage-and-pages/basics.ru.md) · **Время:** ~2 ч

**MVCC** (multi-version concurrency control, многоверсионное управление параллельным доступом) решает задачу: читатели не должны ждать писателей, а писатели — читателей. Вместо одной копии строки база хранит несколько **версий**; каждая транзакция видит ту версию, которая была актуальна на момент её снимка. Модуль строит маленькое MVCC-хранилище на Python 3.14, затем находит те же механизмы в страницах PostgreSQL 17.5. Вывод скопирован из запуска.

## Версии строк в модели

Версия — это тройка `(xmin, xmax, значение)`: `xmin` — транзакция, создавшая версию, `xmax` — транзакция, которая её удалила или заменила (`None`, если версия жива). Транзакция начинает с **снимка**: множества уже зафиксированных транзакций. Версия видна, если создатель зафиксирован до снимка (или это сама транзакция), а удалившая транзакция — нет.

```python
class Conflict(Exception):
    pass

class Store:
    """A toy MVCC store: every key has a chain of versions (xmin, xmax, value)."""
    def __init__(self):
        self.versions = {}          # key -> list of [xmin, xmax, value]
        self.committed = set()      # ids of committed transactions
        self.aborted = set()
        self.active = {}            # xid -> snapshot (frozenset of xids committed at start)
        self.next_xid = 1

    def begin(self):
        xid = self.next_xid; self.next_xid += 1
        self.active[xid] = frozenset(self.committed)
        return xid

    def _sees(self, xid, v):
        snap, (xmin, xmax, _) = self.active[xid], v
        made = xmin == xid or xmin in snap                     # creator is me or was committed before my snapshot
        gone = xmax is not None and (xmax == xid or xmax in snap)   # deleter is me or was committed before my snapshot
        return made and not gone

    def read(self, xid, key):
        for v in self.versions.get(key, []):
            if self._sees(xid, v):
                return v[2]
        return None

    def write(self, xid, key, value):
        for v in self.versions.get(key, []):
            if self._sees(xid, v):
                if v[1] is not None and v[1] != xid and v[1] not in self.aborted:
                    raise Conflict(f"tx{xid}: row already updated by tx{v[1]}")
                v[1] = xid                                       # mark the old version as deleted by me
                break
        self.versions.setdefault(key, []).append([xid, None, value])

    def commit(self, xid):
        self.committed.add(xid); del self.active[xid]

    def abort(self, xid):
        self.aborted.add(xid); del self.active[xid]

    def vacuum(self):
        """Drop versions nobody can see: deleted by a committed tx that every active snapshot already sees, or created by an aborted tx."""
        removed = 0
        for key, chain in self.versions.items():
            keep = []
            for v in chain:
                dead = v[0] in self.aborted or (v[1] in self.committed and all(v[1] in s for s in self.active.values()))
                removed += dead
                if not dead:
                    keep.append(v)
            self.versions[key] = keep
        return removed

    def dump(self, key):
        return [tuple(v) for v in self.versions[key]]
```

Читатель, начавший до фиксации писателя, продолжает видеть старое значение:

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 100); db.commit(t0)

reader = db.begin()
writer = db.begin()
db.write(writer, "x", 90)
print("reader before commit:", db.read(reader, "x"))
db.commit(writer)
print("reader after commit :", db.read(reader, "x"), "(snapshot is fixed)")
newcomer = db.begin()
print("new transaction     :", db.read(newcomer, "x"))
print("version chain (xmin, xmax, value):", db.dump("x"))
```

```text
reader before commit: 100
reader after commit : 100 (snapshot is fixed)
new transaction     : 90
version chain (xmin, xmax, value): [(1, 3, 100), (3, None, 90)]
```

Обновление не меняет строку на месте: оно закрывает старую версию (`xmax = 3`) и добавляет новую. Читатель (транзакция 2) видит `100` и после коммита писателя, новичок — `90`. Никто никого не ждал.

## Конфликт двух писателей

Если две транзакции меняют одну строку, одна из них должна проиграть. Правило «побеждает первый» (first updater wins): вторая обнаруживает, что нужная ей версия уже закрыта другой транзакцией.

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 100); db.commit(t0)

a, b = db.begin(), db.begin()
db.write(a, "x", 90); db.commit(a)
try:
    db.write(b, "x", 80)                 # b works on an old snapshot, but the row has been changed since
except Conflict as e:
    print("conflict:", e)
db.abort(b)
print("chain:", db.dump("x"))
```

```text
conflict: tx3: row already updated by tx2
chain: [(1, 2, 100), (2, None, 90)]
```

Транзакция 3 работала на старом снимке, но строка успела измениться, и её запись отклонена. Откат второй транзакции оставляет цепочку версий в порядке: старая закрыта первой, новая жива.

## Те же версии в PostgreSQL

В PostgreSQL каждая версия строки (кортеж, tuple) хранит в заголовке `t_xmin`, `t_xmax` и `t_ctid` — указатель на следующую версию. Посмотрим страницу с помощью `pageinspect` ([модуль 01](../01-storage-and-pages/basics.ru.md)):

```sql
CREATE TABLE acc (id int, bal int);
INSERT INTO acc VALUES (1, 100);
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
UPDATE acc SET bal = 90 WHERE id = 1;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
SELECT ctid, xmin, xmax, * FROM acc;
```

```text
 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |      0 | (0,1)
(1 row)

 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |   2447 | (0,2)
  2 |   2447 |      0 | (0,2)
(2 rows)

 ctid  | xmin | xmax | id | bal
-------+------+------+----+-----
 (0,2) | 2447 |    0 |  1 |  90
(1 row)
```

После `UPDATE` на странице две версии: старая (`lp = 1`) получила `t_xmax` — идентификатор обновившей транзакции, и её `t_ctid` указывает на `(0,2)`; новая (`lp = 2`) создана этой же транзакцией (`t_xmin` второй версии равен `t_xmax` первой). Обычный `SELECT` показывает только новую: `ctid = (0,2)`. Идентификаторы транзакций в выводе меняются от запуска к запуску; важно соотношение между ними.

`DELETE` не стирает версию, а проставляет `t_xmax`:

```sql
SELECT lp, t_xmin, t_xmax, t_ctid,
       (t_infomask & 256) <> 0 AS xmin_committed, (t_infomask & 1024) <> 0 AS xmax_committed
FROM heap_page_items(get_raw_page('acc', 0));
DELETE FROM acc WHERE id = 1;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
SELECT count(*) AS visible_rows FROM acc;
```

```text
 lp | t_xmin | t_xmax | t_ctid | xmin_committed | xmax_committed
----+--------+--------+--------+----------------+----------------
  1 |   2446 |   2447 | (0,2)  | t              | t
  2 |   2447 |      0 | (0,2)  | t              | f
(2 rows)

 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |   2447 | (0,2)
  2 |   2447 |   2448 | (0,2)
(2 rows)

 visible_rows
--------------
            0
(1 row)
```

Столбцы `xmin_committed` и `xmax_committed` — **подсказочные биты** (hint bits) в заголовке: после первого обращения к строке PostgreSQL запоминает, что создатель и удалитель зафиксированы, чтобы не обращаться за этим в журнал статусов транзакций при каждом чтении. Последний запрос показывает `0` видимых строк, хотя обе версии физически лежат на странице: невидимы они, потому что их удалила зафиксированная транзакция.

## Читатели не ждут писателей

```text
S1> BEGIN;
S1> UPDATE cc SET bal = 1 WHERE id = 1;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
  90
(1 row)
S1> ROLLBACK;
```

Сеанс S1 держит незафиксированное обновление, а S2 мгновенно прочитал старое значение (90) и не заблокировался. Это главное преимущество MVCC над схемой «читатель блокирует писателя».

## Параллельное обновление строки

Что происходит, если два сеанса меняют одну строку, зависит от уровня изоляции ([модуль 06](../06-transactions-and-acid/advanced.ru.md)). Сначала `READ COMMITTED`:

```text
S1> BEGIN;
S1> UPDATE cc SET bal = bal - 10 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL READ COMMITTED;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
 100
(1 row)
S2> UPDATE cc SET bal = bal - 5 WHERE id = 1;
    -- S2 is waiting ...
S1> COMMIT;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
  85
(1 row)
S2> ROLLBACK;
```

Второй сеанс на `UPDATE` **ждёт**, пока первый не завершится. После `COMMIT` первого он перечитывает новую версию строки и применяет своё изменение к ней: `100 − 10 − 5 = 85`, обновление не потеряно. Теперь тот же сценарий на `REPEATABLE READ`:

```text
S1> BEGIN;
S1> UPDATE cc SET bal = bal - 10 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
 100
(1 row)
S2> UPDATE cc SET bal = bal - 5 WHERE id = 1;
    -- S2 is waiting ...
S1> COMMIT;
    -- S2 resumed:
ERROR:  could not serialize access due to concurrent update
S2> SELECT bal FROM cc WHERE id = 1;
ERROR:  current transaction is aborted, commands ignored until end of transaction block
S2> ROLLBACK;
```

Сеанс работает на фиксированном снимке, где баланс равен 100. Применить к нему изменение, не потеряв чужое, нельзя, поэтому PostgreSQL отменяет транзакцию: `could not serialize access due to concurrent update`. Приложение должно повторить транзакцию.

## Что запомнить

- MVCC хранит несколько версий строки; обновление создаёт новую версию и закрывает старую (`xmax`).
- Транзакция видит версии по своему снимку; читатели не блокируют писателей и наоборот.
- Два писателя одной строки конфликтуют: на `READ COMMITTED` второй ждёт и применяет изменение к новой версии, на `REPEATABLE READ` получает ошибку сериализации.
- В PostgreSQL версии лежат прямо в таблице; `DELETE` проставляет `t_xmax`, физически версия остаётся.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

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
