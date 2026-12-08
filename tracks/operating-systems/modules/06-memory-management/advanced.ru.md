---
title: "Управление памятью: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Управление памятью: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Арена

Выдача — сдвиг указателя, освобождение — всё разом. Идеально для данных одного запроса или кадра.

```python
class Arena:
    def __init__(self, size):
        self.size, self.top = size, 0

    def alloc(self, n, align=8):
        start = (self.top + align - 1) // align * align
        if start + n > self.size:
            raise MemoryError
        self.top = start + n
        return start

    def reset(self):
        self.top = 0                    # free everything at once

a = Arena(64)
print(a.alloc(3), a.alloc(8), a.alloc(1), a.top)
a.reset()
print(a.alloc(8))
```

```text
0 8 16 17
0
```

## Слэб

Пул одинаковых слотов: нет внешней фрагментации внутри пула.

```python
class Slab:
    def __init__(self, object_size, count):
        self.free = [i * object_size for i in range(count)]     # fixed-size slots

    def alloc(self):
        return self.free.pop()

    def release(self, address):
        self.free.append(address)

s = Slab(32, 4)
a, b = s.alloc(), s.alloc()
s.release(a)
print(a, b, s.alloc())
```

```text
96 64 96
```

## Система близнецов

Блоки — степени двойки; адрес «близнеца» получается операцией XOR, поэтому склейка быстрая.

```python
def buddy_size(request, minimum=16):
    size = minimum
    while size < request:
        size *= 2
    return size

def buddy_of(offset, size):
    return offset ^ size

for request in (20, 100, 129):
    print(request, buddy_size(request), buddy_size(request) - request)
print(buddy_of(0, 64), buddy_of(64, 64), buddy_of(128, 64))
```

```text
20 32 12
100 128 28
129 256 127
64 0 192
```

## Сегментация и страницы

Сегменты имеют переменную длину и фрагментируют физическую память; страницы фиксированы и теряют только остаток последней.

## Лучшие практики

- Переиспользовать объекты в горячих путях после измерений.
- Ограничивать кеши по размеру.
- Следить за трендом RSS.

## Частые ошибки

- ❌ Кеш без вытеснения → ✅ LRU с пределом.
- ❌ Освобождать дважды или использовать после освобождения → ✅ владение и инструменты вроде ASan.

## Сравнение с другими треками

[Rust](../../../rust/overview.ru.md) проверяет владение на этапе компиляции, C# и Python используют сборку мусора.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Кеши и укладка данных](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [Linux kernel: Memory Allocation Guide](https://docs.kernel.org/core-api/memory-allocation.html)
- [Python: weakref](https://docs.python.org/3/library/weakref.html)
