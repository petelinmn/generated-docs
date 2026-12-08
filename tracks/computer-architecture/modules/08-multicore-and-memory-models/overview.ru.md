---
title: "Многоядерность и модели памяти"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 08-multicore-and-memory-models
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Многоядерность и модели памяти

🌐 **Русский** · [English](overview.en.md)

## Коротко

Ядра выполняют потоки одновременно и имеют собственные кеши. Протокол когерентности согласует копии одной линии, а модель памяти определяет, в каком порядке записи одного ядра видны другим. Компилятор и процессор переставляют операции, поэтому без синхронизации многопоточный код ведёт себя неожиданно.

## Ключевые идеи

- `x += 1` — это три действия, а не одно.
- Когерентность согласует одну линию, но не порядок разных адресов.
- Операции могут переупорядочиваться.
- Атомарные инструкции и барьеры — основа синхронизации.
- Блокировки и события дают гарантии видимости.
- x86 строже ARM: код может «случайно работать».

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Любой код с общими изменяемыми данными между потоками.
- ✅ Перенос с x86 на ARM.
- ❌ Не писать lock-free структуры без крайней нужды.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | гонки и блокировки |
| [2. Продвинутая теория](advanced.ru.md) | когерентность, переупорядочивание, CAS |
| [3. Экспертная теория](expert.ru.md) | модели памяти, ABA, масштабирование, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 08-multicore-and-memory-models level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 08-multicore-and-memory-models level 6` |

## Связанные материалы

- Пререквизиты: [05 · Кеши](../05-memory-hierarchy/overview.ru.md), [06 · Конвейер](../06-pipelining/overview.ru.md)
- Дальше: [09 · SIMD и GPU](../09-simd-and-gpu/overview.ru.md)
- В языках: [конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md), [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
