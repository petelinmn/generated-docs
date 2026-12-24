---
title: "Spanner и NewSQL: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Spanner и NewSQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Распределённые транзакции](../10-distributed-transactions/basics.ru.md), [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md), [Время и порядок событий](../02-time-and-ordering/basics.ru.md) · **Время:** ~3 ч

Шардирование вручную лишает базу транзакций и JOIN между шардами. Системы **NewSQL**, или distributed SQL (Spanner, CockroachDB, YugabyteDB, TiDB), сохраняют SQL и транзакции, а распределение берут на себя. Их строительные блоки вы уже видели: [секционирование](../12-partitioning-and-hashing/basics.ru.md), [консенсус](../08-consensus-and-raft/basics.ru.md) и [2PC](../10-distributed-transactions/basics.ru.md). Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

Ручное разбиение данных на шарды отнимает у базы транзакции и соединения между шардами. Системы распределённого SQL (NewSQL: Spanner, CockroachDB, YugabyteDB, TiDB) оставляют SQL и транзакции и берут распределение на себя: таблицы режутся на диапазоны, каждый диапазон реплицируется группой консенсуса, а транзакции между диапазонами идут через двухфазную фиксацию. Модуль показывает три идеи: версионирование (MVCC) и чтение снимка по метке времени, проблему меток времени от разных часов и подтверждение фиксации с ожиданием (commit wait) в Spanner. Сквозной пример — перевод денег между двумя счетами в разных диапазонах. Опирается на [модуль 08](../08-consensus-and-raft/basics.ru.md) (группы консенсуса), [модуль 10](../10-distributed-transactions/basics.ru.md) (2PC), [модуль 02](../02-time-and-ordering/basics.ru.md) (часы расходятся) и [модуль 12](../12-partitioning-and-hashing/basics.ru.md) (диапазоны ключей); версии строк в обычной СУБД — в [«Внутреннем устройстве БД»](../../../databases-internals/overview.ru.md).

К концу модуля читатель умеет:

- объяснить, как устроена распределённая SQL-система: диапазоны, группы консенсуса, 2PC;
- прочитать согласованный снимок данных по метке времени без блокировок;
- показать, как метки времени с разных часов ломают порядок транзакций;
- объяснить ожидание фиксации и его цену `2ε`.

## Архитектура за минуту

Таблица разбита на диапазоны ключей (в Spanner — splits, в CockroachDB — ranges, в TiKV — regions). Каждый диапазон реплицирован группой Paxos или Raft с лидером. Транзакция, затронувшая несколько диапазонов, проходит 2PC, где **участник — не машина, а группа**: отказ узла переживается выбором нового лидера, и решение не теряется.

## Проблема меток времени

Для MVCC и порядка транзакций каждой фиксации нужна метка. Взять её из локальных часов нельзя.

```python
def commit(true_time, clock_offset):
    return true_time + clock_offset          # a timestamp taken from the node's own clock, ms

t1 = commit(true_time=1000, clock_offset=+5)   # T1 commits first, on a fast clock
t2 = commit(true_time=1002, clock_offset=-4)   # T2 starts after T1 has committed, on a slow clock
print("T1 ts:", t1, " T2 ts:", t2, " T2 ordered before T1:", t2 < t1)
```

```text
T1 ts: 1005  T2 ts: 998  T2 ordered before T1: True
```

`T2` началась после подтверждения `T1`, но получила меньшую метку: читатель по меткам увидит `T2` без `T1`. Гарантия, что порядок меток совпадает с реальным порядком, называется **внешней согласованностью** (external consistency), то есть [строгой сериализуемостью](../06-consistency-models/expert.ru.md).

## TrueTime и commit wait

**TrueTime** возвращает не момент, а интервал `[earliest, latest]`, внутри которого лежит истинное время; `ε` — половина его ширины. Транзакция берёт метку `s = latest` и **ждёт**, пока `earliest > s`, прежде чем объявить фиксацию.

```python
import random

def run(eps, wait, seed, pairs=10_000):
    """Clock error is within [-eps, +eps]. Returns (ordering violations, average added latency)."""
    rng = random.Random(seed)
    violations, waited = 0, 0.0
    for _ in range(pairs):
        e1, e2 = rng.uniform(-eps, eps), rng.uniform(-eps, eps)
        now = 1000.0
        s1 = now + e1 + eps                  # s = TT.now().latest
        done = s1 - e1 + eps if wait else now  # wait until TT.now().earliest > s
        start2 = done + rng.uniform(0, 1)    # T2 starts after T1 is reported committed
        s2 = start2 + e2 + eps
        violations += s2 <= s1
        waited += done - now
    return violations, round(waited / pairs, 1)

for eps in (1, 7):
    for wait in (False, True):
        v, w = run(eps, wait, seed=1)
        print(f"eps={eps} ms commit_wait={wait!s:5} violations={v:5} added latency={w} ms")
```

