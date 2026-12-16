---
title: "Системы без лидера: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Системы без лидера: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Anti-entropy и деревья Меркла

Ключи, которые никто не читает, read repair не починит. Фоновый процесс сравнивает реплики; чтобы не пересылать все данные, сравнивают **деревья Меркла**: лист — хеш записи, узел — хеш потомков. Если корни равны, реплики совпадают; иначе спускаются только в различающиеся ветви.

```python
def digest(*parts):
    return hashlib.sha256("|".join(parts).encode()).hexdigest()[:12]

def tree(data, keys):
    level = [digest(k, str(data.get(k))) for k in keys]
    levels = [level]
    while len(level) > 1:
        level = [digest(*level[i:i + 2]) for i in range(0, len(level), 2)]
        levels.append(level)
    return levels

def diff(a, b):
    compared, suspects = 0, [0]
    for depth in range(len(a) - 1, -1, -1):
        compared += len(suspects)
        bad = [i for i in suspects if a[depth][i] != b[depth][i]]
        if depth == 0:
            return bad, compared
        suspects = [c for i in bad for c in (2 * i, 2 * i + 1) if c < len(a[depth - 1])]

keys = [f"k{i:04d}" for i in range(1024)]
left = {k: 1 for k in keys}
right = dict(left, k0700=2)
bad, compared = diff(tree(left, keys), tree(right, keys))
print("differing keys:", [keys[i] for i in bad], "| hashes compared:", compared, "of", len(keys), "keys")
```

```text
differing keys: ['k0700'] | hashes compared: 21 of 1024 keys
```

Одно расхождение среди 1024 ключей найдено за 21 сравнение: по два хеша на уровне и один в корне.

## Удаление и надгробия

```python
def anti_entropy(x, y):
    for k in x.keys() | y.keys():
        best = max(x.get(k, (0, None)), y.get(k, (0, None)), key=lambda v: v[0])
        if best[0]:
            x[k] = y[k] = best

a, b = {"k": (1, "v")}, {"k": (1, "v")}
del a["k"]                                   # naive delete while b is offline
anti_entropy(a, b)
print("naive delete, after sync:", a)

a, b = {"k": (1, "v")}, {"k": (1, "v")}
a["k"] = (2, None)                           # tombstone: a newer version that means "deleted"
anti_entropy(a, b)
print("tombstone, after sync:  ", a)

c = {"k": (1, "v")}                          # a replica that was away too long
a.pop("k"); b.pop("k")                       # the tombstone was garbage-collected
anti_entropy(a, c)
print("old replica returns:    ", a)
```

```text
naive delete, after sync: {'k': (1, 'v')}
tombstone, after sync:   {'k': (2, None)}
old replica returns:     {'k': (1, 'v')}
```

Три сценария. Наивное удаление проиграло: синхронизация вернула значение. Надгробие (tombstone) — более новая версия «удалено» — победило. Но после сборки мусора реплика, отсутствовавшая дольше срока хранения надгробий, **воскресила** запись. Поэтому такую реплику не возвращают в строй, а пересоздают (в Cassandra срок задаёт `gc_grace_seconds` ⚠️).

## Конкурентные записи

Версия-число в модели упрощает. Конкурентные записи разрешают одним из способов: [LWW по метке времени](../11-crdt/basics.ru.md) (теряет данные), [векторные часы](../02-time-and-ordering/basics.ru.md) с возвратом всех конкурентных версий (siblings) или [CRDT](../11-crdt/overview.ru.md).

## Настройка N, W, R

| N=3 | Свойство |
|---|---|
| W=3, R=1 | быстрое чтение; запись не переживает отказа реплики |
| W=2, R=2 | пересечение кворумов, переживает один отказ |
| W=1, R=1 | минимальная задержка, устаревшие чтения обычны |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
