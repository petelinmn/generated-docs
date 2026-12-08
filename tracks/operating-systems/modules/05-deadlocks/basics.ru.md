---
title: "Взаимные блокировки: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Взаимные блокировки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [синхронизация](../04-synchronization/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Взаимная блокировка не вызывает ошибок: программа просто перестаёт отвечать, часто только под нагрузкой.

## Классический случай

Два потока берут два замка в разном порядке. Здесь тайм-аут спасает демонстрацию от вечного ожидания.

```python
import threading

a, b = threading.Lock(), threading.Lock()
ready = threading.Barrier(2)
outcome = []

def worker(first, second, name):
    with first:
        ready.wait()                              # both now hold one lock
        if second.acquire(timeout=0.2):
            second.release()
            outcome.append((name, "ok"))
        else:
            outcome.append((name, "stuck"))       # without a timeout this would wait forever
        ready.wait()

t1 = threading.Thread(target=worker, args=(a, b, "t1"))
t2 = threading.Thread(target=worker, args=(b, a, "t2"))
t1.start(); t2.start(); t1.join(); t2.join()
print(sorted(outcome))
```

```text
[('t1', 'stuck'), ('t2', 'stuck')]
```

## Четыре условия

1. Взаимное исключение: ресурсом владеет один.
2. Удержание и ожидание: держим одно, ждём другое.
3. Нет принудительного отъёма.
4. Циклическое ожидание.

## Единый порядок

```python
import threading

def transfer(accounts, source, target, amount):
    first, second = sorted([source, target], key=id)      # one global order for any pair
    with accounts[first]["lock"], accounts[second]["lock"]:
        accounts[source]["money"] -= amount
        accounts[target]["money"] += amount

accounts = {k: {"money": 100, "lock": threading.Lock()} for k in ("ann", "bob")}
threads = [threading.Thread(target=transfer, args=(accounts, *pair, 1))
           for pair in [("ann", "bob"), ("bob", "ann")] * 100]
for t in threads: t.start()
for t in threads: t.join()
print([accounts[k]["money"] for k in accounts])
```

```text
[100, 100]
```

## Ошибки новичка

- ❌ Захватывать замки в порядке аргументов → ✅ в фиксированном порядке.
- ❌ Вызывать чужой код под своим замком → ✅ он может взять другой замок.
- ❌ Ждать бесконечно → ✅ тайм-аут и диагностика.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Модели памяти и замки](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)

## Источники

- [OSTEP: Common Concurrency Problems](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-bugs.pdf)
- [Python: threading — Lock.acquire](https://docs.python.org/3/library/threading.html#threading.Lock.acquire)
