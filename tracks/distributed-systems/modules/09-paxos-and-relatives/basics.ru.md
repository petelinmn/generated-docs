---
title: "Paxos и родственные протоколы: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Paxos и родственные протоколы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Консенсус и Raft](../08-consensus-and-raft/basics.ru.md) · **Время:** ~3 ч

**Paxos** (Лэмпорт) — первый практичный алгоритм консенсуса и основа множества систем (Chubby, Spanner, Cassandra для легковесных транзакций — ⚠️ по литературе). Он славится сложностью понимания, хотя ядро — две простые фазы. Модуль реализует **однозначный Paxos** (single-decree: выбрать **одно** значение) на Python 3.14 и проверяет его безопасность 3000 случайными расписаниями с потерями сообщений. Вывод скопирован из запусков.

## О чём этот модуль

Два администратора одновременно хотят выбрать цвет баннера магазина: один предлагает синий, другой зелёный. Узлы-хранители должны выбрать ровно одно значение, и выбранное однажды больше не должно меняться, даже если предложившие упали или опоздали. Это задача одного решения (single-decree consensus), а алгоритм Paxos решает её двумя фазами. Модуль показывает роли, правило «принять уже принятое значение» как суть безопасности и три сценария: без конкуренции, с опоздавшим предложением и с соревнованием двух предлагающих. Сквозной пример — выбор значения для общего параметра. Опирается на [модуль 08](../08-consensus-and-raft/basics.ru.md) (консенсус, большинство, эпохи): Raft можно считать Paxos с готовой схемой для журнала.

К концу модуля читатель умеет:

- назвать роли Paxos и описать две фазы;
- объяснить правило выбора значения во второй фазе и почему оно обеспечивает безопасность;
- проследить конкуренцию предлагающих и объяснить, почему нужен повтор с большим номером;
- связать Paxos с Raft и многозначным (multi-) вариантом.

## Роли и две фазы

- **Предлагающий** (proposer) хочет, чтобы выбрали его значение.
- **Принимающие** (acceptors) хранят состояние; значение **выбрано**, когда его приняло большинство принимающих.
- Обучающиеся (learners) узнают результат (в коде — проверка `chosen_values`).

У каждого предложения — **уникальный номер** `n` (больший номер побеждает).

**Фаза 1 (prepare).** Предлагающий шлёт `prepare(n)`. Принимающий, если `n` больше всего, что он обещал ранее, **обещает** не принимать предложения с меньшими номерами и возвращает **то, что уже принял** (номер и значение).

**Фаза 2 (accept).** Если ответило большинство, предлагающий выбирает значение: **если среди ответов есть уже принятое значение — берёт значение с наибольшим номером**, иначе своё. Шлёт `accept(n, v)`; принимающий принимает, если не давал обещания для большего номера. Значение выбрано, когда принято большинством.

Правило «взять уже принятое значение» — суть безопасности Paxos: **выбранное значение никогда не меняется**.

```python
import random

class Acceptor:
    def __init__(self): self.promised, self.accepted_n, self.accepted_v = 0, 0, None
    def prepare(self, n):                                           # phase 1b
        if n > self.promised:
            self.promised = n
            return ("promise", self.accepted_n, self.accepted_v)    # tells the proposer what it has already accepted
        return None
    def accept(self, n, v):                                         # phase 2b
        if n >= self.promised:
            self.promised, self.accepted_n, self.accepted_v = n, n, v
            return True
        return False

class Proposer:
    def __init__(self, pid, value, n_proposers):
        self.pid, self.value, self.step_n, self.k = pid, value, n_proposers, pid
        self.phase, self.n, self.v, self.decided = 1, pid, None, None
    def next_round(self):
        self.n += self.step_n                                       # proposal numbers are unique: pid + k * n_proposers
        self.phase = 1

    def step(self, acceptors, rng, reach=1.0):
        quorum = len(acceptors) // 2 + 1
        ok = [a for a in acceptors if rng.random() < reach]         # the acceptors this message exchange reaches
        if self.phase == 1:
            promises = [r for r in (a.prepare(self.n) for a in ok) if r]
            if len(promises) >= quorum:
                best = max(promises, key=lambda r: r[1])            # the value with the highest accepted proposal number...
                self.v = best[2] if best[1] > 0 else self.value     # ...MUST be adopted; only otherwise use our own
                self.phase = 2
            else:
                self.next_round()
        else:
            acks = sum(a.accept(self.n, self.v) for a in ok)
            if acks >= quorum: self.decided = (self.n, self.v)
            else: self.next_round()

def chosen_values(acceptors):
    """A value is chosen when a majority of acceptors have accepted the same proposal number."""
    quorum, by_n = len(acceptors) // 2 + 1, {}
    for a in acceptors:
        if a.accepted_n: by_n.setdefault(a.accepted_n, []).append(a.accepted_v)
    return {vs[0] for n, vs in by_n.items() if len(vs) >= quorum}
```

