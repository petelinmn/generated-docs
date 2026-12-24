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
updated: 2026-12-24
---

# CRDT и разрешение конфликтов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Модели согласованности](../06-consistency-models/basics.ru.md), [Время и порядок событий](../02-time-and-ordering/basics.ru.md) · **Время:** ~3 ч

Если реплики принимают записи **независимо** (без лидера или в нескольких датацентрах), они неизбежно получат **конкурентные** изменения. Их нужно слить так, чтобы все реплики пришли к одному состоянию. **CRDT** (conflict-free replicated data type) — структура данных, в которую это слияние встроено. Вывод скопирован из запуска на Python 3.14. Блоки кода выполняются по порядку в одном файле: следующий использует определения предыдущих.

## О чём этот модуль

В [модуле 02](../02-time-and-ordering/basics.ru.md) корзина на двух устройствах потеряла бы товар при политике «последняя запись побеждает», а векторные часы только обнаруживали конфликт, оставляя слияние программе. CRDT (conflict-free replicated data type) — структура данных, у которой слияние устроено так, что любые копии независимо от порядка и числа обменов сходятся к одному состоянию без координации. Модуль показывает такое слияние на корзине (множество с удалением) и на счётчике лайков, объясняет три свойства слияния и цену: служебные метки, которые накапливаются. Сквозной пример — корзина на трёх устройствах без связи. Опирается на [модуль 02](../02-time-and-ordering/basics.ru.md) (одновременные правки) и [модуль 06](../06-consistency-models/basics.ru.md) (согласованность в конечном счёте); множества и словари — из [трека Python](../../../python/modules/08-comprehensions-and-functional/basics.ru.md).

К концу модуля читатель умеет:

- назвать три свойства слияния: коммутативность, ассоциативность и идемпотентность;
- собрать счётчик (G-Counter, PN-Counter) и множество с удалением (OR-Set);
- объяснить семантику «добавление побеждает» и её последствия;
- назвать цену CRDT: метаданные и ограничения на операции.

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

## Аналогия: общая тетрадь, куда только дописывают

Три человека ведут список покупок в тетрадях и иногда сверяются. Если каждый только дописывает строки «добавлено: молоко (моя метка 7)» и «вычеркнуто: метка 7», то объединение тетрадей — это просто объединение строк: порядок сверки не важен, повторная сверка ничего не меняет, а вычеркнуть можно только то, что видел сам. Если кто-то вычеркнул молоко, а другой одновременно записал новую пачку с новой меткой, в итоге молоко останется: вычёркивание не видело эту метку.

```mermaid
flowchart LR
    P[phone] -->|merge| S[server]
    L[laptop] -->|merge| S
    T[tablet] -->|merge| S
    S -->|same state in any order| R[book, ink]
```

## Сценарий: корзина на трёх устройствах

`ORSet` хранит добавления с уникальными метками (`p1`, `l1`, ...) и множество удалённых меток; удаление касается только тех меток, которые реплика видела. `PNCounter` — два растущих счётчика (прибавления и убавления). Телефон добавляет книгу и ручку, ноутбук — книгу и чернила, планшет получает данные телефона и убирает ручку. Затем проверяются порядок слияния (все шесть перестановок), повторное слияние, конфликт добавления и удаления и счётчик с убавлением. Скрипт `crdt.py` использует только стандартную библиотеку (Python 3.13):

```python
from itertools import permutations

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
    def copy(self):
        c = ORSet(self.me)
        c.n, c.adds, c.removed = self.n, set(self.adds), set(self.removed)
        return c

class PNCounter:
    """Counter that supports decrements: two grow-only maps, one for increments, one for decrements."""
    def __init__(self, me):
        self.me, self.p, self.n = me, {}, {}
    def inc(self, k=1): self.p[self.me] = self.p.get(self.me, 0) + k
    def dec(self, k=1): self.n[self.me] = self.n.get(self.me, 0) + k
    def merge(self, o):
        for mine, theirs in ((self.p, o.p), (self.n, o.n)):
            for r, v in theirs.items():
                mine[r] = max(mine.get(r, 0), v)
    def value(self): return sum(self.p.values()) - sum(self.n.values())

# three devices edit the same cart while offline
phone, laptop, tablet = ORSet("p"), ORSet("l"), ORSet("t")
phone.add("book"); phone.add("pen")
laptop.add("book")                                   # the same product added independently
tablet.merge(phone); tablet.remove("pen")             # the tablet saw the pen and removed it
laptop.add("ink")

print("1. every merge order gives the same cart")
results = set()
for order in permutations([phone, laptop, tablet]):
    r = ORSet("server")
    for replica in order:
        r.merge(replica)
    results.add(tuple(r.value()))
print("  distinct results over 6 orders:", results)

print("2. merging twice changes nothing (idempotent)")
r = ORSet("server"); [r.merge(x) for x in (phone, laptop, tablet)]
before = r.value(); [r.merge(x) for x in (phone, laptop, tablet)]
print("  same after repeating:", before == r.value(), before)

print("3. a concurrent add survives a remove that did not see it")
a, b = ORSet("a"), ORSet("b")
a.add("pen"); b.merge(a)
a.remove("pen"); b.add("pen")
a.merge(b); b.merge(a)
print("  pen present on both:", a.value(), b.value())

print("4. counter with decrements (likes)")
x, y = PNCounter("x"), PNCounter("y")
x.inc(5); y.inc(3); y.dec(1); x.dec(2)
x.merge(y); y.merge(x); x.merge(y)
print("  value:", x.value(), y.value())
```

