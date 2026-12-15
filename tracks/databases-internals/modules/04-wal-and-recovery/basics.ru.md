---
title: "WAL и восстановление: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# WAL и восстановление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хранение и страницы](../01-storage-and-pages/basics.ru.md), [B-деревья](../02-btree/basics.ru.md) · **Время:** ~2 ч

База данных изменяет страницы в памяти, а на диск их сбрасывает позже. Если питание пропадёт посреди изменения, данные окажутся в неопределённом состоянии: часть страниц записана, часть нет, а `COMMIT` уже мог вернуть «успех». **Журнал предзаписи** (write-ahead log, WAL) решает эту задачу. Модуль строит модель восстановления на Python 3.14 и показывает реальные записи WAL и восстановление после аварии на PostgreSQL 17.5. Вывод скопирован из запуска.

## Правило журнала

Перед изменением страницы на диске в журнал дописывается запись о нём, и журнал сбрасывается на диск **раньше**. Транзакция считается зафиксированной, когда её запись `COMMIT` оказалась в журнале на диске, — сами страницы данных могут быть записаны когда угодно позже. Журнал пишется только в конец, то есть последовательно и дёшево; страницы же разбросаны по файлам.

Две политики буферного пула определяют, что нужно уметь при восстановлении:

- **steal** — грязная страница может попасть на диск до `COMMIT` её транзакции (пул нужно освобождать); значит, при сбое на диске окажутся изменения незавершённых транзакций, и их нужно **откатить** (undo);
- **no-force** — `COMMIT` не заставляет записывать страницы; значит, при сбое на диске нет изменений зафиксированных транзакций, и их нужно **повторить** (redo).

## Модель

```python
import json

class ToyDB:
    """Pages on 'disk', a buffer in memory, a log. Policy: STEAL (dirty pages may reach disk
    before commit) and NO-FORCE (a commit does not write pages, only the log)."""
    def __init__(self):
        self.disk = {}            # page_id -> (value, page_lsn)   durable
        self.log_disk = []        # flushed log records            durable
        self.log_tail = []        # log records still in memory    lost on a crash
        self.buf = {}             # page_id -> [value, page_lsn, dirty]   lost on a crash
        self.lsn = 0
        self.active = set()

    def _append(self, rec):
        self.lsn += 1
        rec["lsn"] = self.lsn
        self.log_tail.append(rec)
        return self.lsn

    def flush_log(self):
        self.log_disk += self.log_tail
        self.log_tail = []

    def _page(self, pid):
        if pid not in self.buf:
            v, l = self.disk.get(pid, (0, 0))
            self.buf[pid] = [v, l, False]
        return self.buf[pid]

    def begin(self, tx):
        self.active.add(tx)
        self._append({"type": "begin", "tx": tx})

    def write(self, tx, pid, new):
        page = self._page(pid)
        lsn = self._append({"type": "update", "tx": tx, "page": pid, "old": page[0], "new": new})
        page[0], page[1], page[2] = new, lsn, True      # pageLSN remembers the last change

    def commit(self, tx):
        self._append({"type": "commit", "tx": tx})
        self.flush_log()                                # WAL rule: the commit record is durable first
        self.active.discard(tx)

    def steal(self, pid):
        """The buffer manager evicts a dirty page: the log up to its pageLSN must be flushed first."""
        value, lsn, _ = self.buf[pid]
        self.flush_log()
        self.disk[pid] = (value, lsn)
        del self.buf[pid]

    def crash(self):
        self.buf, self.log_tail, self.active = {}, [], set()   # memory is gone

    def recover(self):
        log = self.log_disk
        committed = {r["tx"] for r in log if r["type"] == "commit"}
        started = {r["tx"] for r in log if r["type"] == "begin"}
        losers = started - committed
        redone = undone = 0
        for r in log:                                   # REDO: repeat history, only where needed
            if r["type"] == "update":
                v, l = self.disk.get(r["page"], (0, 0))
                if l < r["lsn"]:
                    self.disk[r["page"]] = (r["new"], r["lsn"])
                    redone += 1
        for r in reversed(log):                         # UNDO: roll losers back, newest first
            if r["type"] == "update" and r["tx"] in losers:
                self.disk[r["page"]] = (r["old"], self.disk[r["page"]][1])
                undone += 1
        return sorted(committed), sorted(losers), redone, undone
```

У каждой записи журнала есть номер `lsn` (log sequence number), а страница хранит `page_lsn` — номер последней записи, изменившей её. Это нужно, чтобы при восстановлении повторять только то, что ещё не применено.

## Зафиксированная транзакция переживает сбой

