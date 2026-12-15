---
title: "Хранение и страницы: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Хранение и страницы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: реляционная модель](../../../sql/modules/01-relational-model/basics.ru.md), [операционные системы](../../../operating-systems/overview.ru.md) · **Время:** ~2 ч

Таблица в SQL — это набор строк, но на диске нет «строк в таблице»: есть файлы, состоящие из **страниц** (pages) фиксированного размера. Модуль показывает, как устроены страница и файл, зачем нужен буферный пул (buffer pool) и что происходит при `DELETE`. Модели структур написаны на Python 3.14, реальные страницы показаны на PostgreSQL 17.5 через расширение `pageinspect`. Весь вывод скопирован из запуска.

## Почему страницы

Диск (SSD и особенно HDD) читает и пишет блоками, а не байтами; чтение одного байта всё равно приносит весь блок. Поэтому база читает и пишет данные **страницами**: PostgreSQL — по 8 КБ, SQL Server — по 8 КБ, InnoDB (MySQL) — по 16 КБ, SQLite — по 4 КБ по умолчанию. Одна страница — единица ввода-вывода, кеширования, блокировки и восстановления.

Файл таблицы — это последовательность страниц: страница 0, страница 1 и так далее. Такой файл называют **heap-файлом** (кучей): строки лежат в порядке вставки, без упорядочивания по ключу. Адрес строки — пара «номер страницы, номер слота»; в PostgreSQL она называется `ctid`.

## Страница со слотами

Строки разной длины нужно уложить в 8 КБ так, чтобы их можно было находить, удалять и перемещать внутри страницы. Стандартное решение — **slotted page**:

- в начале страницы — заголовок и **массив слотов** (line pointers), каждый хранит смещение и длину строки;
- сами строки (tuples) записываются **с конца** страницы к началу;
- свободное место — между массивом слотов и строками.

Адрес строки — номер слота, а не смещение: строку можно переместить внутри страницы (уплотнить), и внешние ссылки на неё не изменятся. Модель на Python:

```python
import struct

class SlottedPage:
    """A toy 8 KB page: slot array grows from the front, tuples grow from the end."""
    HEADER = 8          # lower (2 bytes), upper (2 bytes), slot count (2), flags (2)
    SLOT = 4            # offset (2 bytes) + length (2 bytes)

    def __init__(self, size=8192):
        self.size = size
        self.buf = bytearray(size)
        self.lower = self.HEADER
        self.upper = size
        self.slots = []                     # (offset, length) or None for a dead slot

    def free_space(self):
        return self.upper - self.lower

    def insert(self, data: bytes):
        need = len(data) + self.SLOT
        if need > self.free_space():
            return None                     # the caller must use another page
        self.upper -= len(data)
        self.buf[self.upper:self.upper + len(data)] = data
        self.slots.append((self.upper, len(data)))
        self.lower += self.SLOT
        return len(self.slots) - 1          # slot number: a stable address inside the page

    def read(self, slot):
        off, ln = self.slots[slot]
        return bytes(self.buf[off:off + ln])

    def delete(self, slot):
        self.slots[slot] = None             # the bytes stay: only the slot dies

    def compact(self):
        """Move live tuples to the end of the page; slot numbers do not change."""
        live = [(i, self.read(i)) for i, s in enumerate(self.slots) if s]
        self.upper = self.size
        for i, data in live:
            self.upper -= len(data)
            self.buf[self.upper:self.upper + len(data)] = data
            self.slots[i] = (self.upper, len(data))
```

Вставка, удаление и уплотнение:

```python
# (class SlottedPage from above)
page = SlottedPage()
for word in [b"alpha", b"bravo-bravo", b"charlie"]:
    print("slot", page.insert(word), "free", page.free_space())
page.delete(1)
print("after delete: free", page.free_space(), "slots", page.slots)
page.compact()
print("after compact: free", page.free_space(), "slots", page.slots)
print("slot 2 still reads:", page.read(2))
```

```text
slot 0 free 8175
slot 1 free 8160
slot 2 free 8149
after delete: free 8149 slots [(8187, 5), None, (8169, 7)]
after compact: free 8160 slots [(8187, 5), None, (8180, 7)]
slot 2 still reads: b'charlie'
```

После `delete` свободного места не прибавилось: удалилась только запись в слоте, а байты остались. Место вернулось только при уплотнении (`compact`), причём номер слота 2 сохранился: читатель по-прежнему находит `charlie`. Слот 1 остался «мёртвым» и может быть переиспользован.

Сколько строк помещается в страницу, зависит от их длины и накладных расходов:

```python
# (class SlottedPage from above)
page = SlottedPage()
n = 0
while page.insert(b"x" * 100) is not None:
    n += 1
print("100-byte rows per 8 KB page:", n, "free bytes left:", page.free_space())
```

```text
100-byte rows per 8 KB page: 78 free bytes left: 72
```

78 строк по 100 байт, потому что на каждую строку добавляется 4 байта слота, а в заголовке — 8 байт.

