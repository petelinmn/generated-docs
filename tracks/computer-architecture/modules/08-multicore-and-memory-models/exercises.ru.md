---
title: "Упражнения: многоядерность и модели памяти"
lang: ru
track: computer-architecture
kind: module
doc: exercises
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: многоядерность и модели памяти

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сколько чередований

**Задача:** перечисли все чередования двух последовательностей.

**Ожидаемый результат:**

```text
6 20
```

<details><summary>Подсказка</summary>

Рекурсия: первым идёт шаг одного из потоков.

</details>

<details><summary>Решение</summary>

```python
def interleavings(a, b):
    if not a or not b:
        return [a + b]
    return [a[0] + rest for rest in interleavings(a[1:], b)] + [b[0] + rest for rest in interleavings(a, b[1:])]

print(len(interleavings("aa", "bb")), len(interleavings("aaa", "bbb")))
```

```text
6 20
```

Число растёт комбинаторно — перебрать тестами реальную программу невозможно.

</details>

## 2. 🟡 Однократная инициализация

**Задача:** обеспечь единственный вызов фабрики из восьми потоков.

**Ожидаемый результат:**

```text
config 1
```

<details><summary>Подсказка</summary>

Проверка и создание под одной блокировкой.

</details>

<details><summary>Решение</summary>

```python
import threading

class Once:
    def __init__(self, factory):
        self.factory, self.value, self.lock, self.calls = factory, None, threading.Lock(), 0

    def get(self):
        with self.lock:
            if self.value is None:
                self.calls += 1
                self.value = self.factory()
        return self.value

once = Once(lambda: "config")
threads = [threading.Thread(target=once.get) for _ in range(8)]
for t in threads: t.start()
for t in threads: t.join()
print(once.get(), once.calls)
```

```text
config 1
```

Проверка вне блокировки привела бы к гонке.

</details>

## 3. 🔴 Переводы без deadlock

**Задача:** переводы в обе стороны между счетами с двумя замками.

**Ожидаемый результат:**

```text
{'x': 100, 'y': 100}
```

<details><summary>Подсказка</summary>

Отсортируй ключи перед захватом.

</details>

<details><summary>Решение</summary>

```python
import threading

def transfer(accounts, locks, a, b, amount):
    first, second = sorted((a, b))               # a fixed order prevents deadlock
    with locks[first], locks[second]:
        accounts[a] -= amount
        accounts[b] += amount

accounts = {"x": 100, "y": 100}
locks = {k: threading.Lock() for k in accounts}
threads = [threading.Thread(target=transfer, args=(accounts, locks, *pair, 1))
           for pair in [("x", "y"), ("y", "x")] * 200]
for t in threads: t.start()
for t in threads: t.join()
print(accounts)
```

```text
{'x': 100, 'y': 100}
```

Единый порядок разрывает цикл ожидания.

</details>
