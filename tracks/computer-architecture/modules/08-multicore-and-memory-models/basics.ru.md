---
title: "Многоядерность и модели памяти: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Многоядерность и модели памяти: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [иерархия памяти](../05-memory-hierarchy/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Производительность растёт в основном числом ядер, а значит программам приходится делить данные между потоками.

## Гонка за данные

Увеличение счётчика — это чтение, сложение и запись. Переберём все чередования двух потоков: в четырёх из шести обновление теряется.

```python
from itertools import combinations

def run(order):
    shared, local = 0, {}
    steps = {"A": 0, "B": 0}
    for thread in order:
        if steps[thread] == 0:
            local[thread] = shared           # load
        else:
            shared = local[thread] + 1       # add and store
        steps[thread] += 1
    return shared

results = {}
for positions in combinations(range(4), 2):           # which of the 4 steps belong to A
    order = "".join("A" if i in positions else "B" for i in range(4))
    results[order] = run(order)
print(results)
```

```text
{'AABB': 2, 'ABAB': 1, 'ABBA': 1, 'BAAB': 1, 'BABA': 1, 'BBAA': 2}
```

## Блокировка

Критическую секцию выполняет только один поток за раз.

```python
import threading

counter = 0
lock = threading.Lock()

def work():
    global counter
    for _ in range(50_000):
        with lock:
            counter += 1

threads = [threading.Thread(target=work) for _ in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(counter)
```

```text
200000
```

## Передача данных

```python
import threading

data, ready = [], threading.Event()
out = []

def producer():
    data.append(42)
    ready.set()                 # publishes everything written before it

def consumer():
    ready.wait()
    out.append(data[0])

c, p = threading.Thread(target=consumer), threading.Thread(target=producer)
c.start(); p.start(); p.join(); c.join()
print(out)
```

```text
[42]
```

## Ошибки новичка

- ❌ «Тесты прошли, значит гонки нет» → ✅ чередования зависят от случая.
- ❌ Ждать флаг в пустом цикле → ✅ `Event` или условная переменная.
- ❌ Полагаться на GIL → ✅ он не делает составные операции атомарными и отключаем в free-threaded сборке.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Синхронизация в ОС](../../../operating-systems/overview.ru.md)

## Источники

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: Free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)