## Настоящая страница PostgreSQL

В PostgreSQL та же схема. Создадим таблицу из пяти строк и посмотрим заголовок страницы 0 через `pageinspect`:

```sql
CREATE TABLE t (id int, name text);
INSERT INTO t SELECT g, 'row'||g FROM generate_series(1,5) g;
SELECT lower, upper, special, pagesize FROM page_header(get_raw_page('t', 0));
```

```text
 lower | upper | special | pagesize
-------+-------+---------+----------
    44 |  7992 |    8192 |     8192
(1 row)
```

`lower` — конец массива слотов, `upper` — начало области строк, `special` — начало области служебных данных индекса (для таблицы равно размеру страницы). Заголовок занимает 24 байта, на каждую строку — слот в 4 байта: после пяти строк `lower = 24 + 5 × 4 = 44`.

Сами строки:

```sql
SELECT lp, lp_off, lp_len, t_xmin, t_ctid, t_hoff FROM heap_page_items(get_raw_page('t', 0));
```

```text
 lp | lp_off | lp_len | t_xmin | t_ctid | t_hoff
----+--------+--------+--------+--------+--------
  1 |   8152 |     33 |   2191 | (0,1)  |     24
  2 |   8112 |     33 |   2191 | (0,2)  |     24
  3 |   8072 |     33 |   2191 | (0,3)  |     24
  4 |   8032 |     33 |   2191 | (0,4)  |     24
  5 |   7992 |     33 |   2191 | (0,5)  |     24
(5 rows)
```

Адреса `lp_off` убывают: каждая следующая строка записана перед предыдущей, ближе к началу страницы. Длина `lp_len` — 33 байта: 24 байта заголовка строки (`t_hoff`) и данные. `t_ctid` — адрес этой версии строки: страница 0, слот 1–5.

## Что делает DELETE

Удалим две строки и посмотрим на страницу:

```sql
DELETE FROM t WHERE id IN (2, 4);
SELECT lp, lp_flags, lp_off, lp_len, t_xmax <> 0 AS has_xmax FROM heap_page_items(get_raw_page('t', 0));
```

```text
 lp | lp_flags | lp_off | lp_len | has_xmax
----+----------+--------+--------+----------
  1 |        1 |   8152 |     33 | f
  2 |        1 |   8112 |     33 | t
  3 |        1 |   8072 |     33 | f
  4 |        1 |   8032 |     33 | t
  5 |        1 |   7992 |     33 | f
(5 rows)
```

Слоты 2 и 4 остались на месте (`lp_flags = 1`, нормальная строка), у них появился `t_xmax` — идентификатор транзакции, которая удалила строку. Байты не тронуты: другие транзакции могут ещё видеть старую версию (подробно — в модуле про [MVCC](../07-mvcc/basics.ru.md)). Освободить место может только `VACUUM`:

```sql
VACUUM t;
SELECT lp, lp_flags, lp_off, lp_len FROM heap_page_items(get_raw_page('t', 0));
SELECT lower, upper FROM page_header(get_raw_page('t', 0));
```

```text
 lp | lp_flags | lp_off | lp_len
----+----------+--------+--------
  1 |        1 |   8152 |     33
  2 |        0 |      0 |      0
  3 |        1 |   8112 |     33
  4 |        0 |      0 |      0
  5 |        1 |   8072 |     33
(5 rows)

 lower | upper
-------+-------
    44 |  8072
(1 row)
```

После `VACUUM` слоты 2 и 4 свободны (`lp_flags = 0`), а оставшиеся строки сдвинуты к концу страницы: `upper` вырос с 7992 до 8072, строки 3 и 5 переехали на новые смещения, но их номера слотов прежние. `lower` не изменился: массив слотов не сжимается, освободившиеся слоты ждут новых строк. Сам файл `DELETE` не уменьшает: место возвращается внутрь таблицы, а размер файла уменьшает только перестройка (`VACUUM FULL`) или отсечение пустых страниц в конце файла.

## Адрес строки меняется при UPDATE

`UPDATE` в PostgreSQL создаёт **новую версию** строки:

```sql
SELECT ctid, id FROM t WHERE id = 3;
UPDATE t SET name = 'moved' WHERE id = 3;
SELECT ctid, id FROM t WHERE id = 3;
```

```text
 ctid  | id
-------+----
 (0,3) |  3
(1 row)

 ctid  | id
-------+----
 (0,2) |  3
(1 row)
```

До обновления строка с `id = 3` лежала в `(0,3)`, после — в `(0,2)`: новая версия заняла слот 2, освобождённый `VACUUM`. Поэтому `ctid` нельзя хранить как постоянный идентификатор: для этого служит первичный ключ.

## Много страниц

Тысяча строк по 100 байт занимает больше страницы:

```sql
CREATE TABLE t2 (id int, pad text);
INSERT INTO t2 SELECT g, repeat('x', 100) FROM generate_series(1, 1000) g;
SELECT pg_relation_size('t2') AS bytes, pg_relation_size('t2') / current_setting('block_size')::int AS pages, (SELECT count(*) FROM t2) AS rows;
```

