---
title: "Упражнения: синхронизация"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: синхронизация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пинг-понг

**Задача:** два потока должны строго чередоваться.

**Ожидаемый результат:**

```text
['ping', 'pong', 'ping', 'pong', 'ping', 'pong']
```

<details><summary>Подсказка</summary>

Два семафора, один из них с нулём.

</details>

<details><summary>Решение</summary>

```python
import threading

def alternate(n):
    out = []
    ping, pong = threading.Semaphore(1), threading.Semaphore(0)
    def run(word, mine, other):
        for _ in range(n):
            mine.acquire()
            out.append(word)
            other.release()
    a = threading.Thread(target=run, args=("ping", ping, pong))
    b = threading.Thread(target=run, args=("pong", pong, ping))
    b.start(); a.start(); a.join(); b.join()
    return out

print(alternate(3))
```

```text
['ping', 'pong', 'ping', 'pong', 'ping', 'pong']
```

Порядок запуска потоков не важен: порядок задают семафоры.

</details>

## 2. 🟡 Защёлка обратного отсчёта

**Задача:** ждать, пока три потока отметятся.

**Ожидаемый результат:**

```text
3
```

<details><summary>Подсказка</summary>

`Condition.wait_for`.

</details>

<details><summary>Решение</summary>

```python
import threading

class Latch:
    def __init__(self, count):
        self.count, self.cond = count, threading.Condition()

    def count_down(self):
        with self.cond:
            self.count -= 1
            if self.count == 0:
                self.cond.notify_all()

    def wait(self):
        with self.cond:
            self.cond.wait_for(lambda: self.count == 0)

latch, ready = Latch(3), []
threads = [threading.Thread(target=lambda: (ready.append(1), latch.count_down())) for _ in range(3)]
for t in threads: t.start()
latch.wait()
print(len(ready))
```

```text
3
```

`wait_for` сам проверяет условие в цикле.

</details>

## 3. 🔴 Кеш без двойных вычислений

**Задача:** каждый ключ должен вычисляться один раз, разные ключи — независимо.

**Ожидаемый результат:**

```text
A B 2
```

<details><summary>Подсказка</summary>

Замок на ключ и общий замок для словаря замков.

</details>

<details><summary>Решение</summary>

```python
import threading

class Cache:
    def __init__(self, compute):
        self.compute, self.values, self.locks = compute, {}, {}
        self.guard, self.calls = threading.Lock(), 0

    def get(self, key):
        with self.guard:
            lock = self.locks.setdefault(key, threading.Lock())    # one lock per key
        with lock:
            if key not in self.values:
                self.calls += 1
                self.values[key] = self.compute(key)
            return self.values[key]

cache = Cache(str.upper)
threads = [threading.Thread(target=cache.get, args=(k,)) for k in "ab" * 10]
for t in threads: t.start()
for t in threads: t.join()
print(cache.get("a"), cache.get("b"), cache.calls)
```

```text
A B 2
```

Так защищаются от «стада» запросов к одному отсутствующему ключу.

</details>