```python
# (Acceptor, Proposer, chosen_values from above)
rng = random.Random(0)
acc = [Acceptor() for _ in range(5)]
p1 = Proposer(1, "A", 2)
while not p1.decided: p1.step(acc, rng)
print("proposer 1 proposes 'A' ->", "decided", p1.decided, "| acceptors hold:", [(a.accepted_n, a.accepted_v) for a in acc])
p2 = Proposer(2, "B", 2)                                            # a later proposer wants 'B'
while not p2.decided: p2.step(acc, rng)
print("proposer 2 proposes 'B' ->", "decided", p2.decided, "  (it had to adopt the chosen value)")
print("values chosen overall:", chosen_values(acc))
```

```text
proposer 1 proposes 'A' -> decided (1, 'A') | acceptors hold: [(1, 'A'), (1, 'A'), (1, 'A'), (1, 'A'), (1, 'A')]
proposer 2 proposes 'B' -> decided (2, 'A')   (it had to adopt the chosen value)
values chosen overall: {'A'}
```

Первый предлагающий выбрал `'A'`: все пять принимающих хранят `(1, 'A')`. Второй предлагающий хотел `'B'`, но в фазе 1 узнал, что `'A'` уже принято, и **принял именно его** (`decided (2, 'A')`). Итог: выбрано единственное значение `{'A'}`.

## Сколько принимающих нужно

```python
# (Acceptor, Proposer from above)
class Dead(Acceptor):
    def prepare(self, n): return None
    def accept(self, n, v): return False

for alive in (5, 4, 3, 2):
    group = [Acceptor() for _ in range(alive)] + [Dead() for _ in range(5 - alive)]
    q = Proposer(1, "A", 1)
    for _ in range(30):
        if not q.decided: q.step(group, random.Random(1))
    print(f"{alive} of 5 acceptors alive: decided = {q.decided}")
```

```text
5 of 5 acceptors alive: decided = (1, 'A')
4 of 5 acceptors alive: decided = (1, 'A')
3 of 5 acceptors alive: decided = (1, 'A')
2 of 5 acceptors alive: decided = None
```

При 5, 4 и 3 живых из 5 решение принято, при **2 живых — нет**: большинство (3 из 5) недоступно. Paxos переживает отказ **меньшинства**, как и Raft.

## Что запомнить

- Paxos: две фазы, уникальные номера предложений, большинство принимающих.
- Безопасность: в фазе 2 нужно взять значение с наибольшим номером из ответов фазы 1.
- Выбор значения не зависит от того, кто его предложил и когда.
- Нужно большинство живых принимающих.

## Аналогия: голосование с номерами заявок

Организатор собирает заявки, у каждой уникальный номер, чем больше, тем свежее. Прежде чем предложить своё, он спрашивает у хранителей: «обещаете не принимать заявки с номером меньше моего? И что вы уже приняли?» Если хоть кто-то уже принял значение, организатор обязан предлагать именно его, самое свежее из принятых: возможно, оно уже набрало большинство, и менять нельзя. Если никто ничего не принимал, он предлагает своё. Так любые две попытки приводят к одному значению.

```mermaid
sequenceDiagram
    participant P as Proposer
    participant A as Acceptors (3)
    P->>A: prepare(n)
    A-->>P: promise + already accepted (n, v)
    Note over P: pick v of the highest accepted n, else own
    P->>A: accept(n, v)
    A-->>P: accepted (majority = chosen)
```

