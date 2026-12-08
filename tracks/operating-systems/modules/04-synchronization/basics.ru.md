---
title: "Синхронизация: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Синхронизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Проверка баланса и списание — два действия. Между ними другой поток может успеть списать те же деньги.

## Мьютекс

```python
import threading

class Account:
    def __init__(self):
        self.balance = 100
        self.lock = threading.Lock()

    def withdraw(self, amount):
        with self.lock:                      # check and update are one critical section
            if self.balance >= amount:
                self.balance -= amount
                return True
            return False

account = Account()
results = []
threads = [threading.Thread(target=lambda: results.append(account.withdraw(30))) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(results.count(True), account.balance)
```

```text
3 10
```

## Семафор

Ограничивает число одновременных пользователей ресурса, например соединений.

```python
import threading, time

slots = threading.Semaphore(3)
active = peak = 0
guard = threading.Lock()

def use_resource():
    global active, peak
    with slots:                          # at most 3 threads inside
        with guard:
            active += 1
            peak = max(peak, active)
        time.sleep(0.02)
        with guard:
            active -= 1

threads = [threading.Thread(target=use_resource) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(peak)
```

```text
3
```

## Очередь

`queue.Queue` уже синхронизирована и подходит для передачи заданий.

```python
import queue, threading

q = queue.Queue(maxsize=2)
total = []

def consumer():
    while (item := q.get()) is not None:
        total.append(item)
        q.task_done()
    q.task_done()

t = threading.Thread(target=consumer)
t.start()
for i in range(5):
    q.put(i)                  # blocks when the queue is full
q.put(None)
q.join()
t.join()
print(sum(total))
```

```text
10
```

## Ошибки новичка

- ❌ Блокировать только запись → ✅ чтение с решением тоже в секции.
- ❌ `acquire` без гарантированного `release` → ✅ `with`.
- ❌ Долгий ввод-вывод под замком → ✅ выносить наружу.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Гонки на уровне железа](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)

## Источники

- [Python: threading — Lock objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [Python: queue](https://docs.python.org/3/library/queue.html)
- [OSTEP: Locks](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-locks.pdf)
