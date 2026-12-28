---
title: "Многоядерность и модели памяти: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Многоядерность и модели памяти: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Когерентность: MESI

Каждая копия линии находится в состоянии Modified, Exclusive, Shared или Invalid. Запись инвалидирует чужие копии.

Одна линия и три ядра:

| Действие | Ядро 0 | Ядро 1 | Ядро 2 |
|---|---|---|---|
| ядро 0 читает | E | I | I |
| ядро 1 читает | S | S | I |
| ядро 1 записывает | I | M | I |
| ядро 2 читает | I | S | S |

## Переупорядочивание

Классический тест: каждый поток пишет свою переменную и читает чужую. При последовательной согласованности оба нуля невозможны; на реальном железе, где чтение может обогнать запись, — возможны.

Вначале `x = 0` и `y = 0`.

| Поток 1 | Поток 2 |
|---|---|
| `x = 1` | `y = 1` |
| `r1 = y` | `r2 = x` |

| Модель | Возможные пары `(r1, r2)` |
|---|---|
| последовательная согласованность | (0, 1), (1, 0), (1, 1) |
| чтение может обогнать более раннюю запись | (0, 0), (0, 1), (1, 0), (1, 1) |

## Сравнить и заменить

Атомарная инструкция CAS записывает новое значение, только если старое не изменилось. На ней строят lock-free алгоритмы.

```python
import threading

class Atomic:
    def __init__(self, value=0):
        self.value, self._guard = value, threading.Lock()   # stands in for one hardware instruction

    def compare_and_swap(self, expected, new):
        with self._guard:
            if self.value != expected:
                return False
            self.value = new
            return True

def increment(atom):
    while True:
        old = atom.value
        if atom.compare_and_swap(old, old + 1):             # retry if someone was faster
            return

a = Atomic()
threads = [threading.Thread(target=lambda: [increment(a) for _ in range(5000)]) for _ in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(a.value)
```

```text
20000
```

## Лучшие практики

- Меньше разделять: локальные накопители и обмен сообщениями.
- Пользоваться готовыми примитивами и конкурентными коллекциями.
- Брать несколько блокировок всегда в одном порядке.

## Частые ошибки

- ❌ Считать `volatile` блокировкой → ✅ он не делает `x++` атомарным.
- ❌ Самодельная двойная проверка без гарантий памяти → ✅ `Lazy<T>` или блокировка.

## Сравнение с другими треками

В C# для атомарных операций служит класс `Interlocked`, в C++ — `std::atomic` с явным порядком памяти.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Виртуальная память и TLB](../07-virtual-memory/overview.ru.md)

## Источники

- [.NET: Interlocked](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked)
- [Linux kernel: Memory barriers](https://www.kernel.org/doc/Documentation/memory-barriers.txt)
