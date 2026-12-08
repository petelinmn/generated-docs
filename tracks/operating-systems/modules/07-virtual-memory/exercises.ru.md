---
title: "Упражнения: виртуальная память"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: виртуальная память

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Оптимальная политика

**Задача:** посчитай промахи эталонной политики.

**Ожидаемый результат:**

```text
7
```

<details><summary>Подсказка</summary>

Вытесняй ту, что понадобится позже всех или никогда.

</details>

<details><summary>Решение</summary>

```python
def optimal_faults(refs, frames):
    memory, count = set(), 0
    for i, p in enumerate(refs):
        if p in memory:
            continue
        count += 1
        if len(memory) == frames:
            rest = refs[i + 1:]
            memory.remove(max(memory, key=lambda q: rest.index(q) if q in rest else len(rest) + q))
        memory.add(p)
    return count

print(optimal_faults([1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5], 3))
```

```text
7
```

Разница с LRU показывает, сколько ещё можно выиграть.

</details>

## 2. 🟡 Контроль загрузки

**Задача:** выбери процессы, чьи рабочие наборы помещаются.

**Ожидаемый результат:**

```text
['c', 'a']
```

<details><summary>Подсказка</summary>

Начни с самых маленьких.

</details>

<details><summary>Решение</summary>

```python
def processes_that_fit(working_sets, frames):
    running, used = [], 0
    for name, need in sorted(working_sets.items(), key=lambda kv: kv[1]):
        if used + need <= frames:
            running.append(name)
            used += need
    return running

print(processes_that_fit({"a": 40, "b": 70, "c": 30}, 100))
```

```text
['c', 'a']
```

Остальные лучше приостановить, чем допустить thrashing.

</details>

## 3. 🔴 Старение

**Задача:** реализуй счётчики со сдвигом и выбери жертву.

**Ожидаемый результат:**

```text
1 {1: 32, 2: 224, 3: 128}
```

<details><summary>Подсказка</summary>

Новый бит обращения ставится в старший разряд.

</details>

<details><summary>Решение</summary>

```python
def aging(history, bits=8):
    counters = {}
    for referenced in history:                       # pages touched during each interval
        for p in set(counters) | referenced:
            counters[p] = (counters.get(p, 0) >> 1) | ((p in referenced) << (bits - 1))
    return min(counters, key=counters.get), counters

victim, counters = aging([{1, 2}, {2}, {2, 3}])
print(victim, counters)
```

```text
1 {1: 32, 2: 224, 3: 128}
```

Недавние обращения весят больше старых.

</details>
