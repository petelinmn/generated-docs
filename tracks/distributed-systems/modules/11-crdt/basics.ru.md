---
title: "CRDT и разрешение конфликтов: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# CRDT и разрешение конфликтов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Время и порядок событий](../02-time-and-ordering/basics.ru.md) · **Время:** ~3 ч

Если реплики принимают записи **независимо** (без лидера или в нескольких датацентрах), они неизбежно получат **конкурентные** изменения. Их нужно слить так, чтобы все реплики пришли к одному состоянию. **CRDT** (conflict-free replicated data type) — структура данных, в которую это слияние встроено. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## Счётчик, который не теряет приращения

Обычное число слить нельзя: если обе реплики прибавили к нему, `max` потеряет приращение, а сложение посчитает общее прошлое дважды. **G-Counter** (grow-only counter) хранит отдельный слот на каждую реплику.

```python
class GCounter:
    def __init__(self, me):
        self.me, self.counts = me, {}
    def inc(self, n=1):
        self.counts[self.me] = self.counts.get(self.me, 0) + n       # a replica only grows its own slot
    def merge(self, other):
        for k, v in other.counts.items():
            self.counts[k] = max(self.counts.get(k, 0), v)           # max: repeating a merge changes nothing
    def value(self):
        return sum(self.counts.values())

a, b = GCounter("a"), GCounter("b")
a.inc(); a.inc(); b.inc()                                            # concurrent increments
a.merge(b); b.merge(a); a.merge(b)                                   # repeated merge on purpose
print(a.value(), b.value(), sorted(a.counts.items()))
```

```text
3 3 [('a', 2), ('b', 1)]
```

Обе реплики видят 3, хотя слияние выполнялось повторно: максимум по слоту не меняется от повтора.

## Last-writer-wins и его цена

**LWW-регистр** (last-writer-wins) хранит значение с меткой времени и оставляет значение с большей меткой. Идентификатор реплики разрывает ничьи, чтобы все выбрали одно и то же.

```python
def lww(x, y):
    """Last-writer-wins register: (timestamp, replica, value); the replica id breaks ties."""
    return max(x, y)

first = (105, "a", "cart: book")        # replica a has a clock that runs ahead
second = (101, "b", "cart: book, pen")  # written LATER in real time, on a slower clock
print(lww(first, second)[2])
print(lww(second, first)[2])
```

```text
cart: book
cart: book
```

Реплики сошлись — но на **старом** значении: у реплики `a` часы спешат, и запись `b`, сделанная позже, пропала без ошибки. Про часы см. [время и порядок](../02-time-and-ordering/basics.ru.md).

## Множество с удалением: OR-Set

С множеством сложнее: что сильнее, конкурентные «добавить» и «удалить»? **OR-Set** (observed-remove set) отвечает: удаление действует только на те добавления, которые реплика **видела**. Каждое добавление получает уникальный тег.

```python
class ORSet:
    """Observed-remove set: every add gets a unique tag; remove deletes only the tags it has seen."""
    def __init__(self, me):
        self.me, self.n, self.adds, self.removed = me, 0, set(), set()
    def add(self, x):
        self.n += 1
        self.adds.add((x, f"{self.me}{self.n}"))
    def remove(self, x):
        self.removed |= {t for e, t in self.adds if e == x}
    def merge(self, o):
        self.adds |= o.adds
        self.removed |= o.removed
    def value(self):
        return sorted({e for e, t in self.adds if t not in self.removed})

a, b = ORSet("a"), ORSet("b")
a.add("milk"); b.merge(a)
a.remove("milk")                 # a removes what it has seen
b.add("milk")                    # b adds again concurrently
a.merge(b); b.merge(a)
print("concurrent add vs remove:", a.value(), b.value())
a.remove("milk"); b.merge(a)
print("after a remove that saw both tags:", a.value(), b.value())
print("metadata kept:", len(a.adds), "add tags,", len(a.removed), "tombstones, value size", len(a.value()))
```

```text
concurrent add vs remove: ['milk'] ['milk']
after a remove that saw both tags: [] []
metadata kept: 2 add tags, 2 tombstones, value size 0
```

Конкурентное добавление пережило удаление (семантика add-wins). Обратите внимание на последнюю строку: значение пустое, а теги и надгробия (tombstones) остались.

## Что запомнить

- Конфликт — это конкурентные записи: ни одна не видела другую.
- Сходимость даёт слияние: коммутативное, ассоциативное, идемпотентное.
- G-Counter хранит по слоту на реплику и берёт максимум; PN-Counter — два таких счётчика.
- LWW прост, но отбрасывает записи и зависит от часов.
- OR-Set удаляет только увиденные добавления: конкурентное добавление побеждает.
- Сходимость не защищает инварианты вроде «остаток не меньше нуля».

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