## Сценарий: четыре сценария выбора значения

`Acceptor` хранит три числа: обещанный номер, номер и значение принятого. `phase1` рассылает `prepare(n)` и собирает обещания, `choose_value` применяет правило безопасности (взять значение с наибольшим принятым номером, иначе своё), `phase2` рассылает `accept(n, v)`. Значение выбрано, когда его приняли большинство хранителей из трёх. Сценарии идут по порядку, а перемежение сообщений задано вручную, чтобы вывод был воспроизводим. Скрипт `paxos.py` использует только стандартную библиотеку (Python 3.13):

```python
class Acceptor:
    def __init__(self, name):
        self.name, self.promised, self.acc_n, self.acc_v = name, 0, 0, None
    def prepare(self, n):
        if n > self.promised:
            self.promised = n
            return ("promise", self.acc_n, self.acc_v)
        return None
    def accept(self, n, v):
        if n >= self.promised:
            self.promised, self.acc_n, self.acc_v = n, n, v
            return True
        return False

def phase1(n, acceptors):
    replies = [(a, a.prepare(n)) for a in acceptors]
    return [(a, r) for a, r in replies if r]

def choose_value(promises, own):
    """Safety rule: adopt the value with the highest accepted number, otherwise use your own."""
    accepted = [(r[1], r[2]) for _, r in promises if r[2] is not None]
    return max(accepted)[1] if accepted else own

def phase2(n, v, promises):
    return sum(a.accept(n, v) for a, _ in promises)

def chosen(acceptors):
    values = [a.acc_v for a in acceptors if a.acc_v is not None]
    return [v for v in set(values) if values.count(v) >= len(acceptors) // 2 + 1]

def fresh():
    return [Acceptor(c) for c in "XYZ"]

print("1. one proposer, no competition")
acc = fresh()
p = phase1(1, acc)
v = choose_value(p, "blue")
print("  prepare(1) promises:", len(p), "| accept(1, %s) accepted by:" % v, phase2(1, v, p), "| chosen:", chosen(acc))

print("2. a second proposer arrives AFTER the value was chosen")
p2 = phase1(2, acc)
v2 = choose_value(p2, "green")
print("  B wanted green, adopts:", v2, "| accepted by:", phase2(2, v2, p2), "| chosen:", chosen(acc))

print("3. duelling proposers: B's prepare lands between A's phases")
acc = fresh()
pa = phase1(1, acc)
pb = phase1(2, acc)                                  # B overtakes: acceptors now promise 2
print("  A accept(1, blue) accepted by:", phase2(1, choose_value(pa, "blue"), pa), "-> A must retry with a higher number")
vb = choose_value(pb, "green")
print("  B accept(2, %s) accepted by:" % vb, phase2(2, vb, pb), "| chosen:", chosen(acc))

print("4. A's accept reached only X before A crashed; B talks to Y and Z only")
acc = fresh()
pa = phase1(1, acc)
acc[0].accept(1, "blue")                             # blue is accepted by 1 of 3: not chosen
pb = phase1(2, acc[1:])
vb = choose_value(pb, "green")
print("  B sees accepted values:", [r[2] for _, r in pb], "-> proposes", vb, "| accepted by:", phase2(2, vb, pb))
print("  chosen now:", chosen(acc), "| X still holds", (acc[0].acc_n, acc[0].acc_v))
pc = phase1(3, acc[:2])                              # a later proposer asks X and Y
print("  a later proposer sees:", [(r[1], r[2]) for _, r in pc], "-> must adopt", choose_value(pc, "red"))
```

```text
1. one proposer, no competition
  prepare(1) promises: 3 | accept(1, blue) accepted by: 3 | chosen: ['blue']
2. a second proposer arrives AFTER the value was chosen
  B wanted green, adopts: blue | accepted by: 3 | chosen: ['blue']
3. duelling proposers: B's prepare lands between A's phases
  A accept(1, blue) accepted by: 0 -> A must retry with a higher number
  B accept(2, green) accepted by: 3 | chosen: ['green']
4. A's accept reached only X before A crashed; B talks to Y and Z only
  B sees accepted values: [None, None] -> proposes green | accepted by: 2
  chosen now: ['green'] | X still holds (1, 'blue')
  a later proposer sees: [(1, 'blue'), (2, 'green')] -> must adopt green
```

