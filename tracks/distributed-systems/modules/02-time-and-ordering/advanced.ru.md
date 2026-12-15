---
title: "Время и порядок событий: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Время и порядок событий: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Гибридные логические часы

Часы Лэмпорта и векторные часы не связаны со временем «на стене»: по ним нельзя спросить «что было час назад». Физические часы связаны, но ненадёжны. **Гибридные логические часы** (hybrid logical clock, HLC) хранят пару `(wall, counter)`: `wall` — максимум из физического времени и виденных меток, `counter` разбивает ничьи. Метка остаётся близкой к физическому времени и **никогда не идёт назад**.

```python
class HLC:
    """Hybrid logical clock: (wall, counter). Stays close to physical time but never goes backwards."""
    def __init__(self, physical):
        self.physical, self.wall, self.counter = physical, 0, 0     # physical() returns milliseconds
    def now(self):                                                   # a local or send event
        pt = self.physical()
        if pt > self.wall:
            self.wall, self.counter = pt, 0
        else:
            self.counter += 1
        return (self.wall, self.counter)
    def receive(self, remote):
        pt, (rw, rc) = self.physical(), remote
        new_wall = max(self.wall, rw, pt)
        if new_wall == self.wall == rw:
            self.counter = max(self.counter, rc) + 1
        elif new_wall == self.wall:
            self.counter += 1
        elif new_wall == rw:
            self.counter = rc + 1
        else:
            self.counter = 0
        self.wall = new_wall
        return (self.wall, self.counter)
```

```python
# (HLC from above)
clock = {"t": 1000}
h = HLC(lambda: clock["t"])
print("t=1000:", h.now(), h.now())                 # two events in the same millisecond: counter breaks the tie
clock["t"] = 1005
print("t=1005:", h.now())
clock["t"] = 990                                   # the physical clock is stepped BACK (NTP correction)
print("t= 990:", h.now(), " <- still increasing")
other = HLC(lambda: 2000)                          # another node whose clock is far ahead
msg = other.now()
print("received from the fast node:", h.receive(msg))
clock["t"] = 1010
print("t=1010:", h.now(), " <- stays ahead of the message")
```

```text
t=1000: (1000, 0) (1000, 1)
t=1005: (1005, 0)
t= 990: (1005, 1)  <- still increasing
received from the fast node: (2000, 1)
t=1010: (2000, 2)  <- stays ahead of the message
```

Две записи в одну миллисекунду различаются счётчиком: `(1000, 0)` и `(1000, 1)`. Когда физические часы шагнули **назад** (990), метка не уменьшилась: `(1005, 1)`. При получении сообщения от узла с часами, ушедшими вперёд (2000), HLC подтянулся к ним — `(2000, 1)` — и следующая локальная метка `(2000, 2)` осталась больше, хотя физическое время 1010 меньше. Так работают CockroachDB и другие системы (⚠️ по литературе).

## Сравнение часов

| Часы | Метка | Что гарантируют | Чего нет | Размер |
|---|---|---|---|---|
| физические | время | близость к реальному | порядок между машинами | 1 число |
| Лэмпорта | число | `a → b ⇒ L(a) < L(b)` | распознавание конкурентности | 1 число |
| векторные | вектор по процессам | `a → b ⇔ V(a) < V(b)` | связь со временем | n чисел |
| гибридные (HLC) | `(wall, counter)` | причинность + близость к физическому | распознавание конкурентности | 2 числа |

## Где это применяется

- **Конфликты версий.** Системы без лидера хранят векторные часы (или «версионные векторы»), чтобы увидеть конкурентные записи ([модуль 13](../13-dynamo-and-leaderless/overview.ru.md), [модуль 11](../11-crdt/overview.ru.md)).
- **LWW.** Если конфликты решаются меткой времени, нужен HLC или ограниченная погрешность часов (TrueTime в [Spanner](../14-spanner-and-newsql/overview.ru.md); см. также [ожидание фиксации](../../../databases-internals/modules/13-distributed-transactions/advanced.ru.md)).
- **Упорядочение сообщений.** Причинная доставка опирается на векторные часы ([модуль 06](../06-consistency-models/overview.ru.md)).
- **Журналы и трассировка.** Порядок событий на разных машинах восстанавливают по причинным связям, а не по меткам времени.

## Чек-лист

- Не сравнивайте метки физических часов разных машин, если от порядка зависит корректность.
- Если нужен «последний победитель», знайте, что он выбирается произвольно среди конкурентных записей.
- Для обнаружения конфликтов используйте векторные часы, для упорядочивания по времени — HLC.
- Часы могут шагнуть назад: используйте монотонные источники времени для измерения интервалов.
- Размер вектора растёт с числом процессов; ограничивайте или сжимайте его.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