T1 фиксируется, T2 — нет. Страницы ни одной из них на диск не попали:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.write("T1", "B", 200); db.commit("T1")
db.begin("T2"); db.write("T2", "C", 999)            # T2 never commits
print("disk before crash:", db.disk, " log on disk:", len(db.log_disk), " log in memory:", len(db.log_tail))
db.crash()
print("after the crash, nothing in memory; disk:", db.disk)
committed, losers, redone, undone = db.recover()
print("committed:", committed, "losers:", losers, "redo applied:", redone, "undo applied:", undone)
print("disk after recovery:", db.disk)
```

```text
disk before crash: {}  log on disk: 4  log in memory: 2
after the crash, nothing in memory; disk: {}
committed: ['T1'] losers: [] redo applied: 2 undo applied: 0
disk after recovery: {'A': (100, 2), 'B': (200, 3)}
```

После сбоя память пуста, а на диске — ничего. Восстановление читает журнал: T1 зафиксирована, поэтому оба её изменения **повторены** (redo 2), у T2 нет записи `commit`, но и её изменение не успело попасть в журнал на диске — потеряны вместе с памятью, откатывать нечего. Данные зафиксированной транзакции восстановлены целиком.

## Незавершённая транзакция откатывается

Теперь страница T2 всё же попала на диск (steal), а сама T2 — нет:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.commit("T1")
db.begin("T2"); db.write("T2", "C", 999)
db.steal("C")                                       # STEAL: the uncommitted value reaches the disk
print("disk before crash:", db.disk)
db.crash()
committed, losers, redone, undone = db.recover()
print("redo applied:", redone, "undo applied:", undone)
print("disk after recovery:", db.disk)
```

```text
disk before crash: {'C': (999, 5)}
redo applied: 1 undo applied: 1
disk after recovery: {'C': (0, 5), 'A': (100, 2)}
```

На диске лежало `C = 999` от незафиксированной транзакции. Восстановление повторило изменения (redo 1: T1) и **откатило** T2 (undo 1): `C` вернулось к `0`. Поэтому в записи журнала хранится не только новое, но и старое значение. Обратите внимание: перед записью страницы `steal` сбрасывает журнал — иначе откатывать было бы нечем (правило «журнал раньше данных»).

## Повторять можно сколько угодно

Если сервер упадёт во время восстановления, оно выполнится заново — результат тот же:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.commit("T1")
db.crash()
print("recovery 1:", db.recover()[2:], db.disk)
print("recovery 2:", db.recover()[2:], db.disk)       # a crash during recovery: do it again
```

```text
recovery 1: (1, 0) {'A': (100, 2)}
recovery 2: (0, 0) {'A': (100, 2)}
```

Первое восстановление повторило одно изменение, второе увидело, что `page_lsn` страницы уже равен номеру записи, и ничего не сделало. Такое свойство называется **идемпотентностью** восстановления.

## Незафиксированное исчезает

Журнал на диске содержит только то, что сбросили. Записи, оставшиеся в памяти, при сбое теряются:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100)
db.crash()                                          # the commit was never requested: the log tail is lost
print("log on disk:", db.log_disk)
print("recover:", db.recover(), db.disk)
```

```text
log on disk: []
recover: ([], [], 0, 0) {}
```

Транзакция, не успевшая сделать `COMMIT`, не оставила следов. Так и должно быть: клиент не получал подтверждения.

## Цена: fsync

Запись в файл ещё не означает долговечность: операционная система держит данные в кеше. `fsync` заставляет её сбросить данные на устройство и ждать подтверждения. Измерим три способа записи 300 записей по 100 байт:

```python
import os, time, tempfile
path = os.path.join(tempfile.mkdtemp(), "wal.bin")
rec = b"x" * 100
N = 300

def run(mode):
    fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_TRUNC)
    t = time.perf_counter()
    if mode == "fsync every commit":
        for _ in range(N):
            os.write(fd, rec); os.fsync(fd)
    elif mode == "group of 30 commits":
        for i in range(N):
            os.write(fd, rec)
            if i % 30 == 29:
                os.fsync(fd)
    else:                                            # no fsync at all
        for _ in range(N):
            os.write(fd, rec)
    elapsed = time.perf_counter() - t
    os.close(fd)
    return elapsed

res = {m: run(m) for m in ("fsync every commit", "group of 30 commits", "no fsync")}
for m, s in res.items():
    print(f"{m:<20} {s * 1000:8.1f} ms  ({N / s:>9,.0f} commits/s)")
```

```text
fsync every commit      266.0 ms  (    1,128 commits/s)
group of 30 commits      11.4 ms  (   26,230 commits/s)
no fsync                  1.3 ms  (  239,177 commits/s)
```

