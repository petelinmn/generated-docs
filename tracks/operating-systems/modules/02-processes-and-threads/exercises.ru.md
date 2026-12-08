---
title: "Упражнения: процессы и потоки"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: процессы и потоки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Круговое выполнение

**Задача:** выведи порядок квантов для задач с разной длиной.

**Ожидаемый результат:**

```text
abcaca
```

<details><summary>Подсказка</summary>

Незавершённая задача идёт в конец очереди.

</details>

<details><summary>Решение</summary>

```python
def round_robin(tasks):
    order = []
    queue = list(tasks.items())
    while queue:
        name, left = queue.pop(0)
        order.append(name)
        if left > 1:
            queue.append((name, left - 1))
    return "".join(order)

print(round_robin({"a": 3, "b": 1, "c": 2}))
```

```text
abcaca
```

Это основа алгоритмов следующего модуля.

</details>

## 2. 🟡 Пул рабочих

**Задача:** раздай задания трём потокам и корректно их останови.

**Ожидаемый результат:**

```text
[0, 1, 4, 9, 16, 25]
```

<details><summary>Подсказка</summary>

По одному маркеру остановки на поток.

</details>

<details><summary>Решение</summary>

```python
import queue, threading

def pool(jobs, workers=3):
    q, results = queue.Queue(), []
    def run():
        while (item := q.get()) is not None:
            results.append(item * item)
    threads = [threading.Thread(target=run) for _ in range(workers)]
    for t in threads: t.start()
    for j in jobs: q.put(j)
    for _ in threads: q.put(None)          # one stop signal per worker
    for t in threads: t.join()
    return sorted(results)

print(pool(range(6)))
```

```text
[0, 1, 4, 9, 16, 25]
```

`ThreadPoolExecutor` делает это за вас.

</details>

## 3. 🔴 Зомби и сироты

**Задача:** найди их в таблице процессов.

**Ожидаемый результат:**

```text
[2] [3]
```

<details><summary>Подсказка</summary>

Сирота — родителя нет в таблице.

</details>

<details><summary>Решение</summary>

```python
def zombies(table):
    return sorted(pid for pid, (parent, state) in table.items() if state == "zombie" and parent in table)

def orphans(table):
    return sorted(pid for pid, (parent, state) in table.items() if parent is not None and parent not in table)

table = {1: (None, "running"), 2: (1, "zombie"), 3: (9, "running"), 4: (1, "running")}
print(zombies(table), orphans(table))
```

```text
[2] [3]
```

В настоящей системе сирот сразу усыновляет init или назначенный процесс-жнец.

</details>
