---
title: "Процессы и потоки: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессы и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Компьютер выполняет сотни программ на нескольких ядрах. ОС создаёт для каждой иллюзию собственного процессора и памяти.

## Потоки делят память

```python
import os, threading

shared = []

def work(name):
    shared.append((name, os.getpid()))       # threads share the address space

threads = [threading.Thread(target=work, args=(n,)) for n in "ab"]
for t in threads: t.start()
for t in threads: t.join()
print(sorted(n for n, _ in shared), len({p for _, p in shared}))
```

```text
['a', 'b'] 1
```

## Процессы изолированы

Изменения в дочернем процессе не видны родителю.

```python
import subprocess, sys

value = 1
code = "value = 100; print(value)"          # runs in another address space
child = subprocess.run([sys.executable, "-c", code], capture_output=True, text=True)
print(child.stdout.strip(), value)
```

```text
100 1
```

## Состояния

```python
TRANSITIONS = {
    ("new", "admit"): "ready", ("ready", "dispatch"): "running", ("running", "preempt"): "ready",
    ("running", "wait"): "blocked", ("blocked", "wakeup"): "ready", ("running", "exit"): "terminated",
}

def run(events):
    state, path = "new", ["new"]
    for e in events:
        state = TRANSITIONS[state, e]
        path.append(state)
    return " -> ".join(path)

print(run(["admit", "dispatch", "wait", "wakeup", "dispatch", "exit"]))
```

```text
new -> ready -> running -> blocked -> ready -> running -> terminated
```

## Ошибки новичка

- ❌ Ждать, что переменная изменится из другого процесса → ✅ нужен межпроцессный обмен.
- ❌ Забывать `join` → ✅ дожидаться завершения.
- ❌ Полагать, что потоки Python ускорят вычисления → ✅ в сборке с GIL — нет.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: subprocess](https://docs.python.org/3/library/subprocess.html)
- [OSTEP: The Process API](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-api.pdf)