```text
 bytes  | pages | rows
--------+-------+------
 147456 |    18 | 1000
(1 row)
```

18 страниц по 8 КБ — 147 456 байт. Размер таблицы всегда кратен размеру страницы, а строки раскладываются по страницам по порядку вставки:

```sql
SELECT (ctid::text::point)[0]::int AS page, count(*) AS rows FROM t2 GROUP BY 1 ORDER BY 1 LIMIT 3;
```

```text
 page | rows
------+------
    0 |   58
    1 |   58
    2 |   58
(3 rows)
```

На страницу помещается 58 строк. Это число прямо определяет стоимость сканирования: чтобы прочитать таблицу целиком, нужно прочитать все страницы.

## Буферный пул

Читать каждый раз страницу с диска медленно. **Буферный пул** — область памяти из фиксированного числа **кадров** (frames), каждый кадр хранит одну страницу. Алгоритм простой: запрошенная страница уже в пуле — **попадание** (hit), иначе — **промах** (miss): страницу читают с диска, а если кадров нет, вытесняют одну из имеющихся.

Классическая политика вытеснения — LRU (least recently used): уходит страница, к которой дольше всего не обращались. Модель:

```python
from collections import OrderedDict

class LRUPool:
    def __init__(self, frames):
        self.frames, self.cache = frames, OrderedDict()
        self.hits = self.misses = 0

    def get(self, page_id):
        if page_id in self.cache:
            self.cache.move_to_end(page_id)         # most recently used goes to the end
            self.hits += 1
        else:
            self.misses += 1                        # a disk read
            if len(self.cache) >= self.frames:
                self.cache.popitem(last=False)      # evict the least recently used page
            self.cache[page_id] = True

    def ratio(self):
        return self.hits / (self.hits + self.misses)
```

Нагрузка, в которой 100 «горячих» страниц получают 90% чтений, а остальные страницы — разбросаны:

```python
# (class LRUPool from above)
import random
random.seed(1)
hot = list(range(100))                               # 100 hot pages get 90% of the reads
cold = list(range(100, 10_000))
pool = LRUPool(frames=200)
for _ in range(50_000):
    pool.get(random.choice(hot) if random.random() < 0.9 else random.choice(cold))
print(f"hit ratio with a hot set: {pool.ratio():.1%}")
```

```text
hit ratio with a hot set: 89.8%
```

Попаданий около 90%: пул на 200 кадров держит все горячие страницы, а каждое чтение холодной страницы — промах. Это и есть выгода кеша: пул из 200 страниц (1,6 МБ) обслужил 90% чтений.

## Сканирование ломает кеш

Одно полное чтение большой таблицы (seq scan) проходит через пул сотни страниц, которые больше не понадобятся, и вытесняет горячие:

```python
# (class LRUPool from above)
import random
random.seed(1)
hot = list(range(100))
pool = LRUPool(frames=200)
def workload(scan):
    for _ in range(20_000):
        pool.get(random.choice(hot))
    if scan:
        for p in range(100_000, 100_000 + 300):    # one table scan of 300 pages
            pool.get(p)
    pool.hits = pool.misses = 0
    for _ in range(5_000):
        pool.get(random.choice(hot))
    return pool.misses
print("disk reads for 5000 hot reads, no scan:     ", workload(False))
pool = LRUPool(frames=200)
print("disk reads for 5000 hot reads, after a scan:", workload(True))
```

```text
disk reads for 5000 hot reads, no scan:      0
disk reads for 5000 hot reads, after a scan: 100
```

До сканирования 5000 горячих чтений не обратились к диску ни разу. После сканирования 300 страниц пул из 200 кадров вытеснил **все** 100 горячих страниц, и каждую пришлось читать заново. Реальные СУБД защищаются от этого (см. продвинутый уровень).

## Что запомнить

- Страница — единица ввода-вывода: 8 КБ в PostgreSQL и SQL Server.
- Строки лежат на странице со слотами: адрес строки — страница плюс номер слота.
- `DELETE` не освобождает место сразу: место возвращается позже (`VACUUM`).
- Размер таблицы кратен размеру страницы; число страниц определяет стоимость полного сканирования.
- Буферный пул держит горячие страницы в памяти; полное сканирование может вытеснить их.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: TOAST](https://www.postgresql.org/docs/17/storage-toast.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pg_buffercache](https://www.postgresql.org/docs/17/pgbuffercache.html)
- [PostgreSQL 17: Storage Parameters (fillfactor)](https://www.postgresql.org/docs/17/sql-createtable.html#RELOPTION-FILLFACTOR)
- [SQLite: PRAGMA page_size](https://www.sqlite.org/pragma.html#pragma_page_size)
- [SQLite: Database file format](https://www.sqlite.org/fileformat2.html)
- Alex Petrov. Database Internals, part I (O'Reilly)
