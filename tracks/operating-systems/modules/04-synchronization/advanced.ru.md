---
title: "Синхронизация: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Синхронизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Условные переменные

`wait` атомарно отпускает замок и засыпает. После пробуждения условие проверяется заново: оно могло уже измениться.

```python
import threading
from collections import deque

class BoundedBuffer:
    def __init__(self, size):
        self.items, self.size = deque(), size
        lock = threading.Lock()
        self.not_full = threading.Condition(lock)
        self.not_empty = threading.Condition(lock)

    def put(self, item):
        with self.not_full:
            while len(self.items) == self.size:      # while, not if
                self.not_full.wait()
            self.items.append(item)
            self.not_empty.notify()

    def get(self):
        with self.not_empty:
            while not self.items:
                self.not_empty.wait()
            item = self.items.popleft()
            self.not_full.notify()
            return item

buffer, consumed = BoundedBuffer(2), []
producer = threading.Thread(target=lambda: [buffer.put(i) for i in range(6)])
consumer = threading.Thread(target=lambda: [consumed.append(buffer.get()) for _ in range(6)])
producer.start(); consumer.start(); producer.join(); consumer.join()
print(consumed)
```

```text
[0, 1, 2, 3, 4, 5]
```

## Барьер

```python
import threading

barrier = threading.Barrier(3)
log, guard = [], threading.Lock()

def phase(name):
    with guard:
        log.append("load")
    barrier.wait()                    # nobody starts phase 2 until all finished phase 1
    with guard:
        log.append("merge")

threads = [threading.Thread(target=phase, args=(n,)) for n in "abc"]
for t in threads: t.start()
for t in threads: t.join()
print(log)
```

```text
['load', 'load', 'load', 'merge', 'merge', 'merge']
```

## Читатели и писатели

Читателей можно пускать одновременно, писателя — только в одиночку. Простейший вариант отдаёт предпочтение читателям.

```python
import threading

class ReadWriteLock:
    def __init__(self):
        self.readers = 0
        self.guard = threading.Lock()
        self.resource = threading.Lock()

    def acquire_read(self):
        with self.guard:
            self.readers += 1
            if self.readers == 1:
                self.resource.acquire()          # the first reader blocks writers

    def release_read(self):
        with self.guard:
            self.readers -= 1
            if self.readers == 0:
                self.resource.release()

rw = ReadWriteLock()
rw.acquire_read(); rw.acquire_read()
print(rw.resource.locked(), rw.readers)
rw.release_read(); rw.release_read()
print(rw.resource.locked(), rw.readers)
```

```text
True 2
False 0
```

## Лучшие практики

- Документировать, какой замок защищает какие данные.
- Предпочитать очереди и future ручным условиям.
- Задавать тайм-ауты там, где возможно зависание.

## Частые ошибки

- ❌ `if` вместо `while` вокруг `wait` → ✅ `while` или `wait_for`.
- ❌ `notify` одному, когда ждут разные условия → ✅ отдельные условия или `notify_all`.

## Сравнение с другими треками

В C# аналоги: `lock`, `SemaphoreSlim`, `Monitor.Wait/Pulse`, `Channel<T>`.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Очереди сообщений](../../../rabbitmq/overview.ru.md)

## Источники

- [Python: threading — Condition objects](https://docs.python.org/3/library/threading.html#condition-objects)
- [OSTEP: Condition Variables](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-cv.pdf)
- [OSTEP: Semaphores](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-sema.pdf)