```text
1. every merge order gives the same cart
  distinct results over 6 orders: {('book', 'ink')}
2. merging twice changes nothing (idempotent)
  same after repeating: True ['book', 'ink']
3. a concurrent add survives a remove that did not see it
  pen present on both: ['pen'] ['pen']
4. counter with decrements (likes)
  value: 5 5
```

### Разбор

- Блок 1: из шести порядков слияния получился один результат — `book`, `ink`. Книга есть, потому что устройства добавили её независимо (две метки: `p1` и `l1`), а ручки нет: планшет видел метку `p2` и её удалил. Результат не зависит от порядка (коммутативность, ассоциативность), поэтому серверу не нужно упорядочивать приходящие обновления.
- Блок 2: повторное слияние тех же реплик ничего не меняет (идемпотентность): объединение множеств не растёт от повторов. Это важно, потому что сеть может доставить обновление дважды, и учёт «обработано ли уже» не нужен.
- Блок 3: `a` удалил ручку, которую видел, а `b` одновременно добавил новую (с другой меткой). После слияния ручка осталась на обеих репликах: «добавление побеждает». Это сознательный выбор семантики: пользователь, добавивший товар, не хочет, чтобы его правку затёрло чужое удаление. Для других задач выбирают обратное.
- Блок 4: счётчик с убавлениями собран из двух растущих (`inc` — одна карта, `dec` — другая) и берёт максимум по каждой реплике: итог `5 + 3 − 1 − 2 = 5` на обеих копиях. Простое число слить нельзя: максимум терял бы прибавления, а сумма считала бы общее прошлое дважды.
- Цена: метки и «надгробия» (удалённые метки) копятся даже после удаления товара, поэтому в промышленных CRDT их периодически очищают, когда все реплики подтвердили получение. Кроме того, не любую операцию можно сделать CRDT: «баланс не меньше нуля» требует координации.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| CRDT | офлайн-правки, много регионов, совместное редактирование | инварианты («остаток ≥ 0»): нужна координация |
| последняя запись побеждает | кэши, метрики, где потеря допустима | корзины, документы |
| векторные часы + слияние в приложении | свои правила слияния | сложно писать правильно |
| единый ведущий | простая модель | нет офлайна, задержка до региона ведущего |
| операционное преобразование (OT) | редакторы текста с сервером | без центрального сервера |

Сравнение: CRDT — это Git, где слияние всегда успешно и не требует ручного разбора. Ценой становится ограничение на операции и расход памяти на метки. В промышленном виде CRDT есть в Redis Enterprise, Riak, Automerge и Yjs (совместное редактирование); о безлидерных хранилищах — в [модуле 13](../13-dynamo-and-leaderless/basics.ru.md).

## Попробуйте сами

1. Пусть планшет, не получив данных телефона, удаляет «book». Исчезнет ли книга после слияния?
2. Добавьте ручку заново после удаления на одной реплике. Что будет в корзине?
3. Что вернёт `PNCounter("c")` после одного `dec()`?

<details>
<summary>Ответы</summary>

1. Нет: у планшета нет меток книги, его удаление пусто, и `value()` по-прежнему показывает `book`. Нельзя удалить то, чего не видел.
2. `['pen']`: новое добавление получает новую метку, а удалены только старые.
3. `-1`: счётчик допускает отрицательные значения; ограничение «не ниже нуля» в него встроить нельзя без координации.

</details>

## Итоги

- CRDT сходятся без координации, потому что слияние коммутативно, ассоциативно и идемпотентно.
- Счётчик хранит слот на реплику и берёт максимум; PN-Counter — два таких.
- OR-Set удаляет только виденные добавления: одновременное добавление побеждает.
- Цена — метаданные и невозможность выразить инварианты, требующие координации.

**Дальше:** когда данных больше, чем помещается на одном узле, их нужно разделить между узлами. Как это делают без массового перемещения при добавлении узла — в модуле [«Разделение и хеширование»](../12-partitioning-and-hashing/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