```text
eps=1 ms commit_wait=False violations= 2933 added latency=0.0 ms
eps=1 ms commit_wait=True  violations=    0 added latency=2.0 ms
eps=7 ms commit_wait=False violations= 4641 added latency=0.0 ms
eps=7 ms commit_wait=True  violations=    0 added latency=14.0 ms
```

Без ожидания порядок нарушается часто, с ожиданием — никогда, а добавленная задержка равна `2ε`. Отсюда интерес к точным часам: чем меньше погрешность, тем дешевле гарантия.

## Что запомнить

- Данные делятся на диапазоны, каждый — отдельная группа консенсуса.
- Транзакция внутри группы дешевле, чем между группами.
- 2PC поверх реплицированных участников не зависает из-за отказа одной машины.
- Метки времени с разных часов без поправки нарушают порядок.
- Commit wait: не сообщать о фиксации, пока метка гарантированно не в прошлом.
- MVCC даёт согласованные чтения снимка без блокировок.

## Аналогия: банковская выписка на дату

Выписка «на 25 число» не зависит от того, что происходит сегодня: банк хранит все версии баланса с датами и по запросу берёт последнюю версию не позже указанной даты. Поэтому выписка всегда сходится: сумма на двух счетах после перевода совпадает с суммой до него, либо перевод виден целиком, либо не виден. Но если бы часы в двух отделениях расходились, перевод мог получить в одном отделении дату позже, чем транзакция, которая началась после него, и порядок бы нарушился. Банк с точными часами сначала ждёт, пока «дата перевода» точно наступит у всех, и только потом отвечает клиенту.

```mermaid
flowchart LR
    T[transaction: alice -30, bob +30] --> C{touches how many ranges?}
    C -->|1| G1[one consensus group: cheap]
    C -->|2+| P[2PC across groups]
    P --> W[commit wait: ts is certainly past]
    W --> A[answer client]
    R[read-only query] --> S[snapshot at ts: no locks]
```

## Сценарий: перевод между диапазонами и снимки по метке времени

`Range` хранит для ключа версии «метка фиксации — значение»; `read(key, ts)` возвращает последнюю версию не позже `ts` и не требует блокировок. Функция `transfer` пишет в оба диапазона с одной общей меткой (в настоящей системе атомарность обеспечивает 2PC). Два перевода идут на метках 20 и 30; затем проверяются чтения снимков, чтение «последнего» из разных диапазонов и число диапазонов, затронутых транзакцией. Скрипт `mvcc.py` использует только стандартную библиотеку (Python 3.13):

```python
class Range:
    """One key range (a consensus group in a real system) storing versions: key -> [(commit_ts, value)]."""
    def __init__(self, name):
        self.name, self.versions = name, {}
    def write(self, key, ts, value):
        self.versions.setdefault(key, []).append((ts, value))
    def read(self, key, ts):
        """A snapshot read: the newest version with commit timestamp <= ts. No locks needed."""
        visible = [v for t, v in self.versions.get(key, []) if t <= ts]
        return visible[-1] if visible else None

r1, r2 = Range("range-1 (alice)"), Range("range-2 (bob)")
r1.write("alice", 10, 100); r2.write("bob", 10, 100)

def transfer(ts, amount, apply_second=True):
    """Both writes carry the SAME commit timestamp; in a real system 2PC makes them atomic."""
    a = r1.read("alice", ts - 1) - amount
    b = r2.read("bob", ts - 1) + amount
    r1.write("alice", ts, a)
    if apply_second:
        r2.write("bob", ts, b)

transfer(ts=20, amount=30)
transfer(ts=30, amount=50)

print("1. snapshot reads at different timestamps (sum must always be 200)")
for ts in (10, 20, 25, 30, 99):
    a, b = r1.read("alice", ts), r2.read("bob", ts)
    print(f"  as of ts={ts:2}: alice={a:3} bob={b:3} sum={a + b}")

print("2. reading 'the latest' from each range at different moments mixes snapshots")
r1.write("alice", 40, r1.read("alice", 39) - 20)          # the first half of a transfer is visible ...
a_now = r1.read("alice", 10**9)
b_now = r2.read("bob", 10**9)                               # ... the second half is not yet
print(f"  latest alice={a_now} latest bob={b_now} sum={a_now + b_now}  <- inconsistent")
print("  a snapshot at ts=39 instead:", r1.read("alice", 39) + r2.read("bob", 39))

print("3. why 2PC is needed: ranges that take part in a transaction")
for keys in (["alice"], ["alice", "bob"]):
    parts = {"range-1" if k == "alice" else "range-2" for k in keys}
    print(f"  keys {keys}: {len(parts)} range(s) -> {'one consensus group, no 2PC' if len(parts) == 1 else '2PC across consensus groups'}")
```

