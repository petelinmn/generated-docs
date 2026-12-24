---
title: "Модели согласованности: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Модели согласованности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы репликации](../05-replication-basics/basics.ru.md), [Время и порядок событий](../02-time-and-ordering/basics.ru.md) · **Время:** ~2 ч

Когда данные реплицированы и клиенты работают параллельно, нужно договориться, **что именно может увидеть читатель**. Эти договорённости — **модели согласованности** (consistency models). Они образуют иерархию: чем сильнее модель, тем проще программисту рассуждать, но тем дороже (задержка, недоступность при сбоях). Модуль даёт определения и **проверяет** их на Python 3.14: пишет проверку линеаризуемости полным перебором порядков. Вывод скопирован из запусков.

## О чём этот модуль

Пользователь сменил аватар в профиле и, обновив страницу, видит старый. Данные никуда не пропали: чтение пришло на отстающую копию. Какие гарантии вообще можно дать читателю и сколько они стоят? Это и есть модели согласованности (consistency models): от самой сильной (линеаризуемость, «как будто копия одна») до слабых (согласованность в конечном счёте). Модуль показывает иерархию моделей, проверку историй операций на допустимость и «сеансовые» гарантии — чтение своих записей и монотонные чтения, которых хватает большинству приложений. Сквозной пример — профиль пользователя магазина с аватаром. Опирается на [модуль 05](../05-replication-basics/basics.ru.md) (отстающие копии и чтение с ведомого) и [модуль 02](../02-time-and-ordering/basics.ru.md) (порядок по причинности).

К концу модуля читатель умеет:

- назвать основные модели согласованности и отличить сильные от слабых;
- проверить короткую историю операций на линеаризуемость и последовательную согласованность;
- описать сеансовые гарантии и способы их обеспечить без линеаризуемости;
- объяснить, почему сильные модели дороже по задержке и доступности.

## Линеаризуемость

**Линеаризуемость** (linearizability) — самая сильная привычная модель для одного объекта: система ведёт себя так, будто **существует единственная копия**, а каждая операция происходит мгновенно в некоторый момент между её началом и концом. Формально: есть полный порядок всех операций, который

1. **учитывает реальное время**: если операция *a* закончилась до начала *b*, то *a* раньше *b*;
2. **легален**: чтение возвращает значение последней записи (для регистра).

## Последовательная согласованность

**Последовательная согласованность** (sequential consistency) слабее: нужен общий порядок, сохраняющий лишь **порядок операций каждого процесса**; реальное время не учитывается. Все видят один и тот же порядок, но он может «отставать» от реального времени.

Проверим обе модели на небольших историях (операции `w` — запись значения, `r` — чтение, вернувшее значение; регистр начинается с 0):

```python
from itertools import permutations
from collections import namedtuple

Op = namedtuple("Op", "proc kind value start end")     # kind: "w" (write value) or "r" (read that returned value)

def legal(order):
    """A register that starts at 0: every read must return the last written value."""
    current = 0
    for op in order:
        if op.kind == "w":
            current = op.value
        elif op.value != current:
            return False
    return True

def linearizable(history):
    """Is there a total order that (1) respects real time: a finished before b started => a before b, and (2) is legal?"""
    for order in permutations(history):
        pos = {id(op): i for i, op in enumerate(order)}
        if all(pos[id(a)] < pos[id(b)] for a in history for b in history if a.end < b.start) and legal(order):
            return True
    return False

def sequentially_consistent(history):
    """Is there a total order that keeps each process's own program order (but ignores real time) and is legal?"""
    for order in permutations(history):
        pos = {id(op): i for i, op in enumerate(order)}
        ok = all(pos[id(a)] < pos[id(b)] for a in history for b in history if a.proc == b.proc and a.start < b.start)
        if ok and legal(order):
            return True
    return False
```

```python
# (Op, linearizable, sequentially_consistent from above)
histories = {
  "H1 read sees a completed write      ": [Op("P1","w",1,0,2), Op("P2","r",1,3,4)],
  "H2 stale read after write completed ": [Op("P1","w",1,0,2), Op("P2","r",0,3,4)],
  "H3 new value then old value (2 readers)": [Op("P1","w",1,0,1), Op("P2","r",1,2,3), Op("P3","r",0,4,5)],
  "H4 reader sees writes out of order  ": [Op("P1","w",1,0,1), Op("P1","w",2,2,3), Op("P2","r",2,4,5), Op("P2","r",1,6,7)],
  "H5 read overlaps the write          ": [Op("P1","w",1,0,5), Op("P2","r",0,1,2), Op("P3","r",1,3,4)],
}
print(f"{'history':42} linearizable  sequentially consistent")
for name, h in histories.items():
    print(f"{name:42} {str(linearizable(h)):12}  {sequentially_consistent(h)}")
```

