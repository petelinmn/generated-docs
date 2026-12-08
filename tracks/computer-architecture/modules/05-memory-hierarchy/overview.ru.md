---
title: "Иерархия памяти и кеши"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 05-memory-hierarchy
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Иерархия памяти и кеши

🌐 **Русский** · [English](overview.en.md)

## Коротко

Память образует лестницу: регистры, кеши L1–L3, оперативная память, накопители. Чем ниже, тем больше объём и медленнее доступ. Кеш работает, потому что программы обычно обращаются к недавно использованным и соседним данным. Поэтому порядок обхода может менять скорость в разы без изменения числа операций.

## Ключевые идеи

- Временная и пространственная локальность.
- Память передаётся целыми кеш-линиями, обычно 64 байта.
- Ассоциативность ограничивает, где может лежать линия.
- Промахи бывают первичные, по ёмкости и конфликтные.
- Средняя задержка зависит от доли промахов.
- Ложное разделение тормозит многопоточный код.

## Минимальный пример

```python
from collections import OrderedDict

class Cache:
    def __init__(self, size=1024, line=64, ways=2):
        self.line, self.ways = line, ways
        self.sets = [OrderedDict() for _ in range(size // line // ways)]
        self.hits = self.misses = 0

    def access(self, address):
        tag = address // self.line                    # which memory line
        s = self.sets[tag % len(self.sets)]           # which set it may live in
        if tag in s:
            self.hits += 1
            s.move_to_end(tag)
        else:
            self.misses += 1
            if len(s) == self.ways:
                s.popitem(last=False)                  # evict least recently used
            s[tag] = True

    def hit_rate(self):
        return round(self.hits / (self.hits + self.misses), 3)

c = Cache()
for i in range(1024):
    c.access(i * 4)             # sequential 4-byte reads
print(c.hit_rate(), c.misses)
```

```text
0.938 64
```

## Когда применять, а когда нет

- ✅ Горячие циклы над большими данными: матрицы, аналитика, игры.
- ✅ Объяснить, почему одинаковый O(n) работает по-разному.
- ❌ Не оптимизировать укладку данных без профиля.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | иерархия, локальность, модель кеша |
| [2. Продвинутая теория](advanced.ru.md) | ассоциативность, промахи, блочный обход |
| [3. Экспертная теория](expert.ru.md) | ложное разделение, укладка данных, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 05-memory-hierarchy level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 05-memory-hierarchy level 6` |

## Связанные материалы

- Пререквизиты: [03 · Процессор](../03-cpu-and-instructions/overview.ru.md)
- Дальше: [06 · Конвейер и предсказание переходов](../06-pipelining/overview.ru.md)
- Структуры данных: [массивы и списки](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)