```text
1. snapshot reads at different timestamps (sum must always be 200)
  as of ts=10: alice=100 bob=100 sum=200
  as of ts=20: alice= 70 bob=130 sum=200
  as of ts=25: alice= 70 bob=130 sum=200
  as of ts=30: alice= 20 bob=180 sum=200
  as of ts=99: alice= 20 bob=180 sum=200
2. reading 'the latest' from each range at different moments mixes snapshots
  latest alice=0 latest bob=180 sum=180  <- inconsistent
  a snapshot at ts=39 instead: 200
3. why 2PC is needed: ranges that take part in a transaction
  keys ['alice']: 1 range(s) -> one consensus group, no 2PC
  keys ['alice', 'bob']: 2 range(s) -> 2PC across consensus groups
```

### Разбор

- Блок 1: чтение снимка на любой метке даёт сумму 200: на метке 20 уже виден первый перевод целиком (70 и 130), на метке 25 — то же, на 30 — оба. Читатель не блокирует писателей и не видит половину перевода. Так работают долгие аналитические запросы без остановки записи.
- Блок 2: если читать «последнее» из каждого диапазона в разные моменты, можно получить смесь снимков — здесь вторая половина перевода ещё не записана, и сумма 180 вместо 200. Поэтому читатель выбирает одну метку времени и читает все диапазоны на ней: снимок на метке 39 даёт 200.
- Блок 3: транзакция в одном диапазоне идёт через одну группу консенсуса и дешева; транзакция, затрагивающая два диапазона, требует 2PC между группами. Поэтому ключи, которые меняются вместе, стараются класть в один диапазон (родитель и дочерние строки). Из-за репликации групп 2PC не зависает при отказе одной машины, в отличие от наивного варианта из [модуля 10](../10-distributed-transactions/basics.ru.md).
- Но метка фиксации должна отражать реальный порядок. Если брать её с локальных часов, транзакция, начавшаяся после подтверждения другой, может получить меньшую метку и быть упорядочена раньше — это показано в разделе «Проблема меток времени» ниже. Spanner берёт верхнюю границу интервала TrueTime и ждёт, пока она заведомо пройдёт: нарушений порядка 0, цена ожидания `2ε` (в измерениях ниже: 2 мс при `ε` = 1 мс и 14 мс при `ε` = 7 мс). Чем точнее часы, тем дешевле гарантия.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| распределённый SQL (Spanner, CockroachDB) | транзакции и масштаб одновременно | малые данные: одна СУБД проще и быстрее |
| одна СУБД с репликами | данные помещаются, нужна простота | запись не масштабируется на один узел |
| ручное шардирование | полный контроль | нет транзакций между шардами |
| безлидерные хранилища ([модуль 13](../13-dynamo-and-leaderless/basics.ru.md)) | всегда доступная запись | нужны транзакции |
| NoSQL с локальными транзакциями | доступ по ключу | соединения и ограничения целостности |

Сравнение: распределённый SQL берёт задержку записи (консенсус в нескольких зонах плюс ожидание фиксации) в обмен на согласованность в масштабе. Для многих систем достаточно PostgreSQL с репликой ([PostgreSQL](../../../postgresql/overview.ru.md)), а переход на NewSQL оправдан, когда одна запись-узел не справляется или нужна геораспределённость.

## Попробуйте сами

1. Прочитайте снимок на метке 19. Что увидите?
2. Вызовите `transfer(40, 10, apply_second=False)` и проверьте сумму на метке 40. Что это показывает?
3. Почему читающая транзакция не блокирует писателей?

<details>
<summary>Ответы</summary>

1. `100` и `100`: состояние до первого перевода. Снимок «в прошлом» не меняется, пока версии не удалены сборщиком мусора.
2. Сумма 190: половина записей без второй стороны. Атомарность не даёт сам MVCC — её обеспечивает фиксация (2PC или консенсус), которая либо записывает обе стороны с одной меткой, либо ни одну.
3. Он читает версии, зафиксированные не позже его метки, а писатели создают новые версии с большей меткой: чтение и запись работают с разными версиями одних и тех же данных.

</details>

## Итоги

- Распределённый SQL режет таблицы на диапазоны, реплицирует каждый группой консенсуса и объединяет транзакции между диапазонами через 2PC.
- MVCC хранит версии: чтение снимка на метке времени согласовано и не блокирует запись.
- Метки времени из разных часов ломают порядок; Spanner ограничивает ошибку часов и ждёт `2ε` перед ответом.
- Цена распределённого SQL — задержка записи; на малых данных он не нужен.

**Дальше:** до сих пор считалось, что узлы честны и просто падают. Что если узел намеренно лжёт или действует злонамеренно — в модуле [«Византийные отказы»](../15-byzantine-faults/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