```text
history                                    linearizable  sequentially consistent
H1 read sees a completed write             True          True
H2 stale read after write completed        False         True
H3 new value then old value (2 readers)    False         True
H4 reader sees writes out of order         False         False
H5 read overlaps the write                 True          True
```

- **H1**: чтение, начавшееся после завершения записи, видит её — допустимо везде.
- **H2** — **устаревшее чтение**: запись `1` завершилась в момент 2, а чтение, начавшееся в 3, вернуло 0. Не линеаризуемо (реальное время нарушено), но последовательно согласовано: можно считать, что чтение «случилось раньше» записи.
- **H3** — «новое, затем старое»: P2 увидел `1`, а P3 **после этого** увидел `0`. Не линеаризуемо, но последовательно согласовано.
- **H4**: P1 записал `1`, затем `2`, а P2 прочитал `2`, потом `1`. Нарушен порядок записей одного процесса: **не согласовано** и последовательно.
- **H5**: чтение `0` и чтение `1` во время длинной записи — допустимо: операция «происходит» где-то внутри своего интервала.

## Причинная согласованность

**Причинная согласованность** (causal consistency) требует лишь, чтобы **причинно связанные** операции ([«произошло до»](../02-time-and-ordering/basics.ru.md)) видны были в одном порядке; конкурентные можно видеть в разном. Классический пример: ответ на фотографию не должен быть виден раньше самой фотографии.

```python
class Replica:
    """Applies updates (key, value, deps). With causal=True an update is held back until everything it depends on is applied."""
    def __init__(self, causal):
        self.causal, self.applied, self.store, self.pending, self.log = causal, set(), {}, [], []

    def receive(self, upd):
        uid, key, value, deps = upd
        if self.causal and not set(deps) <= self.applied:
            self.pending.append(upd)                                  # not yet: its cause has not arrived
            return
        self._apply(upd)
        progress = True
        while progress:                                               # maybe held-back updates became deliverable
            progress = False
            for p in list(self.pending):
                if set(p[3]) <= self.applied:
                    self.pending.remove(p); self._apply(p); progress = True

    def _apply(self, upd):
        uid, key, value, deps = upd
        self.applied.add(uid); self.store[key] = value; self.log.append(uid)

    def read(self, key):
        return self.store.get(key, 0)
```

```python
# (Replica from above)
post  = ("post",  "x", "photo uploaded", [])
reply = ("reply", "y", "nice photo!", ["post"])          # the reply was written after its author read the post
for causal in (False, True):
    r = Replica(causal)
    r.receive(reply)                                      # the network delivers the reply FIRST
    seen_y, seen_x = r.read("y"), r.read("x")             # a reader looks now
    r.receive(post)
    print(f"causal delivery={causal!s:5}: reader sees reply={seen_y!r}, photo={seen_x!r}   final={r.read('x')!r}, {r.read('y')!r}")
```

```text
causal delivery=False: reader sees reply='nice photo!', photo=0   final='photo uploaded', 'nice photo!'
causal delivery=True : reader sees reply=0, photo=0   final='photo uploaded', 'nice photo!'
```

Сеть доставила реплике ответ раньше фотографии. Без причинной доставки читатель увидел ответ `'nice photo!'` при отсутствии фото (`0`). С причинной доставкой реплика **удержала** ответ, пока не пришла запись, от которой он зависит; читатель не увидел «ответ без фото». В итоге обе реплики пришли к одному состоянию.

## Итоговая согласованность

**Итоговая согласованность** (eventual consistency): если новые записи прекратятся, все реплики **в конце концов** придут к одному значению. Это очень слабая гарантия: она ничего не говорит о том, что видно в промежутке, и о том, **к какому** значению сойдутся. Сходимость требует правила разрешения конфликтов:

```python
# (converge from above)
for strategy in ("last-arrival", "timestamp (LWW)"):
    diverged = 0
    for seed in range(1000):
        s = converge("last-arrival" if strategy == "last-arrival" else "lww", seed)
        diverged += len(set(s)) > 1
    print(f"{strategy:16}: replicas disagree after all messages arrived in {diverged} of 1000 runs")
```