`fsync` на каждый коммит ограничивает скорость числом синхронизаций диска (на этом запуске ~1100 в секунду), `fsync` на группу из 30 коммитов — более чем в 20 раз быстрее, без `fsync` — быстрее ещё, но данные не защищены. Объединение чужих коммитов в один `fsync` называется **групповым коммитом** (group commit): так работают реальные базы, пока записывающие транзакции ждут общей синхронизации. Числа зависят от диска и машины; важно отношение.

## WAL в PostgreSQL

Настройки, определяющие журнал:

```sql
SELECT name, setting FROM pg_settings WHERE name IN ('wal_level','fsync','synchronous_commit','full_page_writes','wal_segment_size','checkpoint_timeout','max_wal_size','wal_buffers') ORDER BY name;
```

```text
        name        | setting
--------------------+----------
 checkpoint_timeout | 300
 fsync              | on
 full_page_writes   | on
 max_wal_size       | 1024
 synchronous_commit | on
 wal_buffers        | 512
 wal_level          | replica
 wal_segment_size   | 16777216
(8 rows)
```

`wal_level = replica` — журнал содержит достаточно для репликации; `wal_segment_size` — 16 МБ (16 777 216); `fsync = on` и `full_page_writes = on` — безопасные значения по умолчанию, которые нельзя отключать на рабочей базе.

Посмотрим, что реально пишется. После `CHECKPOINT` вставим две строки по одной и посмотрим записи журнала между позициями (LSN) через `pg_walinspect`:

```sql
CHECKPOINT;
SELECT pg_current_wal_lsn() AS lsn0 \gset
INSERT INTO acct VALUES (11, 100);
SELECT pg_current_wal_lsn() AS lsn1 \gset
INSERT INTO acct VALUES (12, 100);
SELECT pg_current_wal_lsn() AS lsn2 \gset
SELECT start_lsn >= :'lsn1' AS second_stmt, resource_manager, record_type, record_length, fpi_length
FROM pg_get_wal_records_info(:'lsn0', :'lsn2') ORDER BY start_lsn;
```

```text
 second_stmt | resource_manager | record_type | record_length | fpi_length
-------------+------------------+-------------+---------------+------------
 f           | Heap             | INSERT      |           474 |        420
 f           | Btree            | INSERT_LEAF |           313 |        260
 f           | Transaction      | COMMIT      |            34 |          0
 t           | Heap             | INSERT      |            63 |          0
 t           | Btree            | INSERT_LEAF |            64 |          0
 t           | Transaction      | COMMIT      |            34 |          0
(6 rows)
```

Каждая вставка — три записи: `Heap INSERT` (строка в таблице), `Btree INSERT_LEAF` (ключ в индексе, [модуль 02](../02-btree/basics.ru.md)) и `Transaction COMMIT`. Запись `COMMIT` — 34 байта: именно её сброс на диск делает транзакцию долговечной. Но у первой вставки записи в 474 и 313 байт, а у второй — 63 и 64: первая обязана записать ещё и образ страницы (колонка `fpi_length`), причину объясняет продвинутый уровень.

## Восстановление после аварии

Проверим на настоящем сервере. Создаётся таблица, две строки фиксируются и сбрасывается контрольная точка, ещё одна строка фиксируется, а в параллельном соединении открывается транзакция со вставкой четвёртой строки, которая не фиксируется. Затем сервер останавливается в режиме `immediate` (как при потере питания: без сброса страниц) и запускается снова. В журнале сервера:

```text
LOG:  database system was not properly shut down; automatic recovery in progress
LOG:  redo starts at 0/880D7DF8
LOG:  redo done at 0/880D7FB0 system usage: CPU: user: 0.00 s, system: 0.00 s, elapsed: 0.00 s
LOG:  database system is ready to accept connections
```

Сервер понял, что завершение было нештатным, нашёл позицию `redo starts at` — начало повтора с последней контрольной точки — и повторил журнал до конца (`redo done`). Что осталось в таблице:

```sql
SELECT id, note FROM crashdemo ORDER BY id;
```

```text
 id |            note
----+----------------------------
  1 | committed
  2 | committed
  3 | committed after checkpoint
(3 rows)
```

Все три зафиксированные строки на месте, строка `never committed` пропала. Зафиксированная после контрольной точки строка 3 существовала только в журнале — и была восстановлена повтором.

## Что запомнить

- Журнал пишется раньше данных; `COMMIT` долговечен, когда его запись сброшена на диск (`fsync`).
- Политики steal и no-force требуют и повтора (redo), и отката (undo) при восстановлении.
- Восстановление идемпотентно: `page_lsn` не даёт применить запись дважды.
- `fsync` дорог: групповой коммит делит его цену между транзакциями.
- В PostgreSQL каждое изменение страницы (и таблицы, и индекса) — запись WAL.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