### Разбор

- Сценарий 1: один предлагающий, три обещания, три принятия, выбран `blue`. Это «счастливый путь» с двумя обменами сообщениями.
- Сценарий 2: `B` пришёл позже и хотел `green`, но хранители в ответе на `prepare(2)` сообщили, что уже приняли `blue`. По правилу `B` обязан предложить `blue` и сам помогает довести его до конца: выбранное значение не меняется, сколько бы предлагающих ни пришло. В этом и состоит безопасность.
- Сценарий 3: `prepare(2)` от `B` вклинился между фазами `A`, и хранители пообещали номер 2. Когда `A` отправил `accept(1, blue)`, все отказали (`accepted by: 0`): `A` должен повторить с большим номером. `B` довёл `green` до принятия. Если бы `A` и `B` продолжали перебивать друг друга, ни одно значение не было бы выбрано: это живая блокировка (livelock). Поэтому практичные реализации выбирают одного лидера-предлагающего, и это ведёт к Multi-Paxos и Raft.
- Сценарий 4 самый тонкий: `blue` принят только одним хранителем и поэтому не выбран. `B`, достучавшись до двух других, ничего не увидел и предложил `green`, получил большинство — выбран `green`. Хранитель `X` всё ещё держит `(1, blue)`, но следующий предлагающий, спросив `X` и `Y`, видит `(1, blue)` и `(2, green)` и берёт значение с наибольшим номером — `green`. Принятое меньшинством значение может исчезнуть, выбранное большинством — нет.

## Когда что использовать

| Алгоритм | Особенность | Когда |
|---|---|---|
| Paxos (single-decree) | выбор одного значения | объяснение, строительный блок |
| Multi-Paxos | последовательность значений с лидером | журнал, база данных |
| Raft | то же, но с понятной схемой лидера и журнала | реализации, обучение |
| Zab (ZooKeeper) | порядок широковещательных сообщений | координация |
| EPaxos | без лидера, быстрые пути | много регионов, редкие конфликты |

Сравнение: Paxos — доказательство, что выбор значения возможен, а Raft — инженерный рецепт для журнала. Если нужно использовать консенсус, берут готовую реализацию (etcd, Consul, ZooKeeper), а не пишут Paxos самостоятельно: ошибки в углах (смена состава, повторные запуски) делают самодельные версии опасными.

## Попробуйте сами

1. В сценарии 3 повторите `A` с номером 3. Какое значение выберут?
2. Что произойдёт, если два предлагающих используют одинаковый номер 2?
3. Почему номера предложений должны быть уникальными?

<details>
<summary>Ответы</summary>

1. `green`: фаза 1 с номером 3 покажет принятое `(2, green)`, `A` обязан его принять, а не `blue`. Результат тот же, что у `B`.
2. Второй `prepare(2)` получит ноль обещаний: условие `n > promised` ложно. Одинаковый номер не даёт двум предлагающим идти параллельно, поэтому номер строят из `(счётчик, идентификатор предлагающего)`.
3. Иначе два разных значения с одним номером могли бы получить большинства на разных множествах хранителей, и правило «взять значение с наибольшим номером» перестало бы однозначно определять выбор.

</details>

## Итоги

- Paxos выбирает одно значение двумя фазами: подготовка (обещание и сведения о принятом) и принятие.
- Значение выбрано, когда его приняло большинство; выбранное не меняется.
- Предлагающий обязан взять принятое значение с наибольшим номером: в этом безопасность.
- Конкурирующие предлагающие могут блокировать друг друга; помогает единственный лидер (Multi-Paxos, Raft).

**Дальше:** консенсус нужен и когда операция затрагивает данные нескольких узлов сразу: как атомарно зафиксировать изменение в нескольких хранилищах — в модуле [«Распределённые транзакции»](../10-distributed-transactions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