```text
last-arrival    : replicas disagree after all messages arrived in 779 of 1000 runs
timestamp (LWW) : replicas disagree after all messages arrived in 0 of 1000 runs
```

Если реплики просто применяют последнюю пришедшую запись, то при разном порядке доставки они **расходятся** в 779 из 1000 прогонов — навсегда. Правило «последняя по метке времени выигрывает» (LWW) делает результат не зависящим от порядка: 0 расхождений. Но LWW может [потерять запись](../02-time-and-ordering/basics.ru.md); сходимость без потерь дают [CRDT](../11-crdt/overview.ru.md).

## Что запомнить

- Линеаризуемость: «одна копия» с учётом реального времени; последовательная — только порядок процессов.
- Причинная: причинно связанное видно в одном порядке.
- Итоговая: сойдутся, но когда и к чему — определяет правило слияния.
- Чем слабее модель, тем выше доступность и скорость, но сложнее прикладная логика.

## Аналогия: несколько газетных киосков

Газета выходит в главной типографии, и киоски получают её с разной задержкой. Строгая модель — запрет продавать вчерашний номер, пока типография не подтвердила, что нового нет: надёжно, но киоск иногда закрыт. Слабая модель — продавать, что есть: быстро, но читатель, купивший свежий номер утром, вечером может увидеть в другом киоске вчерашний. Сеансовая гарантия — читатель носит с собой номер последнего купленного выпуска, и киоск обязан продать не старее.

```mermaid
flowchart TD
    L[linearizability] --> SC[sequential consistency]
    SC --> CC[causal consistency]
    CC --> SG[session guarantees: read-your-writes, monotonic reads]
    SG --> EV[eventual consistency]
```

## Сценарий: аватар и отстающая копия

`Store` имитирует ведущего и ведомого с отставанием в одну запись. Функция `run` проводит один и тот же сеанс — запись аватара, чтение, ещё одна запись, чтение, синхронизация — при трёх политиках чтения: с любой копии, с ведущего всегда и «по токену версии» (сеанс помнит максимальную версию, которую записал или прочитал, и обращается к ведущему, если ведомый от неё отстал). Скрипт `session.py` использует только стандартную библиотеку (Python 3.13):

```python
class Replica:
    def __init__(self, name):
        self.name, self.version, self.value = name, 0, "empty"
    def apply(self, version, value):
        if version > self.version:
            self.version, self.value = version, value

class Store:
    """The leader accepts writes; the follower receives them after `lag` more writes (replication lag)."""
    def __init__(self, lag=1):
        self.leader, self.follower, self.lag = Replica("leader"), Replica("follower"), lag
        self.history, self.version = [], 0
    def write(self, value):
        self.version += 1
        self.history.append((self.version, value))
        self.leader.apply(self.version, value)
        if len(self.history) > self.lag:                  # the follower is `lag` writes behind
            self.follower.apply(*self.history[-1 - self.lag])
        return self.version
    def sync(self):
        self.follower.apply(*self.history[-1])

def run(policy):
    store = Store(lag=1)
    last_written = 0       # the version this session wrote
    last_seen = 0          # the highest version this session has read
    out = []
    def read():
        nonlocal last_seen
        replica = store.follower
        if policy == "sticky-leader":
            replica = store.leader                         # always read the leader
        elif policy == "version-token" and replica.version < max(last_written, last_seen):
            replica = store.leader                         # follower is behind what this session knows
        last_seen = max(last_seen, replica.version)
        return replica.name, replica.version, replica.value
    last_written = store.write("avatar=1")
    out.append(("after own write", read()))
    last_written = store.write("avatar=2")
    out.append(("after 2nd write", read()))
    store.sync()
    out.append(("after sync", read()))
    return out

for policy in ("any-replica", "version-token", "sticky-leader"):
    print(policy)
    for step, (name, version, value) in run(policy):
        print(f"  {step:16} read from {name:8} -> v{version} {value}")

# monotonic reads: two reads in a row going to different replicas
store = Store(lag=1)
store.write("a"); store.write("b")
first = store.leader.value                                  # a request routed to the leader sees "b"
second = store.follower.value                               # the next one routed to the follower sees "a"
print("monotonic reads violated:", first, "then", second)
```

```text
any-replica
  after own write  read from follower -> v0 empty
  after 2nd write  read from follower -> v1 avatar=1
  after sync       read from follower -> v2 avatar=2
version-token
  after own write  read from leader   -> v1 avatar=1
  after 2nd write  read from leader   -> v2 avatar=2
  after sync       read from follower -> v2 avatar=2
sticky-leader
  after own write  read from leader   -> v1 avatar=1
  after 2nd write  read from leader   -> v2 avatar=2
  after sync       read from leader   -> v2 avatar=2
monotonic reads violated: b then a
```

### Разбор

- `any-replica`: сразу после записи чтение с ведомого возвращает `v0 empty` — пользователь не видит собственного аватара. После второй записи он видит первый (`v1`), а не второй. Только после синхронизации появляется `v2`. Система не потеряла данных, но нарушила гарантию «чтение своих записей» (read-your-writes).
- `version-token`: сеанс запоминает версию, которую записал, и если ведомый отстал, читает с ведущего: обе записи видны сразу, а после синхронизации чтение возвращается на ведомого. Нагрузка на ведущего растёт только в короткие окна после записи. Это сеансовая гарантия: она относится к одному пользователю и обходится без дорогой линеаризуемости для всех.
- `sticky-leader` даёт тот же результат ценой того, что все чтения идут к ведущему: ведомые не разгружают его. Выбор между политиками — это выбор между простотой и нагрузкой на ведущего.
- Последняя строка — нарушение монотонных чтений: первое чтение попало на ведущего и вернуло `b`, следующее — на ведомого и вернуло `a`: пользователь видит, как время идёт назад. Лечится привязкой сеанса к одной копии или тем же токеном версии. Формальные модели из раздела ниже (линеаризуемость, последовательная согласованность, причинная) задают, какие истории допустимы; сеансовые гарантии — практичный минимум поверх слабой модели.

## Когда что использовать

| Модель | Гарантия | Цена | Когда |
|---|---|---|---|
| линеаризуемость | одна копия в реальном времени | задержка, недоступность при разрыве | блокировки, уникальность, балансы |
| последовательная | общий порядок, без реального времени | высокая | редко нужна отдельно |
| причинная | причины видны раньше следствий | метки зависимостей | комментарии, ленты |
| сеансовые гарантии | свои записи, монотонность | токен версии | профили, корзины |
| согласованность в конечном счёте | копии когда-нибудь сойдутся | минимальная | счётчики просмотров, кэши |

Сравнение: сильная модель — как транзакция с блокировкой, слабая — как кэш с временем жизни. Цена сильной описана теоремой CAP ([модуль 07](../07-cap-and-pacelc/basics.ru.md)): при разрыве сети нельзя одновременно сохранить линеаризуемость и доступность. Сеансовые гарантии — удобный компромисс: пользователь не замечает слабости модели.

## Попробуйте сами

1. Поставьте `lag=0`. Что вернёт чтение сразу после записи у ведомого?
2. Сделайте три записи при `lag=2`. Какую версию увидит ведомый?
3. Нарушает ли `sticky-leader` монотонность чтений?

<details>
<summary>Ответы</summary>

1. Версию 1: нулевое отставание означает синхронную репликацию, и все сеансовые гарантии выполняются сами, но запись становится медленнее.
2. Версию 1 (`a`): ведомый отстаёт на две записи, поэтому окно устаревания растёт вместе с отставанием.
3. Нет: единственная копия отвечает последовательно, версии не уменьшаются; цена — вся нагрузка на ведущего и недоступность чтения при его отказе.

</details>

## Итоги

- Модель согласованности определяет, какие значения читатель вправе увидеть.
- Линеаризуемость — «как будто одна копия» в реальном времени; слабее — последовательная, причинная, в конечном счёте.
- Сеансовые гарантии (чтение своих записей, монотонные чтения) дёшевы и закрывают большую часть потребностей приложений.
- Чем сильнее модель, тем выше задержка и ниже доступность при сбоях сети.

**Дальше:** почему нельзя иметь сильную согласованность и доступность одновременно при разрыве сети — точная формулировка в модуле [«CAP и PACELC»](../07-cap-and-pacelc/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, TOPLAS 1990
- Lamport. How to Make a Multiprocessor Computer That Correctly Executes Multiprocess Programs, 1979
- Terry et al. Session Guarantees for Weakly Consistent Replicated Data, PDIS 1994
- Vogels. Eventually Consistent, CACM 2009
- Jepsen: Consistency Models (jepsen.io/consistency)
- Bailis et al. Highly Available Transactions: Virtues and Limitations, VLDB 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
